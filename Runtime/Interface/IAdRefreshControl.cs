namespace com.ktgame.ads.core
{
    public interface IAdRefreshControl
    {
        void SetAutoRefresh(bool enabled);
        void Refresh();
    }
}
