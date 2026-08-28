using System;
using Analytics;
using Economy;
using UnityEngine;

namespace Gameplay
{
    // [CreateAssetMenu(fileName = "LevelCompleteConfig", menuName = "LevelComplete/LevelCompleteConfig")]
    public class LevelCompleteConfig : ScriptableObject
    {
        [Header("Config")] 
        [SerializeField] private int CoinReward;
        [SerializeField] private int CoinRvReward;

        [Header("Objects")] 
        [SerializeField] private Coin Coins;

        #region Properties

        public int CoinRewardAmount => CoinReward;
        public int RvRewardAmount => CoinRvReward;

        #endregion

        #region Public Functions

        public void RewardCoins(Action callback)
        {
            Coins.Add(CoinReward, UIPlacement.level_complete_view);
            EconomyAnimationView.PlayCoinAnimation(CoinReward, true, callback, true);
        }

        public void RewardRvCoins(Action callback)
        {
            Coins.Add(CoinRvReward, UIPlacement.level_complete_view);
            EconomyAnimationView.PlayCoinAnimation(CoinRvReward, true, callback, true);
        }

        #endregion
    }
}