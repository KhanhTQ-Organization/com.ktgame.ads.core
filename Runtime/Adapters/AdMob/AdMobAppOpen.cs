using System;
using com.ktgame.ads.core;
using UnityEngine;

#if ADMOB
using GoogleMobileAds.Api;
#endif

using AdError = com.ktgame.ads.core.AdError;
using AdFormat = com.ktgame.ads.core.AdFormat;

namespace com.ktgame.ads.admob
{
    public class AdMobAppOpen : IAppOpenAdapter
    {
        protected string UnitId { private set; get; }
        public event Action<AdError> OnLoadFailed;
        public event Action OnLoadSucceeded;
        public event Action<AdError> OnShowFailed;
        public event Action<AdPlacement> OnShowSucceeded;
        public event Action<AdPlacement> OnClicked;
        public event Action OnClosed;
        public event Action<ImpressionData> OnImpressionSuccess;
        public event Action<AppState> OnAppStateChanged;
        private AdPlacement AdPlacement { get; }
        private bool _isLoading = false;
        
#if ADMOB
        protected AppOpenAd AppOpenAd { private set; get; }
#endif
        
#if ADMOB
        private double _loadedAt;
        public bool IsReady => AppOpenAd != null && AppOpenAd.CanShowAd()
            && Time.realtimeSinceStartupAsDouble - _loadedAt < TimeSpan.FromHours(4).TotalSeconds;
#else
        public bool IsReady => false;
#endif
        
        public AdMobAppOpen(string unitId)
        {
            UnitId = unitId;
            AdPlacement = new AdPlacement("AppOpen");
        }
        
        public void Load()
        {
#if ADMOB
           if (_isLoading)
            {
                return;
            }

            _isLoading = true;

            AdRequest request = new AdRequest();
            AppOpenAd.Load(UnitId, request, (ad, error) =>
            {
                _isLoading = false;
                if (error != null)
                {
                    var adError = AdMobExtensions.ToAdError(error, AdPlacement);
                    OnLoadFailed?.Invoke(adError);
                    return;
                }
                if (ad == null)
                {
                    OnLoadFailed?.Invoke(new AdError(AdPlacement, AdErrorCode.NoFill, "Empty App Open response."));
                    return;
                }
                _loadedAt = Time.realtimeSinceStartupAsDouble;
                Dispose();
                AppOpenAd = ad;
                OnLoadSucceeded?.Invoke();
                AppOpenAd.OnAdImpressionRecorded += ImpressionSuccessHandler;
                AppOpenAd.OnAdClicked += ClickedHandler;
                AppOpenAd.OnAdFullScreenContentOpened += ShowSucceededHandler;
                AppOpenAd.OnAdFullScreenContentClosed += ClosedHandler;
                AppOpenAd.OnAdFullScreenContentFailed += ShowFailedHandler;
                AppOpenAd.OnAdPaid += AdRevenuePaidHandler;
            });
#endif
        }

        public void Show()
        {
            if (IsReady)
            {
#if ADMOB
                AppOpenAd.Show();
#endif
            }
            else
            {
                OnShowFailed?.Invoke(new AdError(AdPlacement,AdErrorCode.NoAdToShow,"An error occurred while trying to show the ad."));
            }
        }
        
#if ADMOB
        private void DestroyAd()
        {
            if (AppOpenAd != null)
            {
                AppOpenAd.OnAdImpressionRecorded -= ImpressionSuccessHandler;
                AppOpenAd.OnAdClicked -= ClickedHandler;
                AppOpenAd.OnAdFullScreenContentOpened -= ShowSucceededHandler;
                AppOpenAd.OnAdFullScreenContentClosed -= ClosedHandler;
                AppOpenAd.OnAdFullScreenContentFailed -= ShowFailedHandler;
                AppOpenAd.OnAdPaid -= AdRevenuePaidHandler;
                AppOpenAd.Destroy();
                AppOpenAd = null;
            }
        }

        private void AdRevenuePaidHandler(AdValue adValue)
        {
            var impressionData = adValue.ToImpressionData(UnitId, AdFormat.AppOpen, AppOpenAd?.GetResponseInfo());
            OnImpressionSuccess?.Invoke(impressionData);
        }

        private void ImpressionSuccessHandler()
        {
            // Removed to prevent duplicate impression events (handled by AdRevenuePaidHandler)
        }

        private void ClickedHandler()
        {
            OnClicked?.Invoke(AdPlacement);
        }

        private void ShowSucceededHandler()
        {
            OnShowSucceeded?.Invoke(AdPlacement);
        }

        private void ClosedHandler()
        {
            OnClosed?.Invoke();
        }

        private void ShowFailedHandler(GoogleMobileAds.Api.AdError adError)
        {
            var error = AdMobExtensions.ToAdError(adError, AdPlacement);
            OnShowFailed?.Invoke(error);
        }
#endif
    
        public void Dispose()
        {
#if ADMOB
            DestroyAd();
#endif
        }
}
}