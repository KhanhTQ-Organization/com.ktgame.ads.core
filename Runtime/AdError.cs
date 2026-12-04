namespace com.ktgame.ads.core
{
    public class AdError
    {
        public readonly AdPlacement Placement;
        public readonly AdErrorCode ErrorCode;
        public readonly string Message;

        public readonly string NetworkCode;

        public AdError(AdPlacement placement, AdErrorCode errorCode, string message)
            : this(placement, errorCode, message, null) { }

        public AdError(AdPlacement placement, AdErrorCode errorCode, string message, string networkCode)
        {
            NetworkCode = networkCode;
            Placement = placement;
            ErrorCode = errorCode;
            Message = message;
        }
    }
}