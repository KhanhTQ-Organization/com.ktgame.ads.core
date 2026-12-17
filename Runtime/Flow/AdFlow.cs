using System;
using com.ktgame.ads.core;
using com.ktgame.services.ads.publisher;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace com.ktgame.services.ads
{
	public sealed class AdFlow : IAdFlow
	{
		private const string LogTag = "[AdFlow]";

		private readonly IAdFlowHost _host;
		private readonly AdsOptions _options;
		private readonly IAdScheduler _scheduler;
		private Attempt _current;
		private AppOpenFlow _appOpenFlow;

		public AdFlow(IAdFlowHost host, AdsOptions options)
		{
			_host = host;
			_options = options ?? new AdsOptions();
			_scheduler = _options.Scheduler ?? RealtimeAdScheduler.Instance;
		}

		public bool IsFullscreenShowing => _current != null;
		public bool IsMRecShowing { get; private set; }

		public bool ResumeAppOpenAllowed
		{
			get => Session == null || Session.ResumeAllowed;
			set
			{
				if (Session != null) Session.ResumeAllowed = value;
				if (!value && _appOpenFlow != null) _appOpenFlow.SuppressPendingResume();
			}
		}

		private static AdCappingSession Session => AdCappingSession.Current;
		private IPublisherAdRules Rules => _host.Rules ?? DefaultAdRules.Instance;
		private bool Organic => _host.Context == null || _host.Context.IsOrganic;
		private bool AdsRemoved => _options.AdsRemoved != null && _options.AdsRemoved.IsAdRemoved;
		private bool Blocked(AdKind kind) => _options.Blocker != null && _options.Blocker.IsBlocked(kind);

		private bool AllAdsEnabled
		{
			get
			{
				if (string.IsNullOrEmpty(_options.AllAdsKey)) return true;
				var value = _host.Context?.Read(_options.AllAdsKey);
				return !bool.TryParse(value, out var enabled) || enabled;
			}
		}

		#region Interstitial

		public bool CanShowInterstitial(AdPlacement placement) =>
			_current == null && AllAdsEnabled && !AdsRemoved && Rules.InterstitialEnabled &&
			Session?.CanShowInterstitial(Organic) != false && ReadyInterstitial() != null;

		public void ShowInterstitial(AdPlacement placement, Action<bool> onDone)
		{
			if (_current != null || !AllAdsEnabled || AdsRemoved)
			{
				onDone?.Invoke(false);
				return;
			}

			var target = ReadyInterstitial();
			if (!Rules.CanShowInterstitial(Organic, target != null, AdsRemoved, placement) || target == null)
			{
				onDone?.Invoke(false);
				return;
			}

			var inter = target.Interstitial;
			var attempt = new Attempt(AdKind.Interstitial);
			Action<AdPlacement> opened = _ => Opened(attempt);
			Action closed = () => Finish(attempt, true);
			Action<AdError> failed = error =>
			{
				Debug.LogWarning($"{LogTag} Interstitial show failed: {error?.Message}");
				Finish(attempt, false);
			};
			attempt.OnFinish = shown => onDone?.Invoke(shown);
			attempt.Unsubscribe = () =>
			{
				inter.OnShowSucceeded -= opened;
				inter.OnClosed -= closed;
				inter.OnShowFailed -= failed;
			};

			inter.OnShowSucceeded += opened;
			inter.OnClosed += closed;
			inter.OnShowFailed += failed;
			Begin(attempt);
			Show(attempt, () => inter.Show(placement));
		}

		private IAdAdapter ReadyInterstitial()
		{
			if (Usable(_host.Ad?.Interstitial)) return _host.Ad;
			if (Usable(_host.AdBackFill?.Interstitial)) return _host.AdBackFill;
			return null;
		}

		private static bool Usable(IInterstitialAdapter adapter) =>
			adapter != null && adapter != NullInterstitialAdapter.Instance && adapter.IsReady;

		private static bool Usable(IRewardVideoAdapter adapter) =>
			adapter != null && adapter != NullRewardVideoAdapter.Instance && adapter.IsReady;

		#endregion

		#region Rewarded

		public void ShowRewarded(AdPlacement placement, Action onReward, Action<AdFailReason> onFail)
		{
			if (!AllAdsEnabled)
			{
				onFail?.Invoke(AdFailReason.Disabled);
				return;
			}

			if (_current != null)
			{
				onFail?.Invoke(AdFailReason.Busy);
				return;
			}

			var target = ReadyRewarded();
			if (!Rules.CanShowRewarded(target != null, placement) || target == null)
			{
				onFail?.Invoke(target == null ? AdFailReason.NotReady : AdFailReason.Busy);
				return;
			}

			var video = target.RewardVideo;
			var attempt = new Attempt(AdKind.Rewarded);
			var rewarded = false;
			var resolved = false;
			IDisposable lateWindow = null;

			void Resolve(bool success, AdFailReason reason)
			{
				if (resolved) return;
				resolved = true;
				lateWindow?.Dispose();
				video.OnRewarded -= RewardHandler;
				if (success) onReward?.Invoke();
				else onFail?.Invoke(reason);
			}

			void RewardHandler(AdPlacement _)
			{
				if (rewarded || resolved) return;
				rewarded = true;
				if (!attempt.Opened && !attempt.Finished)
				{
					Finish(attempt, true);
					return;
				}

				if (!_options.GrantRewardOnClose || attempt.Finished) Resolve(true, default);
			}

			Action opened = () => Opened(attempt);
			Action closed = () => Finish(attempt, true);
			Action<AdError> failed = error =>
			{
				Debug.LogWarning($"{LogTag} Rewarded show failed: {error?.Message}");
				Finish(attempt, false);
			};

			attempt.Unsubscribe = () =>
			{
				video.OnVideoOpened -= opened;
				video.OnVideoClosed -= closed;
				video.OnShowFailed -= failed;
			};
			attempt.OnFinish = shown =>
			{
				if (!shown)
				{
					Resolve(false, AdFailReason.ShowFailed);
					return;
				}

				if (rewarded)
				{
					Resolve(true, default);
					return;
				}

				if (_options.LateRewardSeconds <= 0) Resolve(false, AdFailReason.Closed);
				else lateWindow = _scheduler.Schedule(_options.LateRewardSeconds, () => Resolve(false, AdFailReason.Closed));
			};

			video.OnRewarded += RewardHandler;
			video.OnVideoOpened += opened;
			video.OnVideoClosed += closed;
			video.OnShowFailed += failed;
			Begin(attempt);
			Show(attempt, () => video.Show(placement));
		}

		public void OfferRewarded(AdPlacement placement) => _host.TrackRewardedOffer(placement);

		private IAdAdapter ReadyRewarded()
		{
			if (Usable(_host.Ad?.RewardVideo)) return _host.Ad;
			if (Usable(_host.AdBackFill?.RewardVideo)) return _host.AdBackFill;
			return null;
		}

		#endregion

		#region Banner / MREC

		public void ShowBanner()
		{
			if (AdsRemoved || !AllAdsEnabled) return;
			_host.Ad?.Banner?.Show();
		}

		public void HideBanner() => _host.Ad?.Banner?.Hide();

		public void ShowMRec(MRecPosition position)
		{
			var mrec = MRecForShow();
			if (mrec == null) return;
			mrec.UpdateMRecPosition(position);
			mrec.Show();
			IsMRecShowing = true;
		}

		public void ShowMRec(Vector2 positionDp)
		{
			var mrec = MRecForShow();
			if (mrec == null) return;
			mrec.UpdateMRecPosition(positionDp);
			mrec.Show();
			IsMRecShowing = true;
		}

		public void HideMRec()
		{
			IsMRecShowing = false;
			_host.Ad?.MRec?.Hide();
		}

		private IMRecAdapter MRecForShow() => AdsRemoved || !AllAdsEnabled ? null : _host.Ad?.MRec;

		#endregion

		#region App open

		public UniTask ShowAppOpenOnSplashAsync()
		{
			var flow = EnsureAppOpenFlow();
			return flow != null ? flow.SplashAsync() : UniTask.CompletedTask;
		}

		public void EnableAppOpenOnResume() => EnsureAppOpenFlow()?.MarkSplashChecked();

		internal bool AppOpenPresentationAllowed =>
			_host.AdsStarted && _host.CanRequestAds && !_host.IsConsentBusy && !Blocked(AdKind.AppOpen) && !AdsRemoved &&
			_current == null && (Session == null || (Session.ResumeAllowed && !Session.FullscreenBusy));

		internal bool TryShowAppOpen(bool resume, Action onFinished)
		{
			if (!AppOpenPresentationAllowed || !AllAdsEnabled || !Rules.AppOpenAllowedAt(resume) ||
			    !Rules.CanShowAppOpen(Organic, true, AdsRemoved))
				return false;

			IAppOpenAdapter selected = null;
			if (resume) selected = Ready(_host.Ad?.AppOpenResume) ?? Ready(_host.AdBackFill?.AppOpenResume);
			selected = selected ?? Ready(_host.Ad?.AppOpen) ?? Ready(_host.AdBackFill?.AppOpen);
			if (selected == null) return false;

			var attempt = new Attempt(AdKind.AppOpen);
			Action<AdPlacement> opened = _ => Opened(attempt);
			Action closed = () => Finish(attempt, attempt.Opened);
			Action<AdError> failed = error =>
			{
				Debug.LogWarning($"{LogTag} App open show failed: {error?.Message}");
				Finish(attempt, false);
			};
			attempt.Unsubscribe = () =>
			{
				selected.OnShowSucceeded -= opened;
				selected.OnClosed -= closed;
				selected.OnShowFailed -= failed;
			};
			attempt.OnFinish = shown =>
			{
				Session?.AppOpenClosed(attempt, shown);
				onFinished?.Invoke();
			};

			Session?.Begin(attempt);
			selected.OnShowSucceeded += opened;
			selected.OnClosed += closed;
			selected.OnShowFailed += failed;
			Begin(attempt);
			Show(attempt, selected.Show);
			return true;
		}

		private static IAppOpenAdapter Ready(IAppOpenAdapter adapter)
		{
			if (adapter == null || adapter == NullAppOpenAdapter.Instance) return null;
			if (adapter.IsReady) return adapter;
			adapter.Load();
			return null;
		}

		private AppOpenFlow EnsureAppOpenFlow()
		{
			if (_appOpenFlow != null) return _appOpenFlow;
			var host = _host.Context?.Host;
			if (host == null)
			{
				Debug.LogWarning($"{LogTag} No host component; app open flow is disabled.");
				return null;
			}

			var existing = host.GetComponent<AppOpenFlow>();
			_appOpenFlow = existing != null ? existing : host.gameObject.AddComponent<AppOpenFlow>();
			_appOpenFlow.Bind(this, _options.SplashTimeoutSeconds);
			return _appOpenFlow;
		}

		#endregion

		#region Attempt lifecycle

		private sealed class Attempt
		{
			public readonly AdKind Kind;
			public bool Opened;
			public bool Finished;
			public IDisposable Timer;
			public Action Unsubscribe;
			public Action<bool> OnFinish;

			public Attempt(AdKind kind) => Kind = kind;
		}

		private void Begin(Attempt attempt)
		{
			_current = attempt;
			_options.Pause?.Pause();
			attempt.Timer = _scheduler.Schedule(_options.ShowTimeoutSeconds, () =>
			{
				if (!attempt.Opened) TimedOut(attempt);
			});
		}

		private void Show(Attempt attempt, Action show)
		{
			try
			{
				show();
			}
			catch (Exception e)
			{
				Debug.LogException(e);
				Finish(attempt, false);
			}
		}

		private void Opened(Attempt attempt)
		{
			if (attempt.Finished || attempt.Opened) return;
			attempt.Opened = true;
			attempt.Timer?.Dispose();
			attempt.Timer = _scheduler.Schedule(_options.FullscreenTimeoutSeconds, () => TimedOut(attempt));
		}

		private void TimedOut(Attempt attempt)
		{
			if (attempt.Finished) return;
			Debug.LogWarning($"{LogTag} {attempt.Kind} got no callback in time, releasing fullscreen lock.");
			if (attempt.Kind != AdKind.AppOpen) Session?.ForceRelease();
			Finish(attempt, attempt.Opened);
		}

		private void Finish(Attempt attempt, bool shown)
		{
			if (attempt.Finished) return;
			attempt.Finished = true;
			attempt.Timer?.Dispose();
			attempt.Unsubscribe?.Invoke();
			if (_current == attempt)
			{
				_current = null;
				_options.Pause?.Resume();
			}

			attempt.OnFinish?.Invoke(shown);
		}

		#endregion
	}
}
