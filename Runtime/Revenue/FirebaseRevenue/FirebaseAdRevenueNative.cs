using com.ktgame.core;
using com.ktgame.ads.core;

namespace com.ktgame.services.ads.firebase_ad_revenue
{
	public class FirebaseAdRevenueNative : NativeDecorator
	{
		public FirebaseAdRevenueNative(INativeAdapter adapter) : base(adapter) { }
        
		protected override void ImpressionSuccessHandler(ImpressionData impressionData)
		{
			base.ImpressionSuccessHandler(impressionData);
			FirebaseMeasureAdRevenue.LogAdRevenueEvent(impressionData);
		}

		protected override void LoadSucceededHandler(AdPlacement placement)
		{
			base.LoadSucceededHandler(placement);
			FirebaseMeasureAdRevenue.SendAdEvent(RevenueAdSetting.Current.GetNative(AnalyticsProvider.Firebase)?.EventLoadSucceeded, null);
		}

	}
}