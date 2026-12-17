using UnityEngine;

namespace com.ktgame.services.ads.publisher
{
	public abstract class AdCappingProfile : ScriptableObject
	{
		[Header("Session capping (seconds)")]
		[TextArea] public string InterCapping;
		[TextArea] public string OpenCapping;
	}
}
