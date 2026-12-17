using System.Collections.Generic;
using System.Linq;
using com.ktgame.core;
using Sirenix.OdinInspector;
using com.ktgame.ads.core;
using UnityEngine;

namespace com.ktgame.services.ads
{
	public class RevenueAdSetting : AdsSettingsAsset<RevenueAdSetting>
	{
		private static RevenueAdSetting _activeOverride;
		public static RevenueAdSetting Active => _activeOverride != null ? _activeOverride : Instance;
		
		public static RevenueAdSetting Current => Active;
		
		public static void SetActive(RevenueAdSetting setting)
		{
			_activeOverride = setting;
		}
		
		public static RevenueAdSetting ForResource(string resourceName)
		{
			if (string.IsNullOrWhiteSpace(resourceName)) return Instance;
			return Resources.Load<RevenueAdSetting>(resourceName) ?? Instance;
		}

		[SerializeField] private bool _useExtendedLifecycleEvents;
		
		public bool UseExtendedLifecycleEvents => _useExtendedLifecycleEvents;

		public static RevenueAdSetting LoadPublisherProfile(string name) =>
			Resources.Load<RevenueAdSetting>(name) ?? Resources.Load<RevenueAdSetting>("PublisherDefaults/" + name);

		public bool Tracks(AnalyticsProvider provider, IAAFormatType format)
		{
			if ((ActiveProviders & provider) == 0) return false;
			var row = GetProvider(provider);
			return row != null && (row.Formats & format) != 0;
		}

		public override string PackageName => GetType().Namespace;
		public IReadOnlyList<AdRevenueProviderSetting> Providers => _providers;
		
		[HideInInspector] public AnalyticsProvider ActiveProviders;
		
		[Title("Revenue Providers")]
		[ListDrawerSettings(Expanded = true)]
		[SerializeField]
		private List<AdRevenueProviderSetting> _providers;

		// ================== API ==================

		public AdRevenueProviderSetting GetProvider(AnalyticsProvider provider)
		{
			return _providers?.FirstOrDefault(p => p != null && p.Provider == provider);
		}

		public RevenueBannerData? GetBanner(AnalyticsProvider provider) => GetProvider(provider)?.Banner;

		public RevenueInterstitialData? GetInterstitial(AnalyticsProvider provider) => GetProvider(provider)?.Interstitial;

		public RevenueRewardVideoData? GetRewardVideo(AnalyticsProvider provider) => GetProvider(provider)?.RewardVideo;

		public RevenueAppOpenData GetAppOpen(AnalyticsProvider provider) => GetProvider(provider)?.AppOpen;

		public RevenueNativeData GetNative(AnalyticsProvider provider) => GetProvider(provider)?.Native;
	}
}
