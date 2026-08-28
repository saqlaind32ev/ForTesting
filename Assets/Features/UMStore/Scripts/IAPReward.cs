using System;
using Mindstorm.CustomExtensions;
using UnityEngine;

namespace Mindstorm.Store
{
    [Serializable]
    public class IAPReward
    {
        [Header("Variables")]
        [SerializeField] private int Amount;
        [SerializeField] public float ExtraPercentage = 0;
        
        public IAPRewardType RewardType;

        #region Public Properties/Methods

        public int RewardAmount
        {
            get => Amount; 
            set => Amount = value;
        }
        
        public string GetRewardAmountText()
        {
            return RewardType.IsTimeBasedReward 
                ? DateTimeExtensions.TimeFromSecondsSingleLetter(RewardAmount)
                : $"x{RewardAmount}";
        }

        public IAPReward(int amount, IAPRewardType rewardType)
        {
            Amount = amount;
            RewardType = rewardType;
        }

        public void SetAmount(int amount)
        {
            Amount = amount;
        }

        #endregion
    }
}