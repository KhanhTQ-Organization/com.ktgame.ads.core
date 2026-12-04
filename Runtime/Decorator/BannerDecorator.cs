using System;

namespace com.ktgame.ads.core
{
    public class BannerDecorator : IBannerAdapter, IAdRefreshControl
    {
        protected IBannerAdapter Adapter { private set; get; }
        
        public event Action<AdError> OnLoadFailed;
        public event Action<AdPlacement> OnLoadSucceeded;
        public event Action<ImpressionData> OnImpressionSuccess;

        protected BannerDecorator(IBannerAdapter adapter)
        {
            Adapter = adapter;
            Adapter.OnLoadFailed += LoadFailedHandler;
            Adapter.OnLoadSucceeded += LoadSucceededHandler;
            Adapter.OnImpressionSuccess += ImpressionSuccessHandler;
        }

        protected virtual void ImpressionSuccessHandler(ImpressionData impressionData)
        {
            OnImpressionSuccess?.Invoke(impressionData);
        }

        protected virtual void LoadSucceededHandler(AdPlacement adPlacement)
        {
            OnLoadSucceeded?.Invoke(adPlacement);
        }

        protected virtual void LoadFailedHandler(AdError adError)
        {
            OnLoadFailed?.Invoke(adError);
        }

        public void Load()
        {
            Adapter.Load();
        }

        public void SetAutoRefresh(bool enabled) => (Adapter as IAdRefreshControl)?.SetAutoRefresh(enabled);
        public void Refresh()
        {
            if (Adapter is IAdRefreshControl control) control.Refresh();
            else Adapter.Load();
        }

        public virtual void Show()
        {
            Adapter.Show();
        }

        public virtual void Hide()
        {
           Adapter.Hide();
        }
    
        public virtual void Dispose()
        {
			Adapter.OnLoadFailed -= LoadFailedHandler;
			Adapter.OnLoadSucceeded -= LoadSucceededHandler;
			Adapter.OnImpressionSuccess -= ImpressionSuccessHandler;
            Adapter?.Dispose();
        }
}
}