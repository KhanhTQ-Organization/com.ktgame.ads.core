using System;
using System.Collections.Generic;
using UnityEngine;

namespace com.ktgame.services.ads
{
	// Nguồn remote config do game cung cấp; trả null khi key chưa có
	public interface IAdConfigSource
	{
		string Get(string key);
	}

	// Phân loại user cho capping/rule; trước khi có conversion data thì coi là organic
	public interface IUserTypeSource
	{
		bool IsOrganic { get; }
	}

	public sealed class AdsContext
	{
		public IAdConfigSource Config { get; }
		public IUserTypeSource UserType { get; }
		public MonoBehaviour Host { get; }

		public AdsContext(IAdConfigSource config, IUserTypeSource userType, MonoBehaviour host)
		{
			Config = config;
			UserType = userType;
			Host = host;
		}

		public string Read(string key) => Config?.Get(key);

		public bool IsOrganic => UserType == null || UserType.IsOrganic;
	}

	// Khai báo extension của publisher ở cấp assembly, thay cho [Service] của ktgame.core
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class AdPublisherAttribute : Attribute
	{
		public Type ExtensionType { get; }

		public AdPublisherAttribute(Type extensionType)
		{
			ExtensionType = extensionType;
		}
	}

	public static class AdPublisherRegistry
	{
		public static Type[] FindExtensionTypes()
		{
			var result = new List<Type>();
			foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
			{
				object[] attributes;
				try
				{
					attributes = assembly.GetCustomAttributes(typeof(AdPublisherAttribute), false);
				}
				catch (Exception)
				{
					continue;
				}

				foreach (AdPublisherAttribute attribute in attributes)
				{
					var type = attribute.ExtensionType;
					if (type == null || type.IsAbstract || !typeof(IAdPublisherExtension).IsAssignableFrom(type))
					{
						Debug.LogError($"[Ads] Invalid AdPublisher type {type?.FullName ?? "null"} in {assembly.GetName().Name}");
						continue;
					}

					result.Add(type);
				}
			}

			return result.ToArray();
		}

		public static IAdPublisherExtension CreateExtension()
		{
			var types = FindExtensionTypes();
			if (types.Length == 0) return null;
			if (types.Length > 1)
				Debug.LogError($"[Ads] Found {types.Length} publisher extensions, using {types[0].FullName}");

			try
			{
				return (IAdPublisherExtension)Activator.CreateInstance(types[0]);
			}
			catch (Exception e)
			{
				Debug.LogError($"[Ads] Could not create {types[0].FullName}: {e.Message}");
				return null;
			}
		}
	}
}
