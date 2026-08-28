using System.Collections.Generic;

namespace Monetization 
{
    public interface IStoreView
    {
        void Closed();
        bool PurchaseSuccessful(StoreIAPItem item);
        List<SectionData> GetFullShopSections();
        List<SectionData> GetCurrentShopSections();
    }
}
