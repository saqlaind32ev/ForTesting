using Monetization;

namespace UI
{
    public interface IGlobalView
    {
        void CoinsTapped();
        
        void LivesTapped();

        void OpenStore(StoreOpenSource source);
    }
}