using Cysharp.Threading.Tasks;
using UnityEngine;

namespace com.ktgame.services.ads
{
	public sealed class AppOpenFlow : MonoBehaviour
	{
		private AdFlow _flow;
		private float _splashTimeoutSeconds = 10f;
		private bool _splashChecked;
		private bool _paused;
		private bool _resumePending;
		private int _transition;

		internal void Bind(AdFlow flow, float splashTimeoutSeconds)
		{
			_flow = flow;
			_splashTimeoutSeconds = splashTimeoutSeconds;
		}

		internal async UniTask SplashAsync()
		{
			if (_splashChecked || _flow == null) return;
			_splashChecked = true;
			if (_paused) return;

			var done = new UniTaskCompletionSource();
			if (!_flow.TryShowAppOpen(false, () => done.TrySetResult())) return;

			await done.Task;
		}

		internal void MarkSplashChecked() => _splashChecked = true;

		internal void SuppressPendingResume()
		{
			_resumePending = false;
			_transition++;
		}

		private void OnApplicationPause(bool background)
		{
			if (background == _paused) return;
			_paused = background;
			var version = ++_transition;
			if (background)
			{
				_resumePending = _splashChecked && _flow != null && _flow.AppOpenPresentationAllowed;
				return;
			}

			if (!_resumePending) return;
			_resumePending = false;
			ResumeNextFrame(version).Forget();
		}

		private async UniTaskVoid ResumeNextFrame(int version)
		{
			await UniTask.NextFrame();
			if (this != null && version == _transition && !_paused) _flow?.TryShowAppOpen(true, null);
		}

		private void OnDestroy()
		{
			SuppressPendingResume();
		}
	}
}
