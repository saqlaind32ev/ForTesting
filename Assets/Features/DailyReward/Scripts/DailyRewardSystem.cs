using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using Features.ServerTime;
using Mindstorm.CustomExtensions;
using Mindstorm.Store;
using Mindstorm.Variables;
using Monetization;
using Rewards;
using Utilities;

namespace DailyReward
{
    //[CreateAssetMenu(fileName = "DailyRewardSystem", menuName = "Live Ops/Daily Reward/DailyRewardSystem")]
    public class DailyRewardSystem : ScriptableObject
    {
        [Header("Objects")]
        [SerializeField] private DailyRewardConfig RemoteConfig;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;
        
        [Header("Variables")]
        [SerializeField] private DBInt Level;
        [SerializeField] private DBInt FreeRefreshTime;
        [SerializeField] private DBInt RVCurrentIndex;
        [SerializeField] private DBInt RVRefreshTime;
        
        #region Config Properties
        
        public bool IsEnabled => Config.IsEnabled;
        public int MinLevel => Config.MinLevel;
        public int FreeRewardCooldown => Config.FreeRewardCooldown;
        public int RVRewardsCooldown => Config.RVRewardsCooldown;
        public RewardData FreeReward => Config.FreeReward;
        public List<RewardData> RVRewards => Config.RVRewards;
        private DailyRewardRemoteData Config => RemoteConfig.Config;
        
        #endregion
        
        #region Properties
        
        public bool HasLevel => Level.GetValue() >= MinLevel;
        public bool IsUnlocked => IsEnabled && HasLevel;
        public int CurrentTime => GlobalTime.NowEpoch;
        public int FreeRewardRemainingTime => FreeRefreshTime.GetValue() - CurrentTime;
        public int RVIndex => RVCurrentIndex.GetValue();
        public int RVRewardRemainingTime => RVRefreshTime.GetValue() - CurrentTime;
        public int RemainingRewardsCount
        {
            get
            {
                var freeRewardCount = FreeRewardRemainingTime <= 0 ? 1 : 0;
                var rvRewardCount = RVRewards.Count - RVIndex;
                return freeRewardCount + rvRewardCount;
            }
        }

        #endregion
        
        #region Public Methods

        public void Init()
        {
            Reset();
        }
        
        public void Reset()
        {
            if (RVRewardRemainingTime <= 0)
            {
                RVCurrentIndex.SetValue(0);
            }
        }
        
        public void CollectFreeReward(IAPReward reward)
        {
            FreeRefreshTime.SetValue(CurrentTime + FreeRewardCooldown);
            
            GiveReward(reward);
        }

        public void CollectRVReward(IAPReward reward)
        {
            if (RVIndex == 0)
            {
                RVRefreshTime.SetValue(CurrentTime + RVRewardsCooldown);
            }
            
            var newRvIndex = RVIndex + 1;
            newRvIndex = Mathf.Clamp(newRvIndex, 0, RVRewards.Count);
            RVCurrentIndex.SetValue(newRvIndex);
            
            GiveReward(reward);
        }
        
        public IAPReward GetIAPRewardForRewardData(RewardData rewardData)
        {
            return RewardServiceProvider.RewardManager.GetIAPReward(rewardData);
        }
        
        #endregion
        
        #region Private Methods
        
        private void GiveReward(IAPReward reward)
        {
            var rewardOptions = new RewardOptions
            {
                Reward = reward,
                Feature = Feature.DailyReward,
                AnimationType = RewardAnimationType.Economy,
            };
            
            RewardServiceProvider.RewardManager.GiveReward(rewardOptions);
        }
        
        #endregion
        
        #region Debug Methods

        [Button]
        private void DebugReset()
        {
            FreeRefreshTime.SetValue(CurrentTime);
            RVRefreshTime.SetValue(CurrentTime);
            Init();
        }

        #endregion
    }
}