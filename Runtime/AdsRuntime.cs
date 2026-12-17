using System;
using System.Collections.Generic;
using com.ktgame.ads.core;
using com.ktgame.ads.core.extensions;

#if MAX_APPLOVIN
using com.ktgame.ads.max_applovin;
#endif

#if ADMOB
using com.ktgame.ads.admob;
#endif

#if ADJUST_ANALYTICS
using com.ktgame.services.ads.adjust_ad_revenue;
#endif

#if FIREBASE_ANALYTICS
using com.ktgame.services.ads.firebase_ad_revenue;
#endif

#if APPSFLYER_ANALYTICS
using com.ktgame.services.ads.appsflyer_ad_revenue;
#endif

using Cysharp.Threading.Tasks;
using com.ktgame.core;
using UnityEngine;

namespace com.ktgame.services.ads
{
	public sealed class AdsOptions
	{
		public IAdConfigSource Config;
		public IUserTypeSource UserType;
		public IAdPublisherExtension Extension;
		public float StartDelaySeconds = 1f;
		public float AdapterInitTimeoutSeconds = 30f;
		public IAdsRemovedProvider AdsRemoved;
		public IAdBlocker Blocker;
		public IAdPauseHandler Pause;
		public string AllAdsKey = "all_ad_on_off";
		public float ShowTimeoutSeconds = 10f;
		public float FullscreenTimeoutSeconds = 180f;
		public float LateRewardSeconds = 1f;
		public bool GrantRewardOnClose;
		public float SplashTimeoutSeconds = 10f;
		public IAdScheduler Scheduler;
#if COLLAPSIBLE
		public Action MRecCollapsibleInitialize;
		public Action<string> NativeInterstitialUnit;
		public Action<string> NativeCollapsibleUnit;
#endif
	}
	
	public sealed class AdsRuntime : MonoBehaviour, IAdFlowHost
	{
		private const string LogTag = "[AdsRuntime]";

		public bool Initialized { get; private set; }
		public IAdAdapter Ad { private set; get; }
		public IAdAdapter AdBackFill { private set; get; }
		public IAdPublisherExtension PublisherExtension { private set; get; } = DefaultAdPublisherExtension.Instance;
		public AdsContext Context { get; private set; }
		public IAdFlow Flow { get; private set; }
		public AdsOptions Options => _options;
		IPublisherAdRules IAdFlowHost.Rules => (PublisherExtension as IPublisherAdRulesProvider)?.Rules;
		public bool AdsStarted => _adsStarted;

		private static IAdPublisherExtension _activeExtension;

		private AdsOptions _options;
		private AdServiceSettings _settings;
		private IAASettingSO _iaaSettingSo;
		private bool _adsStarted;
		private bool _initializing;
		private readonly HashSet<IAdAdapter> _startingOrStarted = new HashSet<IAdAdapter>();
		private AdConsentManager _consent;
		private bool _privacyFormOpen;

		public async UniTask InitializeAsync(AdsOptions options)
		{
			if (Initialized || _initializing) return;
			_initializing = true;

			_options = options ?? new AdsOptions();
			Context = new AdsContext(_options.Config, _options.UserType, this);
			PublisherExtension = _options.Extension ?? AdPublisherRegistry.CreateExtension() ?? DefaultAdPublisherExtension.Instance;
			_activeExtension = PublisherExtension;
			PublisherExtension.OnInitializing(Context);
			RevenueAdSetting.SetActive(PublisherExtension.GetRevenueSetting());
			Flow = new AdFlow(this, _options);

			_settings = AdServiceSettings.Instance;
			_iaaSettingSo = IAASettingSO.Instance;

			_consent = new AdConsentManager(_settings);
			_consent.OnConsentChanged += TryStartAds;
			var consentTask = _consent.GatherAsync();

			if (_options.StartDelaySeconds > 0)
				await UniTask.Delay(TimeSpan.FromSeconds(_options.StartDelaySeconds));
			await SetMainAds();
			await SetBackFillAds();

			Initialized = true;
			_initializing = false;

			StartAdsWhenAllowedAsync(consentTask).Forget();
		}

		#region Unit id resolution (P0.3)

		private static string GetUnitId(string newId, string oldId)
		{
			return string.IsNullOrWhiteSpace(newId) ? oldId?.Trim() : newId.Trim();
		}
		
		private string GetRemoteOrLocalUnitId(string remoteKey, string newId, string oldId)
		{
			string remoteId = null;
			try
			{
				remoteId = _options?.Config?.Get(remoteKey);
			}
			catch (Exception e)
			{
				Debug.LogWarning($"{LogTag} Remote config '{remoteKey}' unreadable, using local id. {e.Message}");
			}

			if (!string.IsNullOrWhiteSpace(remoteId))
			{
				return remoteId.Trim();
			}

			return GetUnitId(newId, oldId);
		}

		#endregion

		#region Build adapters

		private async UniTask SetMainAds()
		{
			switch (_iaaSettingSo.MainMediation)
			{
				case IAAMediationFlag.Max:
					await SetAdsMaxAppLovin(true);
					break;
				case IAAMediationFlag.GMA:
					await SetAdsAdMob(true);
					break;
				case IAAMediationFlag.IronSource:
					Debug.LogWarning("IronSource is selected as Main Mediation but is not fully implemented yet.");
					await SetNullAds(true);
					break;
				default:
					await SetAdsMaxAppLovin(true);
					break;
			}
		}

		private async UniTask SetBackFillAds()
		{
			switch (_iaaSettingSo.BackfillMediation)
			{
				case IAAMediationFlag.Max:
					await SetAdsMaxAppLovin(false);
					break;
				case IAAMediationFlag.GMA:
					await SetAdsAdMob(false);
					break;
				case IAAMediationFlag.IronSource:
					Debug.LogWarning("IronSource is selected as Backfill Mediation but is not fully implemented yet.");
					await SetNullAds(false);
					break;
				default:
					await SetAdsAdMob(false);
					break;
			}
		}

		private async UniTask SetNullAds(bool isMain)
		{
			IAdAdapter adapter = new NullAdAdapter();
			ApplyDecorators(adapter, null, null, null, null, null, null, null, null, null, null, isMain);
			await UniTask.CompletedTask;
		}

		private async UniTask SetAdsMaxAppLovin(bool isMain)
		{
			IAdAdapter adapter = new NullAdAdapter();
			IBannerAdapter bannerAdapter = null;
			IInterstitialAdapter interstitialAdapter = null;
			IRewardVideoAdapter rewardVideoAdapter = null;
			IAppOpenAdapter appOpenAdapter = null;
			IMRecAdapter mRecAdapter = null;

#if UNITY_ANDROID && MAX_APPLOVIN
			var appKey = GetUnitId(_iaaSettingSo.MaxAndroid.AppID, _settings.AndroidMaxApplovinAppKey);
			adapter = new MaxApplovinAdapter(appKey);

			var appOpenId = GetUnitId(_iaaSettingSo.MaxAndroid.AoaUnitID, _settings.AndroidMaxApplovinAppOpenUnitId);
			if (!string.IsNullOrEmpty(appOpenId)) appOpenAdapter = new MaxApplovinAppOpen(appOpenId);

			var bannerId = GetUnitId(_iaaSettingSo.MaxAndroid.BannerUnitID, _settings.AndroidMaxApplovinBannerUnitId);
			if (!string.IsNullOrEmpty(bannerId)) bannerAdapter = new MaxApplovinBanner(bannerId, _settings.BannerSize, _settings.BannerPosition);

			var interId = GetUnitId(_iaaSettingSo.MaxAndroid.InterstitialUnitID, _settings.AndroidMaxApplovinInterstitialUnitId);
			if (!string.IsNullOrEmpty(interId)) interstitialAdapter = new MaxApplovinInterstitial(interId);

			var rewardId = GetUnitId(_iaaSettingSo.MaxAndroid.RewardUnitID, _settings.AndroidMaxApplovinRewardedVideoUnitId);
			if (!string.IsNullOrEmpty(rewardId)) rewardVideoAdapter = new MaxApplovinRewardVideo(rewardId);

			var mrecId = GetUnitId(_iaaSettingSo.MaxAndroid.MRecUnitID, _settings.AndroidMaxApplovinMRecUnitId);
			if (!string.IsNullOrEmpty(mrecId))
			{
				mRecAdapter = new MaxApplovinMRec(mrecId, _settings.MRecDp, _settings.MRecPosition);
#if COLLAPSIBLE
				_options.MRecCollapsibleInitialize?.Invoke();
#endif
			}
#elif UNITY_IOS && MAX_APPLOVIN
			var appKey = GetUnitId(_iaaSettingSo.MaxIos.AppID, _settings.IOSMaxApplovinAppKey);
			adapter = new MaxApplovinAdapter(appKey);

			var appOpenId = GetUnitId(_iaaSettingSo.MaxIos.AoaUnitID, _settings.IOSMaxApplovinAppOpenUnitId);
			if (!string.IsNullOrEmpty(appOpenId)) appOpenAdapter = new MaxApplovinAppOpen(appOpenId);

			var bannerId = GetUnitId(_iaaSettingSo.MaxIos.BannerUnitID, _settings.IOSMaxApplovinBannerUnitId);
			if (!string.IsNullOrEmpty(bannerId)) bannerAdapter = new MaxApplovinBanner(bannerId, _settings.BannerSize, _settings.BannerPosition);

			var interId = GetUnitId(_iaaSettingSo.MaxIos.InterstitialUnitID, _settings.IOSMaxApplovinInterstitialUnitId);
			if (!string.IsNullOrEmpty(interId)) interstitialAdapter = new MaxApplovinInterstitial(interId);

			var rewardId = GetUnitId(_iaaSettingSo.MaxIos.RewardUnitID, _settings.IOSMaxApplovinRewardedVideoUnitId);
			if (!string.IsNullOrEmpty(rewardId)) rewardVideoAdapter = new MaxApplovinRewardVideo(rewardId);

			var mrecId = GetUnitId(_iaaSettingSo.MaxIos.MRecUnitID, _settings.IOSMaxApplovinMRecUnitId);
			if (!string.IsNullOrEmpty(mrecId)) mRecAdapter = new MaxApplovinMRec(mrecId, _settings.MRecDp, _settings.MRecPosition);
#endif

			ApplyDecorators(adapter, bannerAdapter, interstitialAdapter, null, rewardVideoAdapter, appOpenAdapter, null, mRecAdapter, null, null, null, isMain);
			await UniTask.CompletedTask;
		}

		private async UniTask SetAdsAdMob(bool isMain)
		{
			IAdAdapter adapter = new NullAdAdapter();
			IBannerAdapter bannerAdapter = null;
			IInterstitialAdapter interstitialAdapter = null;
			IInterstitialAdapter interstitialImageAdapter = null;
			IRewardVideoAdapter rewardVideoAdapter = null;
			IAppOpenAdapter appOpenAdapter = null;
			IAppOpenAdapter appOpenResumeAdapter = null;
			IMRecAdapter mRecAdapter = null;
			INativeAdapter nativeAdapter = null;
			INativeAdapter nativeInterAdapter = null;
			INativeAdapter nativeCollapAdapter = null;

#if UNITY_ANDROID && ADMOB
			var appKey = GetUnitId(_iaaSettingSo.GmaAndroid.AppID, _settings.AndroidAdmobAppKey);
			adapter = new AdMobAdapter(appKey);

			var bannerId = GetUnitId(_iaaSettingSo.GmaAndroid.BannerCollapsibleUnitID, _settings.AndroidAdmobBannerUnitId);
			if (!string.IsNullOrEmpty(bannerId)) bannerAdapter = new AdMobCollapsibleBanner(bannerId, _settings.BannerSize, _settings.BannerPosition);

			var interId = GetUnitId(_iaaSettingSo.GmaAndroid.InterstitialUnitID, _settings.AndroidAdmobInterstitialUnitId);
			if (!string.IsNullOrEmpty(interId)) interstitialAdapter = new AdMobInterstitial(interId);

			var interImageId = GetRemoteOrLocalUnitId(AdRemoteConfigKeys.InterImageAdId,
				_iaaSettingSo.GmaAndroid.InterstitialImageUnitID, _settings.AndroidAdmobInterstitialImageUnitId);
			if (!string.IsNullOrEmpty(interImageId)) interstitialImageAdapter = new AdMobInterstitial(interImageId);

			var rewardId = GetUnitId(_iaaSettingSo.GmaAndroid.RewardUnitID, _settings.AndroidAdmobRewardedVideoUnitId);
			if (!string.IsNullOrEmpty(rewardId)) rewardVideoAdapter = new AdmobRewardVideo(rewardId);

			var aoaId = GetRemoteOrLocalUnitId(AdRemoteConfigKeys.OpenAdId,
				_iaaSettingSo.GmaAndroid.AoaUnitID, _settings.AndroidAdmobAppOpenUnitId);
			if (!string.IsNullOrEmpty(aoaId)) appOpenAdapter = new AdMobAppOpen(aoaId);

			var aoaResumeId = GetRemoteOrLocalUnitId(AdRemoteConfigKeys.OpenAdResumeId,
				_iaaSettingSo.GmaAndroid.AoaResumeUnitID, _settings.AndroidAdmobAppOpenResumeUnitId);
			if (!string.IsNullOrEmpty(aoaResumeId)) appOpenResumeAdapter = new AdMobAppOpen(aoaResumeId);

#if ADMOB_NATIVE
			var nativeId = GetRemoteOrLocalUnitId(AdRemoteConfigKeys.NativeAdId,
				_iaaSettingSo.GmaAndroid.NativeUnitID, _settings.AndroidAdmobNativeUnitId);
			if (!string.IsNullOrEmpty(nativeId)) nativeAdapter = new AdMobNative(nativeId, AdFormat.Native);

			var nativeInterId = GetRemoteOrLocalUnitId(AdRemoteConfigKeys.NativeInterstitialAdId,
				_iaaSettingSo.GmaAndroid.NativeInterstitialUnitID, _settings.AndroidAdmobNativeInterUnitId);
			if (!string.IsNullOrEmpty(nativeInterId))
			{
#if COLLAPSIBLE
				// Game-side native popup implementation owns this unit.
				_options.NativeInterstitialUnit?.Invoke(nativeInterId);
#else
				nativeInterAdapter = new AdMobNative(nativeInterId, AdFormat.NativeInter);
#endif
			}

#if COLLAPSIBLE
			var nativeCollapId = GetRemoteOrLocalUnitId(AdRemoteConfigKeys.NativeCollapsibleAdId,
				_iaaSettingSo.GmaAndroid.NativeCollapsibleUnitID, _settings.AndroidAdmobNativeCollapsibleUnitId);
			if (!string.IsNullOrEmpty(nativeCollapId))
			{
				_options.NativeCollapsibleUnit?.Invoke(nativeCollapId);
			}
#endif
#endif // ADMOB_NATIVE

#elif UNITY_IOS && ADMOB
			var appKey = GetUnitId(_iaaSettingSo.GmaIos.AppID, _settings.IOSAdmobAppKey); // the legacy logic had a bug using appOpenUnitId
			adapter = new AdMobAdapter(appKey);

			var bannerId = GetUnitId(_iaaSettingSo.GmaIos.BannerCollapsibleUnitID, _settings.IOSAdmobBannerUnitId);
			if (!string.IsNullOrEmpty(bannerId)) bannerAdapter = new AdMobCollapsibleBanner(bannerId, _settings.BannerSize, _settings.BannerPosition);

			var interId = GetUnitId(_iaaSettingSo.GmaIos.InterstitialUnitID, _settings.IOSAdmobInterstitialUnitId);
			if (!string.IsNullOrEmpty(interId)) interstitialAdapter = new AdMobInterstitial(interId);

			var interImageId = GetUnitId(_iaaSettingSo.GmaIos.InterstitialImageUnitID, _settings.IOSAdmobInterstitialUnitId);
			if (!string.IsNullOrEmpty(interImageId)) interstitialImageAdapter = new AdMobInterstitial(interImageId);

			var rewardId = GetUnitId(_iaaSettingSo.GmaIos.RewardUnitID, _settings.IOSAdmobRewardedVideoUnitId);
			if (!string.IsNullOrEmpty(rewardId)) rewardVideoAdapter = new AdmobRewardVideo(rewardId);

			var aoaId = GetUnitId(_iaaSettingSo.GmaIos.AoaUnitID, _settings.IOSAdmobAppOpenUnitId);
			if (!string.IsNullOrEmpty(aoaId)) appOpenAdapter = new AdMobAppOpen(aoaId);

			var aoaResumeId = GetRemoteOrLocalUnitId(AdRemoteConfigKeys.OpenAdResumeId,
				_iaaSettingSo.GmaIos.AoaResumeUnitID, _settings.IOSAdmobAppOpenResumeUnitId);
			if (!string.IsNullOrEmpty(aoaResumeId)) appOpenResumeAdapter = new AdMobAppOpen(aoaResumeId);
#endif

			ApplyDecorators(adapter, bannerAdapter, interstitialAdapter, interstitialImageAdapter, rewardVideoAdapter, appOpenAdapter, appOpenResumeAdapter, mRecAdapter, nativeAdapter, nativeInterAdapter, nativeCollapAdapter, isMain);
			await UniTask.CompletedTask;
		}

		private void ApplyDecorators(
			IAdAdapter adapter, IBannerAdapter banner, IInterstitialAdapter inter,
			IInterstitialAdapter interImage, IRewardVideoAdapter reward, IAppOpenAdapter appOpen,
			IAppOpenAdapter appOpenResume, IMRecAdapter mrec, INativeAdapter native,
			INativeAdapter nativeInter, INativeAdapter nativeCollap, bool isMain)
		{
			bool EnabledFormat(AnalyticsProvider provider, IAAFormatType format) =>
				PublisherExtension.ShouldAttachDefaultTracker(provider, format);

			if (banner != null) banner = new AutoRequestBanner(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), banner);
			if (inter != null) inter = new AutoRequestInterstitial(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), inter);
			if (interImage != null) interImage = new AutoRequestInterstitial(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), interImage);
			if (reward != null) reward = new AutoRequestRewardVideo(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), reward);
			if (appOpen != null) appOpen = new AutoRequestAppOpen(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), appOpen);
			if (appOpenResume != null) appOpenResume = new AutoRequestAppOpen(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), appOpenResume);
			if (mrec != null) mrec = new AutoRequestMRec(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), mrec);
			if (native != null) native = new AutoRequestNative(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), native);
			if (nativeInter != null) nativeInter = new AutoRequestNative(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), nativeInter);
			if (nativeCollap != null) nativeCollap = new AutoRequestNative(new ExponentialCooldown(_settings.MaxRetryAttemptRequest, _settings.BaseRetryDelay), nativeCollap);

#if FIREBASE_ANALYTICS
			if (RevenueAdSetting.Active.ActiveProviders.HasFlag(AnalyticsProvider.Firebase))
			{
				if (banner != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.Banner)) banner = new FirebaseAdRevenueBanner(banner);
				if (inter != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.Interstitial)) inter = new FirebaseAdRevenueInterstitial(inter);
				if (interImage != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.InterstitialImage)) interImage = new FirebaseAdRevenueInterstitial(interImage);
				if (reward != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.Reward)) reward = new FirebaseAdRevenueRewardVideo(reward);
				if (appOpen != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.Aoa)) appOpen = new FirebaseAdRevenueAppOpen(appOpen);
				if (appOpenResume != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.AoaResume)) appOpenResume = new FirebaseAdRevenueAppOpen(appOpenResume);
				if (mrec != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.MRec)) mrec = new FirebaseAdRevenueMRec(mrec);
				if (native != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.Native)) native = new FirebaseAdRevenueNative(native);
				if (nativeInter != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.NativeInterstitial)) nativeInter = new FirebaseAdRevenueNative(nativeInter);
				if (nativeCollap != null && EnabledFormat(AnalyticsProvider.Firebase, IAAFormatType.NativeCollapsible)) nativeCollap = new FirebaseAdRevenueNative(nativeCollap);
			}
#endif

#if ADJUST_ANALYTICS
			if (RevenueAdSetting.Active.ActiveProviders.HasFlag(AnalyticsProvider.Adjust))
			{
				if (banner != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.Banner)) banner = new AdjustAdRevenueBanner(banner);
				if (inter != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.Interstitial)) inter = new AdjustAdRevenueInterstitial(inter);
				if (interImage != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.InterstitialImage)) interImage = new AdjustAdRevenueInterstitial(interImage);
				if (reward != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.Reward)) reward = new AdjustAdRevenueRewardVideo(reward);
				if (appOpen != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.Aoa)) appOpen = new AdjustAdRevenueAppOpen(appOpen);
				if (appOpenResume != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.AoaResume)) appOpenResume = new AdjustAdRevenueAppOpen(appOpenResume);
				if (mrec != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.MRec)) mrec = new AdjustAdRevenueMRec(mrec);
				if (native != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.Native)) native = new AdjustAdRevenueNative(native);
				if (nativeInter != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.NativeInterstitial)) nativeInter = new AdjustAdRevenueNative(nativeInter);
				if (nativeCollap != null && EnabledFormat(AnalyticsProvider.Adjust, IAAFormatType.NativeCollapsible)) nativeCollap = new AdjustAdRevenueNative(nativeCollap);
			}
#endif

#if APPSFLYER_ANALYTICS
			if (RevenueAdSetting.Active.ActiveProviders.HasFlag(AnalyticsProvider.AppsFlyer))
			{
				if (banner != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.Banner)) banner = new AppsFlyerAdRevenueBanner(banner);
				if (inter != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.Interstitial)) inter = new AppsFlyerAdRevenueInterstitial(inter);
				if (interImage != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.InterstitialImage)) interImage = new AppsFlyerAdRevenueInterstitial(interImage);
				if (reward != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.Reward)) reward = new AppsFlyerAdRevenueRewardsVideo(reward);
				if (appOpen != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.Aoa)) appOpen = new AppsFlyerAdRevenueAppOpen(appOpen);
				if (appOpenResume != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.AoaResume)) appOpenResume = new AppsFlyerAdRevenueAppOpen(appOpenResume);
				if (mrec != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.MRec)) mrec = new AppsFlyerAdRevenueMRec(mrec);
				if (native != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.Native)) native = new AppsFlyerAdRevenueNative(native);
				if (nativeInter != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.NativeInterstitial)) nativeInter = new AppsFlyerAdRevenueNative(nativeInter);
				if (nativeCollap != null && EnabledFormat(AnalyticsProvider.AppsFlyer, IAAFormatType.NativeCollapsible)) nativeCollap = new AppsFlyerAdRevenueNative(nativeCollap);
			}
#endif

			if (banner != null) banner = PublisherExtension.DecorateBanner(banner);
			if (inter != null) inter = PublisherExtension.DecorateInterstitial(inter, false);
			if (interImage != null) interImage = PublisherExtension.DecorateInterstitial(interImage, true);
			if (reward != null) reward = PublisherExtension.DecorateRewardVideo(reward);
			if (appOpen != null) appOpen = PublisherExtension.DecorateAppOpen(appOpen, false);
			if (appOpenResume != null) appOpenResume = PublisherExtension.DecorateAppOpen(appOpenResume, true);
			if (mrec != null) mrec = PublisherExtension.DecorateMRec(mrec);
			if (native != null) native = PublisherExtension.DecorateNative(native, IAAFormatType.Native);
			if (nativeInter != null) nativeInter = PublisherExtension.DecorateNative(nativeInter, IAAFormatType.NativeInterstitial);
			if (nativeCollap != null) nativeCollap = PublisherExtension.DecorateNative(nativeCollap, IAAFormatType.NativeCollapsible);

			if (banner != null) adapter.SetBanner(banner);
			if (inter != null) adapter.SetInterstitial(inter);
			if (interImage != null) adapter.SetInterstitialImage(interImage);
			if (reward != null) adapter.SetRewardVideo(reward);
			if (appOpen != null) adapter.SetAppOpen(appOpen);
			if (appOpenResume != null) adapter.SetAppOpenResume(appOpenResume);
			if (mrec != null) adapter.SetMRec(mrec);
			if (native != null) adapter.SetNative(native);
			if (nativeInter != null) adapter.SetNativeInter(nativeInter);
			if (nativeCollap != null) adapter.SetNativeCollapsible(nativeCollap);

			if (isMain)
			{
				Ad?.Dispose();
				Ad = adapter;
			}
			else
			{
				AdBackFill?.Dispose();
				AdBackFill = adapter;
			}
		}

		#endregion

		#region Start SDKs (only after consent)

		private async UniTaskVoid StartAdsWhenAllowedAsync(UniTask consentTask)
		{
			try
			{
				await consentTask;
			}
			catch (Exception e)
			{
				Debug.LogException(e);
			}

			TryStartAds();
		}

		private void TryStartAds()
		{
			if (!Initialized)
			{
				return;
			}

#if MAX_APPLOVIN
			MaxSdk.SetHasUserConsent(CanRequestAds);
#endif

			if (!CanRequestAds)
			{
				Debug.LogWarning($"{LogTag} Consent does not allow ad requests yet. Ad SDKs NOT started; will retry on resume / after privacy form.");
				return;
			}

			StartAdapter(Ad);
			StartAdapter(AdBackFill);
		}

		private void StartAdapter(IAdAdapter adapter)
		{
			if (adapter != null && _startingOrStarted.Add(adapter))
				StartAdapterAsync(adapter).Forget();
		}

		private async UniTask StartAdapterAsync(IAdAdapter adapter)
		{
			var cancellation = this.GetCancellationTokenOnDestroy();
			bool started = false;
			try
			{
				var delaySeconds = Mathf.Clamp(_settings.BaseRetryDelay, 1, 60);
				for (int attempt = 0; CanRequestAds && (adapter == Ad || adapter == AdBackFill); attempt++)
				{
					var result = new UniTaskCompletionSource<bool>();
					try { adapter.Initialize(ok => result.TrySetResult(ok)); }
					catch (Exception e)
					{
						Debug.LogException(e);
						result.TrySetResult(false);
					}
					var initTimeout = TimeSpan.FromSeconds(Mathf.Max(1f, _options.AdapterInitTimeoutSeconds));
					var (initTimedOut, initialized) = await result.Task.AttachExternalCancellation(cancellation)
						.TimeoutWithoutException(initTimeout, DelayType.Realtime);
					if (initTimedOut) Debug.LogWarning($"{LogTag} {adapter.GetType().Name} init timed out after {initTimeout.TotalSeconds}s, retrying.");
					await UniTask.SwitchToMainThread(cancellation);
					if (adapter != Ad && adapter != AdBackFill) return;
					if (initialized && CanRequestAds)
					{
						started = true;
						if (!(adapter is NullAdAdapter) || (Ad is NullAdAdapter && AdBackFill is NullAdAdapter))
							_adsStarted = true;
						LoadAds(adapter);
						return;
					}
					if (!CanRequestAds || attempt >= _settings.MaxRetryAttemptRequest) return;
					await UniTask.Delay(TimeSpan.FromSeconds(delaySeconds), DelayType.Realtime, cancellationToken: cancellation);
					delaySeconds = Math.Min(delaySeconds * 2, 60);
				}
			}
			finally
			{
				if (!started) _startingOrStarted.Remove(adapter);
			}
		}

		private static void LoadAds(IAdAdapter adapter)
		{
			adapter.Banner?.Load();
			adapter.Interstitial?.Load();
			adapter.InterstitialImage?.Load();
			adapter.RewardVideo?.Load();
			adapter.AppOpen?.Load();
			adapter.AppOpenResume?.Load();
			adapter.MRec?.Load();
			adapter.Native?.Load();
			adapter.NativeInter?.Load();
			adapter.NativeCollapsible?.Load();
		}

		private void OnApplicationPause(bool paused)
		{
			if (paused || !Initialized || IsConsentBusy)
			{
				return;
			}

			if (CanRequestAds) TryStartAds();
			else RetryConsentAsync().Forget();
		}

		private async UniTaskVoid RetryConsentAsync()
		{
			await _consent.GatherAsync();
			TryStartAds();
		}

		#endregion

		#region Consent (delegated to AdConsentManager)

		public bool IsConsentBusy => _privacyFormOpen || _consent == null || _consent.InProgress;
		public bool CanRequestAds => _consent != null && _consent.CanRequestAds;

		public bool IsPrivacyOptionsRequired => _consent != null && _consent.IsPrivacyOptionsRequired;

		public void ShowPrivacyOptionsForm(Action<string> onComplete = null)
		{
			if (_consent == null)
			{
				onComplete?.Invoke("Ads runtime not initialized");
				return;
			}

			_privacyFormOpen = true;
			try
			{
				_consent.ShowPrivacyOptionsForm(error =>
				{
					_privacyFormOpen = false;
					onComplete?.Invoke(error);
				});
			}
			catch
			{
				_privacyFormOpen = false;
				throw;
			}
		}

		public void ResetConsentForDebug()
		{
			_consent?.ResetForDebug();
		}

		#endregion

		public void SetPause(bool pause)
		{
			Ad?.SetPause(pause);
		}

		public void TrackRewardedOffer(AdPlacement placement)
		{
			if (placement == null || string.IsNullOrEmpty(placement.Location))
			{
				return;
			}

			PublisherExtension?.TrackRewardedOffer(placement);
		}

		internal static void TrackOffer(AdPlacement placement)
		{
			if (placement == null || string.IsNullOrEmpty(placement.Location))
			{
				return;
			}

			_activeExtension?.TrackRewardedOffer(placement);
		}
	}
}
