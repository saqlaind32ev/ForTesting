using System;

namespace Monetization
{
    [Serializable]
    public class StoreViewItemData : StoreItemData
    {
        public StoreCurrencyType BuyingCurrency;
        public float Price;
        public StoreItemDealValueType DealType;
        public StoreOpenSource Source;
    }
}