using System;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace com.ktgame.services.ads.publisher
{
	public sealed class AdCappingSession
	{
		public static AdCappingSession Current { get; internal set; }

		public string InterKey { get; }
		public string OpenKey { get; }

		private readonly Func<double> now;
		private readonly Func<string, string> remote;
		private readonly Func<string, string> legacyKey;
		private readonly Schedule inter;
		private readonly Schedule open;
		private double otherClosedAt;
		private double openClosedAt;
		private int interCount;
		private int openCount;
		private object fullscreenOwner;

		public bool FullscreenBusy => fullscreenOwner != null;
		public bool ResumeAllowed { get; set; } = true;
		
		public AdCappingSession(Func<double> now, Func<string, string> remote, string interKey, string openKey, string cachePrefix, AdCappingProfile profile, string defaultInter, string defaultOpen, Func<string, string> legacyKey = null)
		{
			this.now = now;
			this.legacyKey = legacyKey;
			this.remote = remote;
			InterKey = interKey;
			OpenKey = openKey;
			otherClosedAt = openClosedAt = now();
			string LegacyCache(string key) => legacyKey?.Invoke(key) is string old ? cachePrefix + old : null;
			inter = new Schedule(cachePrefix + interKey, LegacyCache(interKey), false, profile != null ? profile.InterCapping : null, defaultInter);
			open = new Schedule(cachePrefix + openKey, LegacyCache(openKey), true, profile != null ? profile.OpenCapping : null, defaultOpen);
		}

		private void Refresh(Schedule schedule, string key)
		{
			if (schedule.Refresh(remote?.Invoke(key))) return;
			var fallback = legacyKey?.Invoke(key);
			if (fallback != null) schedule.RefreshFallback(remote?.Invoke(fallback));
		}

		public bool CanShowInterstitial(bool organic)
		{
			Refresh(inter, InterKey);
			return !FullscreenBusy && now() - otherClosedAt >= inter.Between(organic, interCount);
		}

		public bool CanShowAppOpen(bool organic)
		{
			Refresh(open, OpenKey);
			double time = now();
			return !FullscreenBusy && ResumeAllowed
				&& time - openClosedAt >= open.Between(organic, openCount)
				&& time - otherClosedAt >= open.AfterOther(organic, openCount);
		}

		internal void InterstitialClosed(object owner, bool displayed)
		{
			if (!Release(owner) || !displayed) return;
			otherClosedAt = now();
			interCount++;
		}

		internal void RewardCompleted() => otherClosedAt = now();

		public void AppOpenClosed(object owner, bool displayed)
		{
			if (!Release(owner) || !displayed) return;
			openClosedAt = now();
			openCount++;
		}

		public void Begin(object owner) => fullscreenOwner = owner;

		internal void ForceRelease() => fullscreenOwner = null;

		public bool Release(object owner)
		{
			if (!ReferenceEquals(fullscreenOwner, owner)) return false;
			fullscreenOwner = null;
			return true;
		}

		private sealed class Schedule
		{
			private readonly string cacheKey;
			private readonly bool appOpen;
			private string lastRead, lastFallback;
			private bool validPrimary;
			private int[] organicBetween, otherBetween, organicAfter, otherAfter;

			public Schedule(string cacheKey, string legacyCacheKey, bool appOpen, string local, string builtIn)
			{
				this.appOpen = appOpen;
				this.cacheKey = cacheKey;
				if (!Apply(local) && !Apply(builtIn))
					Debug.LogError($"[AdCappingSession] Invalid built-in capping for '{cacheKey}'");
				if (!Apply(PlayerPrefs.GetString(cacheKey, "")) && legacyCacheKey != null)
					Apply(PlayerPrefs.GetString(legacyCacheKey, ""));
			}

			public bool Refresh(string json)
			{
				if (json == lastRead) return validPrimary;
				lastRead = json;
				lastFallback = null;
				validPrimary = Apply(json);
				if (validPrimary) Save(json);
				return validPrimary;
			}

			public void RefreshFallback(string json)
			{
				if (json == lastFallback) return;
				lastFallback = json;
				if (Apply(json)) Save(json);
			}

			private void Save(string json)
			{
				if (PlayerPrefs.GetString(cacheKey, "") == json) return;
				PlayerPrefs.SetString(cacheKey, json);
				PlayerPrefs.Save();
			}

			public int Between(bool organic, int count) => At(organic ? organicBetween : otherBetween, count);
			public int AfterOther(bool organic, int count) => At(organic ? organicAfter : otherAfter, count);
			
			private static int At(int[] values, int count) =>
				values == null || values.Length == 0 ? 0 : values[Math.Min(count, values.Length - 1)];

			private bool Apply(string json)
			{
				if (string.IsNullOrWhiteSpace(json)) return false;
				try
				{
					var root = JObject.Parse(json);
					var between = appOpen ? root["between_aoa_show"] as JObject : root;
					var after = root["after_other_ad"] as JObject;
					var organic = ReadSeconds(between, "organic");
					var others = ReadSeconds(between, "others");
					var afterOrganic = appOpen ? ReadSeconds(after, "organic") : null;
					var afterOthers = appOpen ? ReadSeconds(after, "others") : null;
					if (organic == null || others == null || (appOpen && (afterOrganic == null || afterOthers == null))) return false;
					organicBetween = organic;
					otherBetween = others;
					organicAfter = afterOrganic;
					otherAfter = afterOthers;
					return true;
				}
				catch (Newtonsoft.Json.JsonException) { return false; }
			}

			private static int[] ReadSeconds(JObject group, string key)
			{
				if (!(group?[key] is JArray values) || values.Count == 0) return null;
				var result = new int[values.Count];
				for (int i = 0; i < result.Length; i++)
				{
					if (values[i].Type != JTokenType.Integer || !int.TryParse(values[i].ToString(), out result[i]) || result[i] < 0) return null;
				}
				return result;
			}
		}
	}
}
