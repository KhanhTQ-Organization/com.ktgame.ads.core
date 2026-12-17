using System.Runtime.CompilerServices;
using com.ktgame.ads.core;

namespace com.ktgame.services.ads.publisher
{
	internal sealed class PublisherRewardedTracking : RewardVideoDecorator
	{
		private sealed class Attempt
		{
			internal AdPlacement Placement;
			internal bool Displayed;
			internal bool Earned;
			internal bool Closed;
			internal bool Completed;
			internal bool RevenueReported;
		}
		
		private readonly ConditionalWeakTable<AdPlacement, Attempt> attempts = new ConditionalWeakTable<AdPlacement, Attempt>();
		private readonly PublisherAdTracking tracking;
		private Attempt current;

		internal PublisherRewardedTracking(IRewardVideoAdapter adapter, PublisherAdTracking tracking) : base(adapter)
		{
			this.tracking = tracking;
		}

		private static AdCappingSession Session => AdCappingSession.Current;

		public override void Show(AdPlacement placement)
		{
			var ticket = new AdPlacement(placement?.Location);
			var attempt = new Attempt { Placement = placement };
			current = attempt;
			attempts.Add(ticket, attempt);
			var session = Session;
			if (session != null && !session.FullscreenBusy) session.Begin(this);
			try { base.Show(ticket); }
			catch
			{
				attempt.Completed = true;
				Session?.Release(this);
				throw;
			}
		}

		protected override void LoadSucceededHandler()
		{
			tracking.Rewarded(events => events.EventLoadSucceeded);
			base.LoadSucceededHandler();
		}

		protected override void LoadFailedHandler(AdError error)
		{
			tracking.Rewarded(events => events.EventLoadFailed, current?.Placement, error);
			base.LoadFailedHandler(error);
		}

		protected override void ShowFailedHandler(AdError error)
		{
			Session?.Release(this);
			if (current != null)
			{
				tracking.Rewarded(events => events.EventShowFailed, current.Placement, error);
				current.Completed = true;
				current = null;
			}
			base.ShowFailedHandler(error);
		}

		protected override void VideoOpenedHandler()
		{
			if (current != null && !current.Displayed)
			{
				current.Displayed = true;
				tracking.Rewarded(events => events.EventVideoOpened, current.Placement);
			}
			base.VideoOpenedHandler();
		}

		protected override void VideoClickHandler()
		{
			if (current?.Displayed == true) tracking.Rewarded(events => events.EventClicked, current.Placement);
			base.VideoClickHandler();
		}

		protected override void RewardHandler(AdPlacement ticket)
		{
			if (ticket == null || !attempts.TryGetValue(ticket, out var attempt) || attempt.Earned || attempt.Completed) return;
			attempt.Earned = true;
			tracking.Rewarded(events => events.EventRewarded, attempt.Placement);
			CompleteIfEligible(attempt);
			base.RewardHandler(attempt.Placement);
		}

		protected override void VideoClosedHandler()
		{
			Session?.Release(this);
			if (current != null)
			{
				if (!current.Closed) tracking.Rewarded(events => events.EventClosed, current.Placement);
				current.Closed = true;
				CompleteIfEligible(current);
			}
			base.VideoClosedHandler();
		}

		private void CompleteIfEligible(Attempt attempt)
		{
			if (!attempt.Earned || !attempt.Closed || attempt.Completed) return;
			attempt.Completed = true;
			Session?.RewardCompleted();
			tracking.Rewarded(events => events.EventCompleted, attempt.Placement);
		}

		public override void Dispose()
		{
			Session?.Release(this);
			base.Dispose();
		}

		protected override void PaidHandler(ImpressionData data)
		{
			if (current != null && !current.RevenueReported && data != null && data.Revenue >= 0)
			{
				current.RevenueReported = true;
				tracking.Revenue(data, current.Placement);
			}
			base.PaidHandler(data);
		}
	}
}
