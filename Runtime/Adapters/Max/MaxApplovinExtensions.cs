using com.ktgame.ads.core;

namespace com.ktgame.ads.max_applovin
{
    public static class MaxApplovinExtensions
    {
#if MAX_APPLOVIN
        public static AdError ToErrorCode(this MaxSdkBase.ErrorCode errorCode, AdPlacement placement)
        {
            return errorCode switch
            {
                MaxSdkBase.ErrorCode.NetworkError => new AdError(placement, AdErrorCode.Unexpected, "The ad request failed due to a generic network error.", errorCode.ToString()),
                MaxSdkBase.ErrorCode.NoFill => new AdError(placement, AdErrorCode.NoAdToShow, "No ads are currently eligible for your device.", errorCode.ToString()),
                MaxSdkBase.ErrorCode.NetworkTimeout => new AdError(placement, AdErrorCode.ServerResponseFailed, "The ad request timed out (usually due to poor connectivity).", errorCode.ToString()),
                MaxSdkBase.ErrorCode.NoNetwork => new AdError(placement, AdErrorCode.NoInternet, "Indicates that the device is not connected to the internet (e.g. airplane mode).", errorCode.ToString()),
                MaxSdkBase.ErrorCode.AdLoadFailed => new AdError(placement, AdErrorCode.Unexpected, "An internal state error with the AppLovin MAX SDK.", errorCode.ToString()),
                _ => new AdError(placement, AdErrorCode.Unexpected, "Unknown reason.", errorCode.ToString())
            };
        }

        public static MaxSdkBase.BannerPosition ToMaxApplovinBannerPosition(this BannerPosition position)
        {
            return position switch
            {
                BannerPosition.TopLeft => MaxSdkBase.BannerPosition.TopLeft,
                BannerPosition.TopCenter => MaxSdkBase.BannerPosition.TopCenter,
                BannerPosition.TopRight => MaxSdkBase.BannerPosition.TopRight,
                BannerPosition.Centered => MaxSdkBase.BannerPosition.Centered,
                BannerPosition.CenterLeft => MaxSdkBase.BannerPosition.CenterLeft,
                BannerPosition.CenterRight => MaxSdkBase.BannerPosition.CenterRight,
                BannerPosition.BottomLeft => MaxSdkBase.BannerPosition.BottomLeft,
                BannerPosition.BottomCenter => MaxSdkBase.BannerPosition.BottomCenter,
                BannerPosition.BottomRight => MaxSdkBase.BannerPosition.BottomRight,
                _ => MaxSdkBase.BannerPosition.BottomCenter
            };
        }


        public static MaxSdkBase.AdViewPosition ToMaxApplovinAdViewPosition(this MRecPosition position)
        {
            return position switch
            {
                MRecPosition.TopLeft => MaxSdkBase.AdViewPosition.TopLeft,
                MRecPosition.TopCenter => MaxSdkBase.AdViewPosition.TopCenter,
                MRecPosition.TopRight => MaxSdkBase.AdViewPosition.TopRight,
                MRecPosition.Centered => MaxSdkBase.AdViewPosition.Centered,
                MRecPosition.CenterLeft => MaxSdkBase.AdViewPosition.CenterLeft,
                MRecPosition.CenterRight => MaxSdkBase.AdViewPosition.CenterRight,
                MRecPosition.BottomLeft => MaxSdkBase.AdViewPosition.BottomLeft,
                MRecPosition.BottomCenter => MaxSdkBase.AdViewPosition.BottomCenter,
                MRecPosition.BottomRight => MaxSdkBase.AdViewPosition.BottomRight,
                _ => MaxSdkBase.AdViewPosition.Centered
            };
        }

        public static ImpressionData ToImpressionData(this MaxSdkBase.AdInfo adInfo, AdFormat adFormat) =>
            adInfo.ToImpressionData(adFormat, adInfo.Placement);

        internal static ImpressionData ToImpressionData(this MaxSdkBase.AdInfo adInfo, AdFormat adFormat, string adPlacement)
        {
            double revenue = adInfo.Revenue;
            string networkName = adInfo.NetworkName;
            string adUnitIdentifier = adInfo.AdUnitIdentifier;
            return new ImpressionData(AdPlatform.Max, networkName, adUnitIdentifier, adFormat, adPlacement,"USD", revenue);
        }
#endif
    }
}
