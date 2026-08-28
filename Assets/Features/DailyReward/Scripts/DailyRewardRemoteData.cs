using System;
using System.Collections.Generic;
using Mindstorm.RemoteConfig;
using Rewards;

namespace DailyReward
{
    [Serializable]
    public class DailyRewardRemoteData : FirebaseJsonData
    {
        public int FreeRewardCooldown;
        public int RVRewardsCooldown;
        public RewardData FreeReward;
        public List<RewardData> RVRewards;
    }
}
