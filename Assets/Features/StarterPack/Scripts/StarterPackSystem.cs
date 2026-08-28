using System;
using ApplicationFlow;
using Gameplay;
using UnityEngine;

using Mindstorm.Store;
using Monetization;
using MainMenu;
using Mindstorm.Variables;
using UI;

namespace StarterPack
{
    // [CreateAssetMenu(fileName = "StarterPackSystem", menuName = "StarterPack/StarterPackSystem")]
    public class StarterPackSystem : ScriptableObject, IItemPurchase
    {
        [Header("Objects")]
        [SerializeField] private StoreIAPItem StarterPackIAP;
        [SerializeField] private IAPStore IAPStore;
        [SerializeField] private StarterPackConfig StarterPackConfig;
        [SerializeField] private ApplicationUserState ApplicationUserState;
        
        [Header("Variables")]
        [SerializeField] private DBBool HasPurchasedStarterPack;
        [SerializeField] private DBInt StarterPackStartTimeEpoch;
        
        #region Private Variables
        
        [NonSerialized] private StarterPackView _starterPackView;
        [NonSerialized] private bool _hasSeenPopupInSession = false;
        [NonSerialized] private bool _hasPurchasedIAPInSession = false;
        [NonSerialized] private bool _hasSeenPopupInMainMenu = false;
        
        #endregion

        #region Properties

        public bool CanShowPopup => !_hasSeenPopupInSession && IsActive && !_hasPurchasedIAPInSession;
        public bool CanShowPopupInMainMenu => !_hasSeenPopupInMainMenu && IsActive && 
                                              ApplicationUserState.LevelsCompletedInSession >= StarterPackConfig.MinCompletedLevels;
        public bool IsAvailable => !HasPurchasedStarterPack && IsActive;
        public int RemainingTime => StarterPackConfig.RemainingTime;
        private int CurrentTime => StarterPackConfig.CurrentTime;
        private bool IsActive => !HasPurchased && RemainingTime > 0 && StarterPackConfig.IsEnabled;
        private bool HasPurchased => HasPurchasedStarterPack.GetValue();

        #endregion
        
        #region Public Functions

        public void Init()
        {
            if (StarterPackStartTimeEpoch.GetValue() == 0)
            {
                StarterPackStartTimeEpoch.SetValue(CurrentTime);
            }
        }

        public UIView CreateStarterPackFSP(IMainMenuView mainMenuView, IGameLoop gameLoop, Action closeCallback = null)
        {
            if (!IsAvailable) return null;
            _starterPackView = StarterPackView.Create(mainMenuView, gameLoop, StarterPackIAP, closeCallback);
            
            if (mainMenuView == null)
                _hasSeenPopupInSession = true;
            
            return _starterPackView;
        }

        public void BuyMasterOffer()
        {
            _starterPackView?.SetPurchaseOverlayActive(true);
            IAPStore.PurcahseItem(StarterPackIAP, this);
        }

        public void PurchasedOffer()
        {
            HasPurchasedStarterPack.SetValue(true);
        }
        
        public void PurchaseIAP()
        {
            _hasPurchasedIAPInSession = true;
        }

        public void HasSeenPopupInMainMenu()
        {
            _hasSeenPopupInMainMenu = true;
        }

        #endregion
        
        #region IItemPurchase

        void IItemPurchase.PurchaseSuccess(IAPItem iAPItem)
        {
            _starterPackView?.StartPostPurchaseSuccess(iAPItem);
            PurchasedOffer();
        }
        
        void IItemPurchase.PurchaseFail(IAPItem iAPItem)
        {
            _starterPackView?.SetPurchaseOverlayActive(false);
        }
        
        #endregion

        #region Debug Functions

        public void Add1DayForStarterPack()
        {
            if (HasPurchasedStarterPack) HasPurchasedStarterPack.SetValue(false);
            StarterPackConfig.Add1DayToDuration();
        }

        public void Spend1DayForStarterPack()
        {
            if (HasPurchasedStarterPack) return;
            StarterPackConfig.Remove1DayFromDuration();
        }

        public void ResetStarterPack()
        {
            StarterPackStartTimeEpoch.SetValue(CurrentTime);
            _hasSeenPopupInSession = false;
            _hasPurchasedIAPInSession = false;
            _hasSeenPopupInMainMenu = false;
            HasPurchasedStarterPack.SetValue(false);
        }

        #endregion
    }
}