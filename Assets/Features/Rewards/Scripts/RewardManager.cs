using UnityEngine;
using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using Economy;
using Mindstorm.Store;
using Monetization;
using UI;

namespace Rewards
{
    public class RewardManager : MonoBehaviour, IRewardManager
    {
        [Header("Prefabs")]
        [SerializeField] private CollectiveRewardsView CollectiveRewardsViewPrefab;
        
        [Header("Objects")]
        [SerializeField] private RewardHandler RewardHandler;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;
        
        private List<IRewardFilter> _rewardFilters = new();
        private Dictionary<string, IAPRewardType> _rewardTypeMap;
        
        #region Mono Methods

        private void Awake()
        {
            Init();
            DontDestroyOnLoad(gameObject);
        }

        #endregion

        #region Initialization

        private void Init()
        {
            RewardServiceProvider.Init(this);

            var rewards = Resources.LoadAll<IAPRewardType>("RewardTypes");
            _rewardTypeMap = rewards.ToDictionary(x => x.Name.ToLower());
        }

        #endregion

        #region Rewards Handling Methods

        private void GiveReward(RewardOptions options)
        {
            if (!IsRewardOptionsValid(options))
            {
                Debug.LogError($"[ERR][RM] Invalid reward options!");
                return;
            }

            var rewards = ProcessRewards(options);
            if (IsNullOrEmpty(rewards))
            {
                return;
            }

            options.Callback?.Invoke();
            LogItemsCollected(rewards, options.Placement);
            PlayAnimations(options, rewards);
        }

        IEnumerator GiveRewardRoutine(RewardOptions options)
        {
            if (!IsRewardOptionsValid(options))
            {
                Debug.LogError($"[ERR][RM] Invalid reward options!");
                yield break;
            }

            var rewards = ProcessRewards(options);
            if (IsNullOrEmpty(rewards))
            {
                options.Callback?.Invoke();
                yield break;
            }

            LogItemsCollected(rewards, options.Placement);
            yield return PlayAnimationsRoutine(options, rewards);
        }

        private List<IAPReward> ProcessRewards(RewardOptions options)
        {
            List<IAPReward> rewards = GetRewards(options);

            if (!IsNullOrEmpty(rewards))
            {
                UpdateDatabase(rewards);
                return rewards;
            }

            if (options.IAPItem != null)
            {
                rewards = FilterRewards(options.IAPItem.Rewards);
                if (!IsNullOrEmpty(rewards))
                {
                    options.IAPItem.Rewards = rewards;
                    UpdateDatabase(options.IAPItem);
                    return rewards;
                }
            }

            return null;
        }

        private bool IsNullOrEmpty(List<IAPReward> rewards)
        {
            return rewards == null || rewards.Count == 0;
        }

        private List<IAPReward> GetRewards(RewardOptions options)
        {
            List<IAPReward> rewards = new();

            if (options.Reward != null)
            {
                rewards.Add(options.Reward);
            }

            if (options.Rewards != null && options.Rewards.Count > 0)
            {
                rewards.AddRange(options.Rewards);
            }

            rewards = FilterRewards(rewards);

            return rewards;
        }

        private void UpdateDatabase(List<IAPReward> rewards)
        {
            RewardHandler.GiveRewards(rewards);
        }

        private void UpdateDatabase(StoreIAPItem iAPItem)
        {
            RewardHandler.GiveIAPRewards(iAPItem);
        }

        private void LogItemsCollected(List<IAPReward> rewards, string placement)
        {
            if (string.IsNullOrWhiteSpace(placement))
            {
                return;
            }

            if (rewards.Count == 1)
            {
                var reward = rewards[0];
            }
        }
        
        private IAPReward GetIAPReward(RewardData rewardData)
        {
            if (rewardData == null)
            {
                return null;
            }

            var rewardDataList = new List<RewardData>
            {
                rewardData
            };

            var iapRewards = GetIAPRewards(rewardDataList);

            if (iapRewards.Count == 0)
            {
                return null;
            }

            return iapRewards[0];
        }

        private List<IAPReward> GetIAPRewards(List<RewardData> rewardItems)
        {
            var iapRewards = new List<IAPReward>();

            foreach (var item in rewardItems)
            {
                if (_rewardTypeMap.TryGetValue(item.Type.ToLower(), out var rewardType))
                {
                    var iapReward = new IAPReward(item.Amount, rewardType);
                    iapRewards.Add(iapReward);
                }
            }

            return iapRewards;
        }

        #endregion

        #region Private Methods

        private bool IsRewardOptionsValid(RewardOptions options)
        {
            return options != null;
        }

        private void PlayAnimations(RewardOptions options, List<IAPReward> rewards)
        {
            switch (options.AnimationType)
            {
                case RewardAnimationType.Economy:
                    PlayEconomyAnimation(rewards, options);
                    break;
                case RewardAnimationType.None:
                default:
                    OnAnimationComplete(rewards, options);
                    break;
            }
        }

        private IEnumerator PlayAnimationsRoutine(RewardOptions options, List<IAPReward> rewards)
        {
            switch (options.AnimationType)
            {
                case RewardAnimationType.Economy:
                    yield return PlayEconomyAnimationRoutine(rewards, options);
                    break;
                case RewardAnimationType.Collective:
                    yield return PlayCollectiveRewardsAnimationRoutine(rewards, options);
                    break;
                case RewardAnimationType.None:
                default:
                    yield return OnAnimationCompleteRoutine(rewards, options);
                    break;
            }
        }

        private List<IAPReward> RemoveRewardOfCategory(List<IAPReward> rewards, IAPRewardCategory rewardToRemoveCategory)
        {
            if (rewards == null || rewards.Count <= 0) return rewards;

            return rewards.Where(reward => reward.RewardType.Category != rewardToRemoveCategory).ToList();
        }

        private List<IAPReward> FilterRewards(List<IAPReward> rewards)
        {
            if (rewards == null || rewards.Count <= 0) return rewards;

            foreach (var filter in _rewardFilters)
            {
                rewards = filter.GetFilteredRewards(rewards);
            }

            return rewards;
        }

        #endregion
        
        #region IRewardManager

        void IRewardManager.GiveReward(RewardOptions options)
        {
            GiveReward(options);
        }

        IEnumerator IRewardManager.GiveRewardRoutine(RewardOptions options)
        {
            yield return GiveRewardRoutine(options);
        }

        IAPReward IRewardManager.GetIAPReward(RewardData rewardData)
        {
            return GetIAPReward(rewardData);
        }

        #endregion

        #region Economy Animation

        private void PlayEconomyAnimation(List<IAPReward> iAPRewards, RewardOptions options)
        {
            PlayEconomyAnimation(iAPRewards, () => OnAnimationComplete(iAPRewards, options));
        }

        private IEnumerator PlayEconomyAnimationRoutine(List<IAPReward> iAPRewards, RewardOptions options)
        {
            EconomyAnimationView animationView = PlayEconomyAnimation(iAPRewards, (Action)null);
            
            yield return new WaitUntil(() => animationView == null);
            yield return OnAnimationCompleteRoutine(iAPRewards, options);
        }

        private EconomyAnimationView PlayEconomyAnimation(List<IAPReward> iAPRewards, Action onComplete)
        {
            EconomyAnimationView animationView = null;
        
            if (iAPRewards.Count > 1)
            {
                if (iAPRewards.Any(x => x.RewardType.IsCoins))
                {
                    GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
                    onComplete += () =>
                    {
                        GlobalView.UpdateGlobalView(GlobalViewState.Previous, GlobalViewAnimationType.None);
                    };
                }
                
                animationView = EconomyAnimationView.PlayIAPAnimation(iAPRewards, callback: onComplete);
            }
            else
            {
                var reward = iAPRewards[0];
                if (reward.RewardType.IsCoins)
                {
                    GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
                    onComplete += () =>
                    {
                        GlobalView.UpdateGlobalView(GlobalViewState.Previous, GlobalViewAnimationType.None);
                    };
                    
                    animationView = EconomyAnimationView.PlayCoinAnimation(10, callBack: onComplete);
                }
                else if (reward.RewardType.IsBooster)
                {
                    animationView = EconomyAnimationView.PlayBoosterAnimation(
                        reward.RewardType.GetIcon, reward.RewardAmount, false, onComplete);
                }
                else if (reward.RewardType.Name.ToLower().Contains("live"))
                {
                    animationView = EconomyAnimationView.PlayIAPAnimation(iAPRewards, callback: onComplete);
                }
                else
                {
                    onComplete?.Invoke();
                }
            }
        
            return animationView;
        }
        
        private IEnumerator PlayCollectiveRewardsAnimationRoutine(List<IAPReward> rewards, RewardOptions options)
        {
            var view = Instantiate(CollectiveRewardsViewPrefab);
            //options?.Handler?.ViewOpened(view);
            view.Init(rewards, options.CollectiveRewardsViewData, null);

            yield return new WaitUntil(() => view == null);
            yield return OnAnimationCompleteRoutine(rewards, options);
        }

        #endregion

        #region On Animation Complete

        private void OnAnimationComplete(List<IAPReward> iAPRewards, RewardOptions options)
        {
            options?.Handler?.ViewClosed();
            options?.Callback?.Invoke();
        }

        private IEnumerator OnAnimationCompleteRoutine(List<IAPReward> iAPRewards, RewardOptions options)
        {
            options?.Handler?.ViewClosed();
            options?.Callback?.Invoke();
            yield return null;
        }

        #endregion
    }
}