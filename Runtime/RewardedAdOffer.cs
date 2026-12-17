using com.ktgame.ads.core;
using UnityEngine;

namespace com.ktgame.services.ads
{
    public sealed class RewardedAdOffer : MonoBehaviour
    {
        [SerializeField] private string placement;

        private void OnEnable()
        {
            if (string.IsNullOrEmpty(placement)) return;
            AdsRuntime.TrackOffer(new AdPlacement(placement));
        }
    }
}
