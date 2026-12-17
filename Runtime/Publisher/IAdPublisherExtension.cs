using com.ktgame.ads.core;
using com.ktgame.core;

namespace com.ktgame.services.ads
{
	public interface IPublisherAdRules
	{
		bool CanShowInterstitial(bool organic, bool ready, bool removedAds, AdPlacement placement);
		bool CanShowRewarded(bool ready, AdPlacement placement);
		bool CanShowAppOpen(bool organic, bool ready, bool removedAds);
		bool InterstitialEnabled { get; }
		bool AppOpenAllowedAt(bool resume);
		bool PauseBannerRefresh { get; set; }
		bool PauseMRecRefresh { get; set; }
	}

	public interface IPublisherAdRulesProvider
	{
		IPublisherAdRules Rules { get; }
	}

	public interface IAdPublisherExtension
	{
		string ProfileId { get; }

		void OnInitializing(AdsContext context);

		RevenueAdSetting GetRevenueSetting();

		bool ShouldAttachDefaultTracker(AnalyticsProvider provider, IAAFormatType format);

		IBannerAdapter DecorateBanner(IBannerAdapter adapter);

		IInterstitialAdapter DecorateInterstitial(IInterstitialAdapter adapter, bool isImageInterstitial);

		IRewardVideoAdapter DecorateRewardVideo(IRewardVideoAdapter adapter);

		IAppOpenAdapter DecorateAppOpen(IAppOpenAdapter adapter, bool isResume);

		IMRecAdapter DecorateMRec(IMRecAdapter adapter);

		INativeAdapter DecorateNative(INativeAdapter adapter, IAAFormatType nativeVariant);

		void TrackRewardedOffer(AdPlacement placement);
	}
	
	public sealed class DefaultAdPublisherExtension : IAdPublisherExtension
	{
		public static readonly DefaultAdPublisherExtension Instance = new DefaultAdPublisherExtension();

		public string ProfileId => "Default";

		private DefaultAdPublisherExtension() { }

		public void OnInitializing(AdsContext context) { }

		public RevenueAdSetting GetRevenueSetting() => RevenueAdSetting.Instance;

		public bool ShouldAttachDefaultTracker(AnalyticsProvider provider, IAAFormatType format)
		{
			return (RevenueAdSetting.Active.ActiveProviders & provider) != 0;
		}

		public IBannerAdapter DecorateBanner(IBannerAdapter adapter) => adapter;

		public IInterstitialAdapter DecorateInterstitial(IInterstitialAdapter adapter, bool isImageInterstitial) => adapter;

		public IRewardVideoAdapter DecorateRewardVideo(IRewardVideoAdapter adapter) => adapter;

		public IAppOpenAdapter DecorateAppOpen(IAppOpenAdapter adapter, bool isResume) => adapter;

		public IMRecAdapter DecorateMRec(IMRecAdapter adapter) => adapter;

		public INativeAdapter DecorateNative(INativeAdapter adapter, IAAFormatType nativeVariant) => adapter;

		public void TrackRewardedOffer(AdPlacement placement) { }
	}
}
