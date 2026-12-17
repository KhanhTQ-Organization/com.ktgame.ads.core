using System.Collections.Generic;
using com.ktgame.ads.core;
#if FIREBASE_ANALYTICS
using Firebase.Analytics;
using UnityEngine;
#endif

namespace com.ktgame.services.ads.firebase_ad_revenue
{
	public static class FirebaseMeasureAdRevenue
	{
		private const string AdImpression = "ad_impression";
		private const string AdPlatform = "ad_platform";
		private const string AdSource = "ad_source";
		private const string AdUnitName = "ad_unit_name";
		private const string AdFormat = "ad_format";
		private const string AdPlacement = "ad_placement";
		private const string Currency = "currency";
		private const string Value = "value";

		public static void LogAdRevenueEvent(ImpressionData impressionData, IDictionary<string, string> extraParams = null, string format = null, bool includePlacement = true)
		{
#if FIREBASE_ANALYTICS
			var baseCount = includePlacement ? 7 : 6;
			var extraCount = extraParams?.Count ?? 0;
			var adParameters = new Parameter[baseCount + extraCount];
			adParameters[0] = new Parameter(AdPlatform, ToAdRevenueSource(impressionData.AdPlatform));
			adParameters[1] = new Parameter(AdSource, impressionData.AdNetwork);
			adParameters[2] = new Parameter(AdUnitName, impressionData.AdUnit);
			adParameters[3] = new Parameter(AdFormat, format ?? impressionData.AdFormat.ToString());
			if (includePlacement) adParameters[6] = new Parameter(AdPlacement, impressionData.AdPlacement);
			adParameters[4] = new Parameter(Currency, impressionData.Currency);
			adParameters[5] = new Parameter(Value, impressionData.Revenue);

			if (extraCount > 0)
			{
				var index = baseCount;
				foreach (var pair in extraParams)
				{
					adParameters[index++] = new Parameter(pair.Key, pair.Value);
				}
			}

			FirebaseAnalytics.LogEvent(AdImpression, adParameters);
#endif
		}

		public static void SendAdEvent(string eventName, Dictionary<string, string> additionalParams)
		{
			if (string.IsNullOrEmpty(eventName))
			{
				return;
			}

#if FIREBASE_ANALYTICS
			if (additionalParams == null || additionalParams.Count == 0)
			{
				Firebase.Analytics.FirebaseAnalytics.LogEvent(eventName);
				return;
			}

			List<string> keys = new List<string>(additionalParams.Keys);

			var paramsArray = new Parameter[keys.Count];

			for (int i = 0; i < keys.Count; i++)
			{
				paramsArray[i] = new Parameter(keys[i], additionalParams[keys[i]]);
			}

			Debug.Log("[Firebase] LogEvent: " + eventName);
			Firebase.Analytics.FirebaseAnalytics.LogEvent(eventName, paramsArray);
#endif
		}


#if FIREBASE_ANALYTICS
		private static string ToAdRevenueSource(AdPlatform adPlatform)
		{
			switch (adPlatform)
			{
				case com.ktgame.ads.core.AdPlatform.Max:
					return "AppLovin";
				case com.ktgame.ads.core.AdPlatform.IronSource:
					return "ironSource";
				case com.ktgame.ads.core.AdPlatform.Admob:
					return "AdMob";
				default:
					return string.Empty;
			}
		}
#endif
	}
}