using System;

namespace com.ktgame.ads.core.extensions
{
	public interface IRequestStrategy : IDisposable
	{
		event Action OnRequest;
		void Request();
		void MarkSuccess();
		void Cancel();
	}
}
