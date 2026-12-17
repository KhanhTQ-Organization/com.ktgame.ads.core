using System;
using UnityEngine;
using Sirenix.OdinInspector;

namespace com.ktgame.services.ads
{
	[Serializable]
	public struct RevenueInterstitialData
	{
		[SerializeField] private string _eventLoadFailed;
		[SerializeField] private string _eventLoadSucceeded;
		[SerializeField] private string _eventShowFailed;
		[SerializeField] private string _eventShowSucceeded;
		[SerializeField] private string _eventClicked;
		[SerializeField] private string _eventClosed;

		[ShowIf("@((com.ktgame.services.ads.RevenueAdSetting)$property.Tree.WeakTargets[0]).UseExtendedLifecycleEvents"), SerializeField] private string _eventCallShow;
		[ShowIf("@((com.ktgame.services.ads.RevenueAdSetting)$property.Tree.WeakTargets[0]).UseExtendedLifecycleEvents"), SerializeField] private string _eventPassedCapping;
		[ShowIf("@((com.ktgame.services.ads.RevenueAdSetting)$property.Tree.WeakTargets[0]).UseExtendedLifecycleEvents"), SerializeField] private string _eventAvailable;

		public string EventCallShow => _eventCallShow;
		public string EventPassedCapping => _eventPassedCapping;
		public string EventAvailable => _eventAvailable;
		public string EventLoadFailed => _eventLoadFailed;
		public string EventLoadSucceeded => _eventLoadSucceeded;
		public string EventShowFailed => _eventShowFailed;
		public string EventShowSucceeded => _eventShowSucceeded;
		public string EventClicked => _eventClicked;
		public string EventClosed => _eventClosed;
	}
}
