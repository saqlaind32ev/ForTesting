using System;

using UnityEngine;

namespace Rewards
{
    [CreateAssetMenu(fileName = "RewardServiceProvider", menuName = "Rewards/Reward Service Provider")]
    public class RewardServiceProvider : ScriptableObject
    {
        [NonSerialized] private IRewardManager _rewardManager;
        
        public IRewardManager RewardManager
        {
            get
            {
                if (_rewardManager == null)
                {
                    Debug.LogError("Reward Manager is not initialized!");
                }

                return _rewardManager;
            }
        }

        #region Public Methods

        public void Init(IRewardManager rewardManager)
        {
            _rewardManager = rewardManager;
        }

        #endregion
    }
}