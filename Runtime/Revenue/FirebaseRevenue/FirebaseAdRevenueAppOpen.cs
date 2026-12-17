using com.ktgame.core;
using com.ktgame.ads.core;

namespace com.ktgame.services.ads.firebase_ad_revenue
{
	public class FirebaseAdRevenueAppOpen : AppOpenDecorator
	{
		public FirebaseAdRevenueAppOpen(IAppOpenAdapter adapter) : base(adapter) { }

		protected override void ImpressionSuccessHandler(ImpressionData impressionData)
		{
			base.ImpressionSuccessHandler(impressionData);
			FirebaseMeasureAdRevenue.LogAdRevenueEvent(impressionData);
		}

		protected override void LoadSucceededHandler()
		{
			base.LoadSucceededHandler();
			FirebaseMeasureAdRevenue.SendAdEvent(RevenueAdSetting.Current.GetAppOpen(AnalyticsProvider.Firebase)?.EventLoadSucceeded, null);
		}

	}
}