using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace com.ktgame.ads.core.extensions
{
	public class ExponentialCooldown : IRequestStrategy
	{
		public event Action OnRequest;

		private bool _cooldown;
		private int _maxRetryAttempt;
		private int _baseValue;
		private int _retryAttempt;
		private CancellationTokenSource _cancelSource;

		public ExponentialCooldown(int maxRetryAttempt, int baseValue)
		{
			_maxRetryAttempt = maxRetryAttempt;
			_baseValue = baseValue;
			_cancelSource = new CancellationTokenSource();
		}

		public void SetBaseValue(int baseValue)
		{
			_baseValue = baseValue;
		}

		public void SetMaxRetryAttempt(int maxRetryAttempt)
		{
			_maxRetryAttempt = maxRetryAttempt;
		}

		public double NextDelaySeconds
		{
			get
			{
				var exponent = Math.Min(Math.Max(1, _maxRetryAttempt), _retryAttempt + 1);
				return Math.Max(1, _baseValue) * Math.Pow(2, exponent);
			}
		}

		public void Request()
		{
			if (_cooldown)
			{
				return;
			}

			var delay = TimeSpan.FromSeconds(NextDelaySeconds);
			_cooldown = true;
			_retryAttempt++;
			WaitAndRequestAsync(delay, _cancelSource.Token).Forget();
		}

		public void MarkSuccess()
		{
			_retryAttempt = 0;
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
