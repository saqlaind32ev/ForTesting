using System;

using Sirenix.OdinInspector;

namespace Monetization
{
    [Serializable]
    public class StoreItemData
    {
        [ValueDropdown("@StoreIAPItem.AllIAPSkus")]
        public string Sku;
        public string Title;
        public int ExtraValueTag;
        public StoreItemReward[] Rewards;
    }

    [Serializable]
    public class StoreItemReward
    {
        public int Amount;
        
        [ValueDropdown("@IAPRewardType.IAPRewardNames")]
        public string Type;
    }
}