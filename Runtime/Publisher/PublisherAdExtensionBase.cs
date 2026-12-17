using System;
using com.ktgame.ads.core;
using com.ktgame.core;
using UnityEngine;

namespace com.ktgame.services.ads.publisher
{
	public abstract class PublisherAdExtensionBase : IAdPublisherExtension
	{
		public abstract string ProfileId { get; }
		protected abstract string RevenueResourceName { get; }
		protected abstract string CappingProfileResourceName { get; }
		protected abstract string InterCappingKey { get; }
		protected abstract string OpenCappingKey { get; }
		private PublisherTrackingPolicy policy;
		protected PublisherTrackingPolicy TrackingPolicy => policy ??= PublisherTrackingPolicy.Load(RevenueResourceName + "Policy");
		protected virtual string LegacyCappingKey(string key) => null;
		protected abstract string ParamPrefix { get; }
		protected abstract string DefaultInterCapping { get; }
		protected abstract string DefaultOpenCapping { get; }
		
		protected virtual bool UseCustomFullscreenTracking => true;
		

		private RevenueAdSetting _revenueSetting;
		private PublisherAdTracking _tracking;
		protected PublisherAdTracking Tracking => _tracking ??= new PublisherAdTracking(ParamPrefix, TrackingPolicy);

		public virtual void OnInitializing(AdsContext context)
		{
			PublisherAdTracking.Current = Tracking;
			var profile = Resources.Load<AdCappingProfile>(CappingProfileResourceName);
			AdCappingSession.Current = new AdCappingSession(
				() => Time.realtimeSinceStartupAsDouble,
				key => context?.Read(key),
				InterCappingKey, OpenCappingKey, $"ktgame.{ProfileId.ToLowerInvariant()}.last_valid.",
				profile, DefaultInterCapping, DefaultOpenCapping, LegacyCappingKey);
		}

		public RevenueAdSetting GetRevenueSetting()
		{
			if (_revenueSetting == null)
			{
				_revenueSetting = RevenueAdSetting.LoadPublisherProfile(RevenueResourceName);
				if (_revenueSetting == null)
					throw new InvalidOperationException($"Missing Resources/{RevenueResourceName}.asset");
			}
			return _revenueSetting;
		}

		public virtual bool ShouldAttachDefaultTracker(AnalyticsProvider provider, IAAFormatType format)
		{
			if (TrackingPolicy != null && TrackingPolicy.Owns(provider, format)) return false;
			if (UseCustomFullscreenTracking &&
			    (provider == AnalyticsProvider.Firebase || provider == AnalyticsProvider.AppsFlyer) &&
			    (format == IAAFormatType.Interstitial || format == IAAFormatType.InterstitialImage || format == IAAFormatType.Reward))
			{
				return false;
			}
			return GetRevenueSetting().Tracks(provider, format);
		}

		public virtual IBannerAdapter DecorateBanner(IBannerAdapter adapter) =>
			adapter == null || TrackingPolicy == null ? adapter : new PublisherBannerTracking(adapter, Tracking);


		public virtual IInterstitialAdapter DecorateInterstitial(IInterstitialAdapter adapter, bool isImageInterstitial)
		{
			if (adapter == null || !UseCustomFullscreenTracking) return adapter;
			var format = isImageInterstitial ? IAAFormatType.InterstitialImage : IAAFormatType.Interstitial;
			return new PublisherInterstitialTracking(adapter, Tracking, format);
		}

		public virtual IRewardVideoAdapter DecorateRewardVideo(IRewardVideoAdapter adapter)
		{
			if (adapter == null || !UseCustomFullscreenTracking) return adapter;
			return new PublisherRewardedTracking(adapter, Tracking);
		}

		public virtual IAppOpenAdapter DecorateAppOpen(IAppOpenAdapter adapter, bool isResume) =>
			adapter == null || TrackingPolicy == null ? adapter : new PublisherAppOpenTracking(adapter, Tracking, isResume);

		public virtual IMRecAdapter DecorateMRec(IMRecAdapter adapter) =>
			adapter == null || TrackingPolicy == null ? adapter : new PublisherMRecTracking(adapter, Tracking);


		public virtual INativeAdapter DecorateNative(INativeAdapter adapter, IAAFormatType nativeVariant) => adapter;

		public virtual void TrackRewardedOffer(AdPlacement placement) => Tracking.OfferRewarded(placement);
	}
}
