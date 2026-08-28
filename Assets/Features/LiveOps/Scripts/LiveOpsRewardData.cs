using System.Collections.Generic;
using Mindstorm.Store;
using UnityEngine;

namespace LiveOps
{
    //[CreateAssetMenu(fileName = "LiveOpsRewardData", menuName = "Live Ops/LiveOpsRewardData")]
    public class LiveOpsRewardData : ScriptableObject
    {
        [Header("Rewards")]
        [SerializeField] private IAPRewardType CoinRewardType;
        [SerializeField] private IAPRewardType ClearRewardType;
        [SerializeField] private IAPRewardType ShuffleRewardType;
        [SerializeField] private IAPRewardType MagnetRewardType;
        [SerializeField] private IAPRewardType ExtraSlotRewardType;
        [SerializeField] private IAPRewardType InfiniteLivesRewardType;
        [SerializeField] private IAPRewardType LivesRefillRewardType;
        [SerializeField] private IAPRewardType PlayOnRewardType;
        [SerializeField] private IAPRewardType RemoveAdsRewardType;

        public List<IAPReward> GetRewardList(LiveOpsReward rewards)
        {
            var list = new List<IAPReward>();
            foreach (var reward in rewards.RewardsList)
            {
                list.Add(GetIAPReward(reward));
            }

            return list;
        }
        
        public IAPReward GetIAPReward(LiveOpsRewardItem reward)
        {
            var rewardType = reward.Type;
            var iapRewardType = InfiniteLivesRewardType;
            if (rewardType == LiveOpsRewardType.Coin)
                iapRewardType = CoinRewardType;
            if (rewardType == LiveOpsRewardType.Clear)
                iapRewardType = ClearRewardType;
            if (rewardType == LiveOpsRewardType.Shuffle)
                iapRewardType = ShuffleRewardType;
            if (rewardType == LiveOpsRewardType.Magnet)
                iapRewardType = MagnetRewardType;
            if (rewardType == LiveOpsRewardType.Lives)
                iapRewardType = LivesRefillRewardType;
            if (rewardType == LiveOpsRewardType.PlayOn)
                iapRewardType = PlayOnRewardType;
            if (rewardType == LiveOpsRewardType.ExtraSlot)
                iapRewardType = ExtraSlotRewardType;
            if (rewardType == LiveOpsRewardType.InfiniteLives)
                iapRewardType = InfiniteLivesRewardType;
            if (rewardType == LiveOpsRewardType.Lives)
                iapRewardType = LivesRefillRewardType;

            var iapReward = new IAPReward(reward.Amount,iapRewardType);
            return iapReward;
        }

        public LiveOpsRewardType GetRewardTypeFromName(string rewardName)
        {
            if (rewardName.ToLower().Contains("coin"))
                return LiveOpsRewardType.Coin;
            if(rewardName.ToLower().Contains("clear"))
                return LiveOpsRewardType.Clear;
            if(rewardName.ToLower().Contains("shuffle"))
                return LiveOpsRewardType.Shuffle;
            if(rewardName.ToLower().Contains("magnet"))
                return LiveOpsRewardType.Magnet;
            if (rewardName.ToLower().Contains("extra"))
                return LiveOpsRewardType.ExtraSlot;
            if (rewardName.ToLower().Contains("infinite"))
                return LiveOpsRewardType.InfiniteLives;
            if (rewardName.ToLower().Contains("live"))
                return LiveOpsRewardType.Lives;

            return LiveOpsRewardType.PlayOn;
        }

        public List<LiveOpsRewardItem> GetLiveOpsRewardItemsFromIAPRewards(List<IAPReward> iapRewards)
        {
            var liveOpsRewards = new List<LiveOpsRewardItem>();
            if (iapRewards == null)
            {
                return liveOpsRewards;
            }

            foreach (var reward in iapRewards)
            {
                var item = new LiveOpsRewardItem
                {
                    Amount = reward.RewardAmount,
                    Type = GetRewardTypeFromName(reward.RewardType.Name)
                };
                
                liveOpsRewards.Add(item);
            }

            return liveOpsRewards;
        }

        public LiveOpsRewardItem GetLiveOpsRewardItemFromIAPReward(IAPReward iapReward)
        {
            var item = new LiveOpsRewardItem
            {
                Amount = iapReward.RewardAmount,
                Type = GetRewardTypeFromName(iapReward.RewardType.Name)
            };
            return item;
        }
    }
}