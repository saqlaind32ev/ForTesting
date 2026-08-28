using System;
using System.Collections.Generic;

namespace LiveOps
{
    [Serializable]
    public class LiveOpsReward
    {
        public List<LiveOpsRewardItem> RewardsList;

        public void SetFallbackValue()
        {
            RewardsList = new List<LiveOpsRewardItem>();
            var item = new LiveOpsRewardItem();
            item.Type = LiveOpsRewardType.Coin;
            item.Amount = 5;
            
            RewardsList.Add(item);
            
            var item2 = new LiveOpsRewardItem();
            item2.Type = LiveOpsRewardType.InfiniteLives;
            item2.Amount = 300;
            
            RewardsList.Add(item2);
        }
    }
    
    [Serializable]
    public class LiveOpsRewardItem
    {
        public LiveOpsRewardType Type;
        public int Amount;
    }

    public enum LiveOpsRewardType
    {
        Coin,
        Clear,
        Magnet,
        Shuffle,
        ExtraSlot,
        InfiniteLives,
        Lives,
        PlayOn,
    }
}