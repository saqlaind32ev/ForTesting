using System;
using System.Linq;
using ApplicationFlow;
using Economy;
using UI;
using UnityEngine;

using MainMenu;
using Mindstorm.Store;
using Mindstorm.Variables;
using Monetization;

namespace PiggyBank
{
    // [CreateAssetMenu(fileName = "PiggyBankSystem", menuName = "PiggyBank/PiggyBankSystem")]
    public class PiggyBankSystem : ScriptableObject, IItemPurchase
    {
        [Header("Objects")]
        [SerializeField] private StoreIAPItem PiggyBankIAPItem;
        [SerializeField] private IAPStore IAPStore;
        [SerializeField] private ApplicationUserState ApplicationUserState;
        
        [Header("Variables")]
        [SerializeField] private PiggyBankCoin Coins;
        [SerializeField] private PiggyBankConfig PiggyBankConfig;
        [SerializeField] private DBInt LastSeenPiggyBankValue;
        [SerializeField] private Int PiggyViewFrequency;
        [SerializeField] private Coin PlayerCoins;
        [SerializeField] private DBBool HasSeenPiggyFSP;

        #region Private Variables

        private PiggyBankView _piggyBankView;
        [NonSerialized] private bool _hasCompletedOrFailedLevel = false;
        private IMainMenuView _listener;

        #endregion

        #region Properties

        public bool IsPiggyBankFull => Coins >= PiggyBankConfig.MaxCoins;
        public int CurrentPiggyBankCoins => Coins;
        private bool CanShowFirstPiggyFSP => IsPiggyBankFull && !HasSeenPiggyFSP;
        private bool CanShowExtraPiggyFSP => IsPiggyBankFull && 
                                             _hasCompletedOrFailedLevel && 
                                             PlayerCoins <= PiggyBankConfig.MinCoinsRequiredForFsp && 
                                             PiggyViewFrequency < PiggyBankConfig.MaxFSPForSession;
        public bool CanShowPiggyPopup => (CanShowFirstPiggyFSP || CanShowExtraPiggyFSP) && ApplicationUserState.LevelsCompletedInSession >= 1;
        public bool CanShowPiggyButton => PiggyBankConfig.CanShowMMButton;
        public int PiggyRewardCoins => Coins + PiggyBankConfig.CoinsToAdd > PiggyBankConfig.MaxCoins ? PiggyBankConfig.MaxCoins - Coins : PiggyBankConfig.CoinsToAdd;
        public bool CanAddMoreToPiggyBank => Coins < PiggyBankConfig.MaxCoins;

        #endregion

        #region Public Functions

        public void Init()
        {
            
        }

        public void AddCoins()
        {
            Coins.AddCoins();
        }

        public UIView ShowPiggyFSP(IMainMenuView listener)
        {
            CreatePiggyBankView(listener); 
            if (CanShowExtraPiggyFSP) PiggyViewFrequency.ApplyChange(1); 
            HasSeenPiggyFSP.SetValue(true);
            
            return _piggyBankView;
        }

        public void CreatePiggyBankView(IMainMenuView listener)
        {
            _piggyBankView = PiggyBankView.Create(listener);
        }

        public void SetHasSeenPiggyBankValue()
        {
            LastSeenPiggyBankValue.SetValue(Coins);
        }

        public void BuyPiggyBankIAP()
        {
            if (!IsPiggyBankFull) return;
            
            var coinReward = PiggyBankIAPItem.Rewards.FirstOrDefault(r => r.RewardType.Category == IAPRewardCategory.Coins);
            if (coinReward == null) return;
            coinReward.RewardAmount = PiggyBankConfig.MaxCoins;
            _piggyBankView?.SetPurchaseOverlayActive(true);
            
            IAPStore.PurcahseItem(PiggyBankIAPItem, this);
        }

        public int GetLastSeenPiggyBankCoins()
        {
            if (LastSeenPiggyBankValue > Coins) LastSeenPiggyBankValue.ResetToDefaultValue();
            return LastSeenPiggyBankValue;
        }
        
        public string GetPriceText()
        {
            var currencyType = PiggyBankIAPItem.CurrencyType;
            switch (currencyType)
            {
                case StoreCurrencyType.Hard:
                    return PiggyBankIAPItem.GetLocalizePrice();
                default:
                    return "Free";
            }
        }

        public void SetHasCompletedOrFailedLevel(bool hasCompletedOrFailedLevel)
        {
            _hasCompletedOrFailedLevel = hasCompletedOrFailedLevel;
        }

        public void LevelComplete(bool canShowPiggyBank)
        {
            if (canShowPiggyBank) AddCoins();
            SetHasCompletedOrFailedLevel(true);
        }

        public void LevelFail()
        {
            SetHasCompletedOrFailedLevel(true);
        }
        
        public void LevelAbandon()
        {
            SetHasCompletedOrFailedLevel(false);
        }

        #endregion

        #region Private Functions

        private void ResetPiggyBank()
        {
            Coins.ResetToDefaultValue();
            LastSeenPiggyBankValue.ResetToDefaultValue();
            HasSeenPiggyFSP.SetValue(false);
            PiggyViewFrequency.ResetToDefaultValue();
            _hasCompletedOrFailedLevel = false;
        }

        #endregion
        
        #region IItemPurchase

        void IItemPurchase.PurchaseSuccess(IAPItem iAPItem)
        {
            ResetPiggyBank();
            _piggyBankView?.PiggyBankPurchaseSuccessful(iAPItem);
        }
        
        void IItemPurchase.PurchaseFail(IAPItem iAPItem)
        {
            _piggyBankView?.SetPurchaseOverlayActive(false);
        }
        
        #endregion
    }
}