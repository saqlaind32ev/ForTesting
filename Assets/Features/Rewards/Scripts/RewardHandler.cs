using System.Linq;
using System.Collections.Generic;
using Analytics;
using BattlePass;
using UnityEngine;

using Lives;
using Economy;
using Mindstorm.Store;
using Mindstorm.Variables;
using Monetization;

namespace Rewards
{
    [CreateAssetMenu(fileName = "RewardHandler", menuName = "Rewards/Reward Handler")]
    public class RewardHandler : IAPRewardHandler
    {
        [Header("IAP Reward Types")]
        [SerializeField] private IAPRewardType RemoveAdsRewardType;
        [SerializeField] private IAPRewardType ClearRewardType;
        [SerializeField] private IAPRewardType MagnetRewardType;
        [SerializeField] private IAPRewardType ShuffleRewardType;
        [SerializeField] private IAPRewardType ExtraSlotRewardType;
        [SerializeField] private IAPRewardType CoinsRewardType;
        [SerializeField] private IAPRewardType InfiniteLivesRewardType;
        [SerializeField] private IAPRewardType LivesRewardType;
        [SerializeField] private IAPRewardType GoldPassRewardType;

        [Header("Variables")]
        [SerializeField] private Coin Coin;
        [SerializeField] private DBBool RemoveAds;
        
        [Header("Objects")]
        [SerializeField] private LifeSystem LifeSystem;
        [SerializeField] private BattlePassSystem BattlePassSystem;
        
        #region Public Methods

        public override void GiveIAPRewards(IAPItem iapItem)
        {
            var coinRewardsCount = iapItem.Rewards.Count(x => x.RewardType == CoinsRewardType);
            int coinAmount = 0;
            
            for (int i = 0; i < iapItem.Rewards.Count; i++)
            {
                var currentReward = iapItem.Rewards[i];
                if (currentReward.RewardType == CoinsRewardType)
                {
                    if (coinRewardsCount == 1)
                    {
                        var reward = new IAPReward(currentReward.RewardAmount + coinAmount, currentReward.RewardType);
                        GiveReward(reward);
                    }
                    else
                    {
                        coinRewardsCount -= 1;
                        coinAmount += currentReward.RewardAmount;
                    }
                }
                else 
                    GiveReward(currentReward);
            }

            var item = iapItem as StoreIAPItem;
            if (item != null)
            {
                item.Purchased();
            }
        }

        public void GiveRewards(List<IAPReward> rewards)
        {
            foreach (var reward in rewards)
            {
                GiveReward(reward);
            }
        }

        #endregion

        #region Private Methods

        private void GiveReward(IAPReward reward)
        {
            reward = ValidateReward(reward);
            
            if (reward.RewardType == RemoveAdsRewardType)
            {
                RemoveAds.SetValue(true);
            }
            else if (reward.RewardType == CoinsRewardType)
            {
                Coin.Add(reward.RewardAmount, UIPlacement.ui_shop_view); //MARKED FOR LATER
            }
            else if (reward.RewardType == InfiniteLivesRewardType)
            {
                LifeSystem.BuyInfiniteLivesBooster(reward.RewardAmount);
            }
            else if (reward.RewardType == LivesRewardType)
            {
                LifeSystem.RefillLives();
            }
            else if (reward.RewardType == GoldPassRewardType)
            {
                BattlePassSystem.BoughtGoldPass();
            }
        }

        private IAPReward ValidateReward(IAPReward reward)
        {
            var rewardType = reward.RewardType;
            
            if (rewardType.IsLives || rewardType.IsCoins)
            {
                return reward;
            }

            if (rewardType.IsBooster && reward.RewardAmount > 40)
            {
                reward.RewardAmount = 40;
            }

            return reward;
        }

        #endregion
    }
}
