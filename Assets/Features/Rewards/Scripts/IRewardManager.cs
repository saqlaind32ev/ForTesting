using System.Collections;
using Mindstorm.Store;
using Monetization;

namespace Rewards
{
    public interface IRewardManager
    {
        #region Reward Handling
        
        void GiveReward(RewardOptions options);
        IEnumerator GiveRewardRoutine(RewardOptions options);
        IAPReward GetIAPReward(RewardData rewardData);
        
        #endregion
    }
}