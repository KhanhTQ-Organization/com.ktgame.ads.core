using System;
using UnityEngine;
using Sirenix.OdinInspector;

namespace com.ktgame.services.ads
{
	[Serializable]
	public struct RevenueRewardVideoData
	{
		[SerializeField] private string _eventLoadFailed;
		[SerializeField] private string _eventLoadSucceeded;
		[SerializeField] private string _eventShowFailed;
		[SerializeField] private string _eventVideoOpened;
		[SerializeField] private string _eventVideoClicked;
		[SerializeField] private string _eventVideoClosed;
		[SerializeField] private string _eventRewarded;
		
		[ShowIf("@((com.ktgame.services.ads.RevenueAdSetting)$property.Tree.WeakTargets[0]).UseExtendedLifecycleEvents"), SerializeField] private string _eventOffer;
		[ShowIf("@((com.ktgame.services.ads.RevenueAdSetting)$property.Tree.WeakTargets[0]).UseExtendedLifecycleEvents"), SerializeField] private string _eventCallShow;
		[ShowIf("@((com.ktgame.services.ads.RevenueAdSetting)$property.Tree.WeakTargets[0]).UseExtendedLifecycleEvents"), SerializeField] private string _eventAvailable;
		[ShowIf("@((com.ktgame.services.ads.RevenueAdSetting)$property.Tree.WeakTargets[0]).UseExtendedLifecycleEvents"), SerializeField] private string _eventCompleted;

		public string EventOffer => _eventOffer;
		public string EventCallShow => _eventCallShow;
		public string EventAvailable => _eventAvailable;
		public string EventCompleted => _eventCompleted;
		public string EventLoadFailed => _eventLoadFailed;
		public string EventLoadSucceeded => _eventLoadSucceeded;
		public string EventShowFailed => _eventShowFailed;
		public string EventVideoOpened => _eventVideoOpened;
		public string EventClicked => _eventVideoClicked;
		public string EventClosed => _eventVideoClosed;
		public string EventRewarded => _eventRewarded;
	}
}
