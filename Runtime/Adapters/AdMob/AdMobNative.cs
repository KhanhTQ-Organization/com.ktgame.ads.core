using System;
using System.Collections.Generic;

#if APPSFLYER_ANALYTICS
using AppsFlyerSDK;
#endif

using com.ktgame.ads.core;
using com.ktgame.services.ads;
using Cysharp.Threading.Tasks;

#if ADMOB
using GoogleMobileAds.Api;
#endif

using UnityEngine;
using AdError = com.ktgame.ads.core.AdError;
using AdFormat = com.ktgame.ads.core.AdFormat;

namespace com.ktgame.ads.admob
{
    public class AdMobNative : INativeAdapter
    {
        protected string UnitId { private set; get; }

        public AdFormat AdFormat => _format;
        public event Action<AdPlacement> OnLoadSucceeded;
        public event Action<AdError> OnLoadFailed;
        public event Action<AdPlacement> OnClicked;
        public event Action<AdPlacement> OnShowSucceeded;
        public event Action<ImpressionData> OnPaid;
        public event Action OnClosed;
        public event Action<ImpressionData> OnImpressionSuccess;
        private AdPlacement AdPlacement { get; }
        private AdFormat _format;
        private bool _isLoading = false;
        private bool _isRegistered;
        private int _retry = 0;
        
#if ADMOB_NATIVE
        public NativeAd CurrentNativeAd => _nativeAd;

        private AdLoader _adLoader;
        private NativeAd _nativeAd;
        public bool IsReady => _nativeAd != null;
#else
		public bool IsReady => true;
#endif

        private readonly int _maxPreloadCount = 2;

        public AdMobNative(string unitId, AdFormat adFormat)
        {
            UnitId = unitId;
            _format  = adFormat;
            AdPlacement = new AdPlacement("Native");
        }

        public void Load()
        {
            LoadAsync().Forget();
        }

        private async UniTask LoadAsync()
        {
            if (_isLoading) return;

            _isLoading = true;
            
#if ADMOB_NATIVE
            if (_nativeAd != null)
            {
                DestroyNative();
            }

            UniTask.WaitUntil(() => _nativeAd == null).ContinueWith(() =>
            {

                Debug.Log($"[Native] Loading native ad {UnitId}.");

                _adLoader = new AdLoader.Builder(UnitId)
                    .ForNativeAd()
                    .Build();

                _adLoader.OnNativeAdLoaded += OnLoadSucceededHandler;
                _adLoader.OnAdFailedToLoad += OnLoadFailedHandler;
                _adLoader.OnNativeAdClicked += ClickedHandler;
                _adLoader.OnNativeAdClosed += ClosedHandler;

                _adLoader.LoadAd(new AdRequest());

            }).Forget();
#endif
        }

        public void Show()
        {
            if (!IsReady)
            {
                Debug.LogWarning("No Native Ads ready to show.");
                return;
            }

            OnShowSucceeded?.Invoke(AdPlacement);

            Load();
        }

        public void Hide()
        {

        }

        public void Dispose()
        {
#if ADMOB_NATIVE
            if (_nativeAd != null)
            {
                _adLoader.OnNativeAdLoaded -= OnLoadSucceededHandler;
                _adLoader.OnAdFailedToLoad -= OnLoadFailedHandler;
                _adLoader.OnNativeAdClicked -= ClickedHandler;
                _adLoader.OnNativeAdClosed -= ClosedHandler;
                _adLoader = null;
            }
            
            DestroyNative();
#endif
        }

#if ADMOB_NATIVE
        private void OnLoadSucceededHandler(object sender, NativeAdEventArgs nativeAdEventArgs)
        {
            _isLoading = false;
            _retry = 0;
            
            DestroyNative();

            UnityMainThreadDispatcher.Instance.Enqueue(() =>
            {
                _nativeAd = nativeAdEventArgs.nativeAd;
                _nativeAd.OnPaidEvent += OnNativeAdImpression;
                OnLoadSucceeded?.Invoke(AdPlacement);
            });
        }

        private void OnNativeAdImpression(object sender, AdValueEventArgs e)
        {
            double revenue = e.AdValue.Value / 1000000d;
            var impressionData = new ImpressionData(AdPlatform.Admob, "unknow", UnitId, AdFormat.Native, _format.ToString(), "USD", revenue);
            OnPaid?.Invoke(impressionData);
            OnImpressionSuccess?.Invoke(impressionData);
        }

        private void OnLoadFailedHandler(object sender, AdFailedToLoadEventArgs adFailedEventArgs)
        {
            _isLoading = false;
            
            var adError = AdMobExtensions.ToAdError(adFailedEventArgs.LoadAdError, AdPlacement);
            OnLoadFailed?.Invoke(adError);
            Debug.LogError($"Native ad failed:{adFailedEventArgs.LoadAdError.GetCode()} - {adFailedEventArgs.LoadAdError.GetMessage()}");
        }

#endif
        private void ClosedHandler(object sender, EventArgs eventArgs)
        {
            OnClosed?.Invoke();
        }

        private void ClickedHandler(object sender, EventArgs eventArgs)
        {
            OnClicked?.Invoke(AdPlacement);
        }
        
        private void DestroyNative()
        {
#if ADMOB_NATIVE
if (_nativeAd != null)
            {
                var ad = _nativeAd;
                _nativeAd = null;
                _isRegistered = false;
                
                try
                {
                    UnityMainThreadDispatcher.Instance.Enqueue(() =>
                    {
                        try
                        {
                            ad.OnPaidEvent -= OnNativeAdImpression;
                            ad.Destroy();
                        }
                        catch
                        {
                            Debug.LogWarning("[Native] DestroyNative - Exception when destroying native ad.");
                        }
                    });
                }
                catch
                {
                    Debug.LogWarning("[Native] DestroyNative - Exception when destroying native ad.");
                }
            }
#endif
        }
    }
}