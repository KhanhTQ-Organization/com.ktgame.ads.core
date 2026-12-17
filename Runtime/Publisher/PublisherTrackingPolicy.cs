using com.ktgame.core;
using UnityEngine;

namespace com.ktgame.services.ads.publisher
{
    public sealed class PublisherTrackingPolicy : ScriptableObject
    {
        public IAAFormatType firebaseRevenue, appsFlyerRevenue;
        public string appOpenLoaded, appOpenLoadFailed, appOpenDisplayed, appOpenShowFailed;
        public bool manualBannerRefresh = true, manualMRecRefresh = true;
        public bool appsFlyerEventParameters = true;
        public bool includeRevenuePlacement = true;
        public string rewardedFormat = "RewardedVideo", mrecFormat = "MRec";

        public static PublisherTrackingPolicy Load(string name) =>
            Resources.Load<PublisherTrackingPolicy>(name) ?? Resources.Load<PublisherTrackingPolicy>("PublisherDefaults/" + name);

        public bool Pays(AnalyticsProvider provider, IAAFormatType format) =>
            provider switch
            {
                AnalyticsProvider.Firebase => (firebaseRevenue & format) != 0,
                AnalyticsProvider.AppsFlyer => (appsFlyerRevenue & format) != 0,
                _ => false
            };

        public bool Owns(AnalyticsProvider provider, IAAFormatType format) =>
            (provider == AnalyticsProvider.Firebase || provider == AnalyticsProvider.AppsFlyer) &&
            (format == IAAFormatType.Aoa || format == IAAFormatType.AoaResume || format == IAAFormatType.Banner || format == IAAFormatType.MRec);
    }
}
