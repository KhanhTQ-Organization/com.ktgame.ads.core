using com.ktgame.ads.core;
using com.ktgame.core;

namespace com.ktgame.services.ads.publisher
{
    internal sealed class PublisherAppOpenTracking : AppOpenDecorator
    {
        private readonly PublisherAdTracking tracking;
        private readonly IAAFormatType format;
        private bool paid;
        private bool displayed;
        public override void Show()
        {
            displayed = false;
            var session = AdCappingSession.Current;
            if (session != null && !session.FullscreenBusy) session.Begin(this);
            try { base.Show(); }
            catch { session?.Release(this); throw; }
        }

        protected override void ClosedHandler()
        {
            AdCappingSession.Current?.AppOpenClosed(this, displayed);
            base.ClosedHandler();
        }

        public override void Dispose()
        {
            AdCappingSession.Current?.Release(this);
            base.Dispose();
        }
        internal PublisherAppOpenTracking(IAppOpenAdapter adapter, PublisherAdTracking tracking, bool resume) : base(adapter)
        {
            this.tracking = tracking;
            format = resume ? IAAFormatType.AoaResume : IAAFormatType.Aoa;
        }

        protected override void LoadSucceededHandler()
        {
            paid = false;
            tracking.AppOpen(p => p.appOpenLoaded);
            base.LoadSucceededHandler();
        }
        protected override void LoadFailedHandler(AdError error)
        {
            tracking.AppOpen(p => p.appOpenLoadFailed, error);
            base.LoadFailedHandler(error);
        }
        protected override void ShowSucceededHandler(AdPlacement placement)
        {
            displayed = true;
            tracking.AppOpen(p => p.appOpenDisplayed);
            base.ShowSucceededHandler(placement);
        }
        protected override void ShowFailedHandler(AdError error)
        {
            AdCappingSession.Current?.Release(this);
            tracking.AppOpen(p => p.appOpenShowFailed, error);
            base.ShowFailedHandler(error);
        }
        protected override void ImpressionSuccessHandler(ImpressionData data)
        {
            if (!paid && data != null && data.Revenue >= 0)
            {
                paid = true;
                tracking.Revenue(data, null, format);
            }
            base.ImpressionSuccessHandler(data);
        }
    }
}
