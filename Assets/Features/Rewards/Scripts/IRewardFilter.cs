using System.Collections.Generic;

using Mindstorm.Store;

namespace Rewards
{
    public interface IRewardFilter
    {
        List<IAPReward> GetFilteredRewards(List<IAPReward> rewards);
    }
}