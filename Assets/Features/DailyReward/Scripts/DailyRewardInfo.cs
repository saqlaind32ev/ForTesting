using System;

namespace DailyReward
{
    [Serializable]
    public class DailyRewardInfo
    {
        public DailyRewardType Type;
        public int Count;

        public DailyRewardInfo(DailyRewardInfo rewardInfo)
        {
            Type = rewardInfo.Type;
            Count = rewardInfo.Count;
        }
    }
    
    public enum DailyRewardType
    {
        Coins,
        InfiniteLives,
    }
}