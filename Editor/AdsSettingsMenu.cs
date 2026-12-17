#if !KTGAME_CORE
using com.ktgame.core;
using com.ktgame.services.ads;
using UnityEditor;
using UnityEngine;

namespace com.ktgame.ads.core.editor
{
	public static class AdsSettingsMenu
	{
		private const string Root = "Ktgame/Services/Ads/Settings/";

		[MenuItem(Root + "Ad Units (IAASettingSO)", false, 0)]
		private static void OpenAdUnits() => Select(IAASettingSO.Instance);

		[MenuItem(Root + "Ad Service Settings", false, 1)]
		private static void OpenAdService() => Select(AdServiceSettings.Instance);

		[MenuItem(Root + "Revenue Settings", false, 2)]
		private static void OpenRevenue() => Select(RevenueAdSetting.Instance);

		[MenuItem(Root + "Create All Settings", false, 20)]
		private static void CreateAll()
		{
			var created = IAASettingSO.Instance != null & AdServiceSettings.Instance != null & RevenueAdSetting.Instance != null;
			AssetDatabase.SaveAssets();
			Debug.Log(created ? "[Ads] Settings assets are ready." : "[Ads] Could not create some settings assets.");
			Select(IAASettingSO.Instance);
		}

		private static void Select(Object asset)
		{
			if (asset == null) return;
			Selection.activeObject = asset;
			EditorGUIUtility.PingObject(asset);
		}
	}
}
#endif
