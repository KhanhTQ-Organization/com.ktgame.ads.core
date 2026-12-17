using System;
using System.Collections.Generic;
using com.ktgame.ads.core;
using com.ktgame.core;
using com.ktgame.services.ads.appsflyer_ad_revenue;
using com.ktgame.services.ads.firebase_ad_revenue;

namespace com.ktgame.services.ads.publisher
{
	public sealed class PublisherAdTracking
	{
		public static PublisherAdTracking Current { get; internal set; }

		private readonly string placementParam;
		private readonly string errorParam;
		
		private readonly PublisherTrackingPolicy policy;
		private readonly System.Runtime.CompilerServices.ConditionalWeakTable<ImpressionData, object> reported = new System.Runtime.CompilerServices.ConditionalWeakTable<ImpressionData, object>();

		public PublisherAdTracking(string paramPrefix, PublisherTrackingPolicy policy = null)
		{
			this.policy = policy;
			placementParam = paramPrefix + "placement";
			errorParam = paramPrefix + "error_code";
		}

		public void OfferRewarded(AdPlacement placement)
		{
			if (!string.IsNullOrEmpty(placement?.Location))
				Rewarded(events => events.EventOffer, placement);
		}

		public void Interstitial(Func<RevenueInterstitialData, string> name, AdPlacement placement = null, AdError error = null) =>
			Interstitial(IAAFormatType.Interstitial, name, placement, error);

		internal void Interstitial(IAAFormatType format, Func<RevenueInterstitialData, string> name, AdPlacement placement = null, AdError error = null)
		{
			var settings = RevenueAdSetting.Active;
			if (settings.Tracks(AnalyticsProvider.Firebase, format))
				SendFirebase(name(settings.GetProvider(AnalyticsProvider.Firebase).Interstitial), placement, error);
			if (settings.Tracks(AnalyticsProvider.AppsFlyer, format))
				SendAppsFlyer(name(settings.GetProvider(AnalyticsProvider.AppsFlyer).Interstitial), placement, error);
		}

		public void Rewarded(Func<RevenueRewardVideoData, string> name, AdPlacement placement = null, AdError error = null)
		{
			var settings = RevenueAdSetting.Active;
			if (settings.Tracks(AnalyticsProvider.Firebase, IAAFormatType.Reward))
				SendFirebase(name(settings.GetProvider(AnalyticsProvider.Firebase).RewardVideo), placement, error);
			if (settings.Tracks(AnalyticsProvider.AppsFlyer, IAAFormatType.Reward))
				SendAppsFlyer(name(settings.GetProvider(AnalyticsProvider.AppsFlyer).RewardVideo), placement, error);
		}

		internal void Banner(Func<RevenueBannerData, string> name, AdPlacement placement = null, AdError error = null)
		{
			var settings = RevenueAdSetting.Active;
			if (settings.Tracks(AnalyticsProvider.Firebase, IAAFormatType.Banner))
				SendFirebase(name(settings.GetProvider(AnalyticsProvider.Firebase).Banner), placement, error);
			if (settings.Tracks(AnalyticsProvider.AppsFlyer, IAAFormatType.Banner))
				SendAppsFlyer(name(settings.GetProvider(AnalyticsProvider.AppsFlyer).Banner), placement, error);
		}

		internal void AppOpen(Func<PublisherTrackingPolicy, string> eventName, AdError error = null)
		{
			if ((RevenueAdSetting.Active.ActiveProviders & AnalyticsProvider.Firebase) != 0)
				SendFirebase(eventName(policy), null, error);
		}

		private void SendFirebase(string name, AdPlacement placement, AdError error)
		{
			if (!string.IsNullOrWhiteSpace(name)) FirebaseMeasureAdRevenue.SendAdEvent(name, Parameters(placement, error));
		}

		private void SendAppsFlyer(string name, AdPlacement placement, AdError error)
		{
			if (!string.IsNullOrWhiteSpace(name)) AppsFlyerMeasureAdRevenue.SendAdEvent(name, policy != null && !policy.appsFlyerEventParameters ? null : Parameters(placement, error));
		}

		private Dictionary<string, string> Parameters(AdPlacement placement, AdError error)
		{
			if (string.IsNullOrEmpty(placement?.Location) && error == null) return null;
			var values = new Dictionary<string, string>();
			if (!string.IsNullOrEmpty(placement?.Location)) values[placementParam] = placement.Location;
			if (error != null) values[errorParam] = error.NetworkCode ?? error.ErrorCode.ToString();
			return values;
		}

		internal void Revenue(ImpressionData impression, AdPlacement placement, IAAFormatType format = 0)
		{
			if (impression == null || impression.Revenue < 0) return;
			lock (reported)
			{
				if (reported.TryGetValue(impression, out _)) return;
				reported.Add(impression, impression);
			}
		
			var location = impression.AdPlatform == AdPlatform.Max ? impression.AdPlacement : placement?.Location;
			if (string.IsNullOrEmpty(location)) location = placement?.Location;
			var data = new ImpressionData(impression.AdPlatform, impression.AdNetwork ?? string.Empty, impression.AdUnit ?? string.Empty,
				impression.AdFormat, location ?? string.Empty, impression.Currency, impression.Revenue);
			if (format == 0) format = data.AdFormat == AdFormat.RewardedVideo ? IAAFormatType.Reward : IAAFormatType.Interstitial;
			var settings = RevenueAdSetting.Active;
			bool Pays(AnalyticsProvider provider) => policy == null ? settings.Tracks(provider, format) :
				(settings.ActiveProviders & provider) != 0 && policy.Pays(provider, format);
			var label = data.AdFormat.ToString();
			if (format == IAAFormatType.InterstitialImage) label = nameof(IAAFormatType.InterstitialImage);
			if (policy != null)
			{
				if (format == IAAFormatType.Reward) label = policy.rewardedFormat;
				if (format == IAAFormatType.MRec) label = policy.mrecFormat;
				if (format == IAAFormatType.AoaResume) label = "AppOpen";
			}
			bool includePlacement = policy == null || policy.includeRevenuePlacement;
			if (Pays(AnalyticsProvider.Firebase))
			{
				var extra = !includePlacement || string.IsNullOrEmpty(location) ? null : new Dictionary<string, string> { { placementParam, location } };
				FirebaseMeasureAdRevenue.LogAdRevenueEvent(data, extra, label, includePlacement);
			}
			if (Pays(AnalyticsProvider.AppsFlyer))
				AppsFlyerMeasureAdRevenue.LogAdRevenueEvent(data, label, includePlacement);
		}
	}
}
