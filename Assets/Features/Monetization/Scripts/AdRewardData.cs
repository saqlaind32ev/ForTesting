using System;
using System.Collections.Generic;
using UnityEngine;

namespace Monetization
{
    [CreateAssetMenu(fileName = "AdReward", menuName = "Ads/Ad Reward")]
    public class AdRewardData : ScriptableObject
    {
        [NonSerialized] public List<AdReward> AdRewards = new List<AdReward>();
    }

    [Serializable]
    public class AdReward
    {
        public string AdPlacement;
        public string RewardName;
        public string RewardType;
        public int RewardAmount;

        public AdReward(string adPlacement, string rewardName, string rewardType, int rewardAmount)
        {
            AdPlacement = adPlacement;
            RewardName = rewardName;
            RewardType = rewardType;
            RewardAmount = rewardAmount;
        }
    }
}
