namespace UM.Ads
{
    public interface IFullScreenAd
    {
        void AdShown(FullScreenAd sender, bool result, string placement);
        void AdHidden(FullScreenAd sender, bool result, string placement);
        void OnAdLoaded(FullScreenAd sender, bool result);
    }
}