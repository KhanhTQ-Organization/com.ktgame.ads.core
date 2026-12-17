using System;

#if APPSFLYER_ANALYTICS
using AppsFlyerSDK;
#endif

using com.ktgame.ads.core;

namespace com.ktgame.ads.max_applovin
{
    // Adapter mỏng: chỉ chuyển callback MAX -> event. Logic chống trùng reward / reward về muộn do AdManager xử lý.
    public class MaxApplovinRewardVideo : IRewardVideoAdapter
    {
        protected string UnitId { private set; get; }
        public event Action OnLoadSucceeded;
        public event Action<AdError> OnLoadFailed;
        public event Action<AdError> OnShowFailed;
        public event Action OnVideoOpened;
        public event Action OnVideoClosed;
        public event Action OnVideoClicked;
        public event Action<AdPlacement> OnRewarded;
        public event Action<ImpressionData> OnImpressionSuccess;
        public event Action<ImpressionData> OnPaid;

#if MAX_APPLOVIN
        public bool IsReady => MaxSdk.IsRewardedAdReady(UnitId);
#else
        public bool IsReady => true;
#endif
        protected AdPlacement AdPlacement { private set; get; }

        public MaxApplovinRewardVideo(string unitId)
        {
            UnitId = unitId;
#if MAX_APPLOVIN
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += LoadSucceededHandler;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += LoadFailedHandler;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += ShowFailedHandler;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += ShowSucceededHandler;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += ClickedHandler;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += ClosedHandler;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += ReceivedRewardHandler;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += RevenuePaidHandler;
#endif
        }

        public void Load()
        {
#if MAX_APPLOVIN
            if (MaxSdk.IsInitialized() && !IsReady)
            {
                MaxSdk.LoadRewardedAd(UnitId);
            }
#endif
        }

        public void Show(AdPlacement adPlacement)
        {
            AdPlacement = adPlacement;
#if MAX_APPLOVIN
            if (!IsReady)
            {
                OnShowFailed?.Invoke(new AdError(adPlacement, AdErrorCode.NoAdToShow, "Rewarded ad is not ready."));
                return;
            }
            MaxSdk.ShowRewardedAd(UnitId, adPlacement?.Location);
#endif
        }

#if MAX_APPLOVIN
        private void LoadSucceededHandler(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != UnitId) return;
            OnLoadSucceeded?.Invoke();
        }

        private void LoadFailedHandler(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (adUnitId != UnitId) return;
            OnLoadFailed?.Invoke(errorInfo.Code.ToErrorCode(AdPlacement));
        }

        private void ShowFailedHandler(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != UnitId) return;
            OnShowFailed?.Invoke(errorInfo.Code.ToErrorCode(AdPlacement));
        }

        private void ShowSucceededHandler(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != UnitId) return;
            OnVideoOpened?.Invoke();
        }

        private void ClickedHandler(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != UnitId) return;
            OnVideoClicked?.Invoke();
        }

        private void ClosedHandler(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != UnitId) return;
            OnVideoClosed?.Invoke();
        }

        private void ReceivedRewardHandler(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != UnitId) return;
            OnRewarded?.Invoke(AdPlacement);
        }

        private void RevenuePaidHandler(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (adUnitId != UnitId) return;
            var impressionData = adInfo.ToImpressionData(AdFormat.RewardedVideo, AdPlacement?.Location);
            OnPaid?.Invoke(impressionData);
            OnImpressionSuccess?.Invoke(impressionData);
        }
#endif

        public void Dispose()
        {
#if MAX_APPLOVIN
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= LoadSucceededHandler;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= LoadFailedHandler;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= ShowFailedHandler;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= ShowSucceededHandler;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= ClickedHandler;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= ClosedHandler;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= ReceivedRewardHandler;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= RevenuePaidHandler;
#endif
        }
    }
}
