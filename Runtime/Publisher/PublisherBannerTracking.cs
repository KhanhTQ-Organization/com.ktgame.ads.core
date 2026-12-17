using com.ktgame.ads.core;
using com.ktgame.core;

namespace com.ktgame.services.ads.publisher
{
    internal sealed class PublisherBannerTracking : BannerDecorator
    {
        private readonly PublisherAdTracking tracking;

        public PublisherBannerTracking(IBannerAdapter adapter, PublisherAdTracking tracking) : base(adapter)
        {
            this.tracking = tracking;
        }

        protected override void LoadSucceededHandler(AdPlacement placement)
        {
            tracking.Banner(events => events.EventLoadSucceeded, placement);
            base.LoadSucceededHandler(placement);
        }

        protected override void LoadFailedHandler(AdError error)
        {
            tracking.Banner(events => events.EventLoadFailed, null, error);
            base.LoadFailedHandler(error);
        }

        protected override void ImpressionSuccessHandler(ImpressionData data)
        {
            tracking.Revenue(data, null, IAAFormatType.Banner);
            tracking.Banner(events => events.EventImpressionSuccess);
            base.ImpressionSuccessHandler(data);
        }
    }

    internal sealed class PublisherMRecTracking : MRecDecorator
    {
        private readonly PublisherAdTracking tracking;
        public PublisherMRecTracking(IMRecAdapter adapter, PublisherAdTracking tracking) : base(adapter)
        {
            this.tracking = tracking;
        }

        protected override void ImpressionSuccessHandler(ImpressionData data)
        {
            tracking.Revenue(data, null, IAAFormatType.MRec);
            base.ImpressionSuccessHandler(data);
        }
    }
}
