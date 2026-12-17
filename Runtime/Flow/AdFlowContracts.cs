using System;
using System.Threading;
using com.ktgame.ads.core;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace com.ktgame.services.ads
{
	public enum AdKind
	{
		Interstitial,
		Rewarded,
		AppOpen,
	}

	public enum AdFailReason
	{
		Disabled,
		Removed,
		Busy,
		NotReady,
		Capped,
		ShowFailed,
		Closed,
	}

	public interface IAdFlow
	{
		bool IsFullscreenShowing { get; }
		bool IsMRecShowing { get; }
		bool ResumeAppOpenAllowed { get; set; }

		bool CanShowInterstitial(AdPlacement placement);
		void ShowInterstitial(AdPlacement placement, Action<bool> onDone);
		void ShowRewarded(AdPlacement placement, Action onReward, Action<AdFailReason> onFail);
		void OfferRewarded(AdPlacement placement);

		void ShowBanner();
		void HideBanner();
		void ShowMRec(MRecPosition position);
		void ShowMRec(Vector2 positionDp);
		void HideMRec();

		UniTask ShowAppOpenOnSplashAsync();
		void EnableAppOpenOnResume();
	}

	public interface IAdsRemovedProvider
	{
		bool IsAdRemoved { get; }
	}

	public interface IAdBlocker
	{
		bool IsBlocked(AdKind kind);
	}

	public interface IAdPauseHandler
	{
		void Pause();
		void Resume();
	}

	public interface IAdScheduler
	{
		IDisposable Schedule(float seconds, Action action);
	}

	public interface IAdFlowHost
	{
		IAdAdapter Ad { get; }
		IAdAdapter AdBackFill { get; }
		bool AdsStarted { get; }
		bool CanRequestAds { get; }
		bool IsConsentBusy { get; }
		AdsContext Context { get; }
		IPublisherAdRules Rules { get; }
		void TrackRewardedOffer(AdPlacement placement);
	}

	public sealed class TimeScaleAdPauseHandler : IAdPauseHandler
	{
		private bool _paused;
		private float _timeScale;
		private bool _audioPaused;

		public void Pause()
		{
			if (_paused) return;
			_paused = true;
			_timeScale = Time.timeScale;
			_audioPaused = AudioListener.pause;
			Time.timeScale = 0f;
			AudioListener.pause = true;
		}

		public void Resume()
		{
			if (!_paused) return;
			_paused = false;
			Time.timeScale = _timeScale;
			AudioListener.pause = _audioPaused;
		}
	}

	public sealed class DefaultAdRules : IPublisherAdRules
	{
		public static readonly DefaultAdRules Instance = new DefaultAdRules();

		public bool InterstitialEnabled => true;
		public bool CanShowInterstitial(bool organic, bool ready, bool removedAds, AdPlacement placement) => ready && !removedAds;
		public bool CanShowRewarded(bool ready, AdPlacement placement) => ready;
		public bool CanShowAppOpen(bool organic, bool ready, bool removedAds) => ready && !removedAds;
		public bool AppOpenAllowedAt(bool resume) => true;
		public bool PauseBannerRefresh { get; set; }
		public bool PauseMRecRefresh { get; set; }
	}

	internal sealed class RealtimeAdScheduler : IAdScheduler
	{
		public static readonly RealtimeAdScheduler Instance = new RealtimeAdScheduler();

		public IDisposable Schedule(float seconds, Action action)
		{
			var handle = new Handle();
			Run(seconds, action, handle.Token).Forget();
			return handle;
		}

		private static async UniTaskVoid Run(float seconds, Action action, CancellationToken token)
		{
			var canceled = await UniTask.Delay(TimeSpan.FromSeconds(Math.Max(0f, seconds)), DelayType.Realtime, PlayerLoopTiming.Update, token)
				.SuppressCancellationThrow();
			if (!canceled) action?.Invoke();
		}

		private sealed class Handle : IDisposable
		{
			private readonly CancellationTokenSource _source = new CancellationTokenSource();
			public CancellationToken Token => _source.Token;

			public void Dispose()
			{
				if (_source.IsCancellationRequested) return;
				_source.Cancel();
				_source.Dispose();
			}
		}
	}
}
