using UnityEngine;

using Mindstorm.Variables;

namespace PiggyBank
{
    // [CreateAssetMenu(fileName = "PiggyBankCoin", menuName = "PiggyBank/PiggyBankCoin")]
    public class PiggyBankCoin : DBInt
    {
        [Header("Objects")]
        [SerializeField] private PiggyBankConfig PiggyBankConfig;

        #region Public Functions

        public void AddCoins()
        {
            AddCoins(PiggyBankConfig.CoinsToAdd);
        }

        #endregion

        #region Private Functions

        private void AddCoins(int amount)
        {
            var newValue = Mathf.Clamp(Value + amount, 0, PiggyBankConfig.MaxCoins);
            SetValue(newValue);
        }

        #endregion
    }
}