using System;
using System.IO;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace com.ktgame.ads.core
{
	// Base cho settings ads, thay ServiceSettingsSingleton để lõi không phụ thuộc ktgame.core.
	// Giữ nguyên vị trí và cách load asset cũ: Resources/<tên type> trong Assets/Plugins/Ktgame/Settings/<PackageName>/Resources
	public abstract class AdsSettingsAsset<T> : ScriptableObject where T : AdsSettingsAsset<T>
	{
		private const string SettingsPath = "Assets/Plugins/Ktgame/Settings";

		private static T _instance;

		public abstract string PackageName { get; }

		protected virtual string SettingsFileName => GetType().Name;

		public virtual string SettingsFilePath => $"{SettingsPath}/{PackageName}/Resources/{SettingsFileName}.asset";

		public static T Instance
		{
			get
			{
				if (_instance != null) return _instance;

				_instance = Resources.Load<T>(typeof(T).Name);
				if (_instance == null)
				{
					_instance = CreateInstance<T>();
					SaveToAssetDatabase(_instance);
				}

				return _instance;
			}
		}

		public static void Save()
		{
#if UNITY_EDITOR
			EditorUtility.SetDirty(Instance);
#endif
		}

		private static void SaveToAssetDatabase(T asset)
		{
#if UNITY_EDITOR
			var path = asset.SettingsFilePath;
			var directory = Path.GetDirectoryName(path);
			if (directory == null)
				throw new InvalidOperationException($"Failed to get directory from settings path: {path}");

			if (!Directory.Exists(directory))
				Directory.CreateDirectory(directory);

			AssetDatabase.CreateAsset(asset, path);
#else
			Debug.LogError($"[AdsSettings] Missing Resources/{typeof(T).Name}.asset, using default values.");
#endif
		}
	}
}
