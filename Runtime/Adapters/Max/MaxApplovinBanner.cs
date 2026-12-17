using System;
using UnityEngine;
using com.ktgame.ads.core;

namespace com.ktgame.ads.max_applovin
{
    public class MaxApplovinBanner : IBannerAdapter, IAdRefreshControl
    {
        protected string UnitId { private set; get; }
        public event Action<AdError> OnLoadFailed;
        public event Action<AdPlacement> OnLoadSucceeded;
        public event Action<ImpressionData> OnImpressionSuccess;

        protected AdPlacement AdPlacement { private set; get; }
        protected BannerSize AdSize { private set; get; }
        protected BannerPosition AdPosition { private set; get; }

        public MaxApplovinBanner(string unitId, BannerSize bannerSize, BannerPosition bannerPosition)
        {
            UnitId = unitId;
            AdSize = bannerSize;
            AdPosition = bannerPosition;
            AdPlacement = new AdPlacement("Banner");
#if MAX_APPLOVIN
            MaxSdkCallbacks.Banner.OnAdLoadedEvent += LoadSucceedHandler;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += LoadFailedHandler;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += AdRevenuePaidHandler;
#endif
        }

        private bool _created;
        private bool _lastLoadFailed;

        private bool? autoRefresh;

        public void SetAutoRefresh(bool enabled)
        {
            autoRefresh = enabled;
#if MAX_APPLOVIN
            if (!_created) return;
            if (enabled) MaxSdk.StartBannerAutoRefresh(UnitId);
            else MaxSdk.StopBannerAutoRefresh(UnitId);
#endif
        }

        public void Refresh()
        {
#if MAX_APPLOVIN
            if (_created) MaxSdk.LoadBanner(UnitId);
            else Load();
#endif
        }

        public void Load()
        {
#if MAX_APPLOVIN
            if (!_created)
            {
                MaxSdk.CreateBanner(UnitId, AdPosition.ToMaxApplovinBannerPosition());
                MaxSdk.SetBannerBackgroundColor(UnitId, Color.black);
                MaxSdk.SetBannerPlacement(UnitId, AdPlacement.Location);
                _created = true;
                if (autoRefresh.HasValue) SetAutoRefresh(autoRefresh.Value);
                return;
            }

            if (_lastLoadFailed)
            {
                MaxSdk.LoadBanner(UnitId);
            }
#endif
        }

        public void SetBackgroundColor(Color color)
        {
#if MAX_APPLOVIN    
            MaxSdk.SetBannerBackgroundColor(UnitId, color);
#endif
        }

        public void Show()
        {
#if MAX_APPLOVIN    
			MaxSdk.UpdateBannerPosition(UnitId, AdPosition.ToMaxApplovinBannerPosition());
            MaxSdk.ShowBanner(UnitId);
#endif
        }

        public void Hide()
        {
#if MAX_APPLOVIN    
            MaxSdk.HideBanner(UnitId);
#endif
        }

        public void Dispose()
        {
#if MAX_APPLOVIN
			MaxSdkCallbacks.Banner.OnAdLoadedEvent -= LoadSucceedHandler;
			MaxSdkCallbacks.Banner.OnAdLoadFailedEvent -= LoadFailedHandler;
			MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent -= AdRevenuePaidHandler;
    
            MaxSdk.DestroyBanner(UnitId);
            _created = false;
            _lastLoadFailed = false;
#endif
        }

#if MAX_APPLOVIN    
        private void AdRevenuePaidHandler(string adUnitIdentifier, MaxSdkBase.AdInfo adInfo)
        {
			if (adUnitIdentifier != UnitId) return;
            var impressionData = adInfo.ToImpressionData(AdFormat.Banner);
            OnImpressionSuccess?.Invoke(impressionData);
        }

        private void LoadFailedHandler(string adUnitIdentifier, MaxSdkBase.ErrorInfo errorInfo)
        {
			if (adUnitIdentifier != UnitId) return;
            _lastLoadFailed = true;
            OnLoadFailed?.Invoke(errorInfo.Code.ToErrorCode(AdPlacement));
        }

        private void LoadSucceedHandler(string adUnitIdentifier, MaxSdkBase.AdInfo adInfo)
        {
			if (adUnitIdentifier != UnitId) return;
            _lastLoadFailed = false;
            OnLoadSucceeded?.Invoke(AdPlacement);
        }
#endif
    }
}