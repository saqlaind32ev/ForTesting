using Mindstorm.Store;
using Rewards;

namespace DailyReward
{
    public interface IDailyRewardView
    {
        void CollectFreeReward(IAPReward reward);
        void CollectRVReward(IAPReward reward);

        int GetFreeRewardRemainingTime();
    }
}