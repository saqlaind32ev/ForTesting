using System;
using System.Collections.Generic;
using UnityEngine;

using Mindstorm.Store;
using Monetization;

namespace Rewards
{
    [Serializable]
    public class RewardOptions
    {
        public IAPReward Reward = null;
        public StoreIAPItem IAPItem = null;
        public List<IAPReward> Rewards = null;
        public string Placement = string.Empty;
        public Feature Feature = Feature.None;
        public Vector3 FloaterStartPos = Vector3.zero;
        public RewardAnimationType AnimationType = RewardAnimationType.None;
        public IRewardViewHandler Handler = null;
        public Action Callback = null;
        public CollectiveRewardsViewData CollectiveRewardsViewData = new();
    }
}