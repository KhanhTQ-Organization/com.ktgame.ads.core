using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace com.ktgame.ads.core.extensions
{
	public class FixedCooldown : IRequestStrategy
	{
		public event Action OnRequest;

		private bool _cooldown;
		private float _interval;
		private CancellationTokenSource _cancelSource;

		public FixedCooldown(float interval)
		{
			_interval = interval;
			_cancelSource = new CancellationTokenSource();
		}

		public void SetInterval(float interval)
		{
			_interval = interval;
		}

		public void Request()
		{
			if (_cooldown)
			{
				return;
			}

			_cooldown = true;
			WaitAndRequestAsync(TimeSpan.FromSeconds(Math.Max(1f, _interval)), _cancelSource.Token).Forget();
		}

		public void MarkSuccess()
		{
		}

		public void Cancel()
		{
			_cancelSource.Cancel();
			_cancelSource.Dispose();
			_cancelSource = new CancellationTokenSource();
			_cooldown = false;
		}

		private async UniTaskVoid WaitAndRequestAsync(TimeSpan delay, CancellationToken token)
		{
			var canceled = await UniTask.Delay(delay, DelayType.Realtime, PlayerLoopTiming.Update, token).SuppressCancellationThrow();
			if (canceled)
			{
				return;
			}

			_cooldown = false;
			OnRequest?.Invoke();
		}

		public void Dispose()
		{
			_cancelSource.Cancel();
			_cancelSource.Dispose();
		}
	}
}
