using System;
using System.Collections.Generic;
using com.ktgame.ads.core;
#if ADMOB
using GoogleMobileAds.Api;
#endif
using AdError = com.ktgame.ads.core.AdError;
using AdFormat = com.ktgame.ads.core.AdFormat;

namespace com.ktgame.ads.admob
{
	public class AdmobRewardVideo : IRewardVideoAdapter
	{
		public event Action OnLoadSucceeded;
		public event Action<AdError> OnLoadFailed;
		public event Action<AdError> OnShowFailed;
		public event Action OnVideoOpened;
		public event Action OnVideoClosed;
		public event Action OnVideoClicked;
		public event Action<AdPlacement> OnRewarded;
		public event Action<ImpressionData> OnImpressionSuccess;
		public event Action<ImpressionData> OnPaid;

#if ADMOB
		public bool IsReady => RewardedAd != null && RewardedAd.CanShowAd();
#else
        public bool IsReady => true;
#endif
		
		protected string UnitId { private set; get; }
		protected AdPlacement AdPlacement { private set; get; }
#if ADMOB
		protected RewardedAd RewardedAd { private set; get; }
#endif

		private bool _isLoading = false;
		
		public AdmobRewardVideo(string unitId)
		{
			UnitId = unitId;
			AdPlacement = new AdPlacement("RewardVideo");
		}

		public void Load()
		{
			if (IsReady)
			{
				return;
			}
#if ADMOB
			if (_isLoading)
			{
				return;
			}

			_isLoading = true;

			AdRequest request = new AdRequest();
			RewardedAd.Load(UnitId, request, (ad, error) =>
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
					OnLoadFailed?.Invoke(new AdError(AdPlacement, AdErrorCode.NoFill, "No ads are currently eligible for your device."));
					return;
				}
				
				Dispose();
				RewardedAd = ad;
				OnLoadSucceeded?.Invoke();
				
				RewardedAd.OnAdImpressionRecorded += ImpressionSuccessHandler;
				RewardedAd.OnAdClicked += ClickedHandler;
				RewardedAd.OnAdFullScreenContentOpened += ShowSucceededHandler;
				RewardedAd.OnAdFullScreenContentClosed += ClosedHandler;
				RewardedAd.OnAdFullScreenContentFailed += ShowFailedHandler;
				RewardedAd.OnAdPaid += AdRevenuePaidHandler;
			});
#endif
		}
		
#if ADMOB
		private void DestroyAd()
		{
			if (RewardedAd != null)
			{
				RewardedAd.OnAdImpressionRecorded -= ImpressionSuccessHandler;
				RewardedAd.OnAdClicked -= ClickedHandler;
				RewardedAd.OnAdFullScreenContentOpened -= ShowSucceededHandler;
				RewardedAd.OnAdFullScreenContentClosed -= ClosedHandler;
				RewardedAd.OnAdFullScreenContentFailed -= ShowFailedHandler;
				RewardedAd.OnAdPaid -= AdRevenuePaidHandler;
				RewardedAd.Destroy();
				RewardedAd = null;
			}
		}
#endif

		private void ImpressionSuccessHandler()
		{
			// Removed to prevent duplicate impression events (handled by AdRevenuePaidHandler)
		}

		public void Show(AdPlacement adPlacement)
		{
			AdPlacement = adPlacement;
			if (!IsReady)
			{
				OnShowFailed?.Invoke(new AdError(adPlacement, AdErrorCode.NoAdToShow, "Rewarded ad is not ready."));
				return;
			}

#if ADMOB
			RewardedAd.Show(_ => OnRewarded?.Invoke(adPlacement));
#endif
		}

#if ADMOB
		

		private void OnShowRewarded(Reward obj)
		{
			OnRewarded?.Invoke(AdPlacement);
		}

		private void AdRevenuePaidHandler(AdValue adValue)
		{
			var impressionData = adValue.ToImpressionData(UnitId, AdFormat.RewardedVideo, RewardedAd?.GetResponseInfo());
			OnPaid?.Invoke(impressionData);
			OnImpressionSuccess?.Invoke(impressionData);
		}
		
		private void ShowFailedHandler(GoogleMobileAds.Api.AdError error)
		{
			var adError = AdMobExtensions.ToAdError(error, AdPlacement);
			OnShowFailed?.Invoke(adError);
		}

		private void ShowSucceededHandler()
		{
			OnVideoOpened?.Invoke();
		}

		private void ClickedHandler()
		{
			OnVideoClicked?.Invoke();
		}

		private void ClosedHandler()
		{
			OnVideoClosed?.Invoke();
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
