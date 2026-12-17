using com.ktgame.core;
using com.ktgame.ads.core;

namespace com.ktgame.services.ads.firebase_ad_revenue
{
    public class FirebaseAdRevenueBanner : BannerDecorator
    {
        public FirebaseAdRevenueBanner(IBannerAdapter adapter) : base(adapter) { }

        protected override void ImpressionSuccessHandler(ImpressionData impressionData)
        {
            base.ImpressionSuccessHandler(impressionData);
            FirebaseMeasureAdRevenue.LogAdRevenueEvent(impressionData);
            FirebaseMeasureAdRevenue.SendAdEvent(RevenueAdSetting.Current.GetBanner(AnalyticsProvider.Firebase)?.EventImpressionSuccess, null);
        }

		protected override void LoadSucceededHandler(AdPlacement placement)
		{
			base.LoadSucceededHandler(placement);
			FirebaseMeasureAdRevenue.SendAdEvent(RevenueAdSetting.Current.GetBanner(AnalyticsProvider.Firebase)?.EventLoadSucceeded, null);
		}

		protected override void LoadFailedHandler(AdError error)
		{
			base.LoadFailedHandler(error);
			FirebaseMeasureAdRevenue.SendAdEvent(RevenueAdSetting.Current.GetBanner(AnalyticsProvider.Firebase)?.EventLoadFailed, null);
		}

    }
}
