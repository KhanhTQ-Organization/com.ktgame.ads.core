using com.ktgame.ads.core;
using com.ktgame.core;

namespace com.ktgame.services.ads.publisher
{
	internal sealed class PublisherInterstitialTracking : InterstitialDecorator
	{
		private readonly PublisherAdTracking tracking;
		private readonly IAAFormatType format;
		private AdPlacement placement;
		private bool displayed;
		private bool revenueReported;

		internal PublisherInterstitialTracking(IInterstitialAdapter adapter, PublisherAdTracking tracking, IAAFormatType format) : base(adapter)
		{
			this.tracking = tracking;
			this.format = format;
		}

		private static AdCappingSession Session => AdCappingSession.Current;

		public override void Show(AdPlacement requested)
		{
			placement = requested;
			displayed = false;
			revenueReported = false;
			var session = Session;
			if (session != null && !session.FullscreenBusy) session.Begin(this);
			try { base.Show(requested); }
			catch { Session?.Release(this); throw; }
		}

		protected override void LoadSucceededHandler()
		{
			tracking.Interstitial(format, events => events.EventLoadSucceeded);
			base.LoadSucceededHandler();
		}

		protected override void LoadFailedHandler(AdError error)
		{
			tracking.Interstitial(format, events => events.EventLoadFailed, placement, error);
			base.LoadFailedHandler(error);
		}

		protected override void ShowSucceededHandler(AdPlacement shown)
		{
			if (!displayed && placement != null)
			{
				displayed = true;
				tracking.Interstitial(format, events => events.EventShowSucceeded, shown);
			}
			base.ShowSucceededHandler(shown);
		}

		protected override void ClickHandler(AdPlacement clicked)
		{
			if (displayed) tracking.Interstitial(format, events => events.EventClicked, clicked);
			base.ClickHandler(clicked);
		}

		protected override void ShowFailedHandler(AdError error)
		{
			Session?.Release(this);
			if (placement != null) tracking.Interstitial(format, events => events.EventShowFailed, placement, error);
			placement = null;
			displayed = false;
			base.ShowFailedHandler(error);
		}

		protected override void ClosedHandler()
		{
			Session?.InterstitialClosed(this, displayed);
			if (placement != null) tracking.Interstitial(format, events => events.EventClosed, placement);
			base.ClosedHandler();
		}

		public override void Dispose()
		{
			Session?.Release(this);
			base.Dispose();
		}

		protected override void AdRevenuePaidHandler(ImpressionData data)
		{
			if (placement != null && !revenueReported && data != null && data.Revenue >= 0)
			{
				revenueReported = true;
				tracking.Revenue(data, placement, format);
			}
			base.AdRevenuePaidHandler(data);
		}
	}
}
