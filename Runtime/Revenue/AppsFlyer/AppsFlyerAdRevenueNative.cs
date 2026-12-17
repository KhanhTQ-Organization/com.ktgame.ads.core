using com.ktgame.core;
using com.ktgame.ads.core;

namespace com.ktgame.services.ads.appsflyer_ad_revenue
{
	public class AppsFlyerAdRevenueNative : NativeDecorator
	{
		private RevenueAdSetting _settings;

		public AppsFlyerAdRevenueNative(INativeAdapter adapter) : base(adapter)
		{
			_settings = RevenueAdSetting.Current;
		}
        
		protected override void ImpressionSuccessHandler(ImpressionData impressionData)
		{
			base.ImpressionSuccessHandler(impressionData);
			AppsFlyerMeasureAdRevenue.LogAdRevenueEvent(impressionData);
		}
		
		protected override void LoadSucceededHandler(AdPlacement AdPlacement)
		{
			base.LoadSucceededHandler(AdPlacement);
			AppsFlyerMeasureAdRevenue.SendAdEvent(_settings.GetNative(AnalyticsProvider.AppsFlyer)?.EventLoadSucceeded, null);
		}

	}
}
