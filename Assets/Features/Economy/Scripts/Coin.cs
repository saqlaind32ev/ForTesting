using Analytics;
using Mindstorm.Variables;
using UnityEngine;

namespace Economy
{
    [CreateAssetMenu(fileName = "v_Coin", menuName = "Economy/Coins")]
    public class Coin : DBInt
    {
        public delegate void CoinUpdateDelegate(int coinAmountAdded , bool coinRemoved);
        public static event CoinUpdateDelegate CoinUpdated;

        #region Public Functions

        public void Add(int amount, UIPlacement placement)
        {
            ApplyChange(amount);
            CoinUpdated?.Invoke(amount,false);
            AnalyticsSystem.OnItemCollected?.Invoke(placement,EconomyRewardName.coin.ToString(),amount);
        }

        public void Remove(int coinSpentAmount, EconomyRewardType rewardType, EconomyRewardName rewardName, int rewardAmount, UIPlacement placement)
        {
            ApplyChange(-coinSpentAmount);
            CoinUpdated?.Invoke(-coinSpentAmount,true);
            AnalyticsSystem.OnEconomyEvent?.Invoke(rewardName.ToString(), rewardType.ToString(), rewardAmount, placement, coinSpentAmount, CurrencyType.Coins);
        }

        #endregion
    }
}
