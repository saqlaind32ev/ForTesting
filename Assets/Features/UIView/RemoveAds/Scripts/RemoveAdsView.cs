using System;
using System.Collections;
using ApplicationFlow;
using MainMenu;
using Mindstorm.Store;
using Monetization;
using Rewards;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace UI
{
    public class RemoveAdsView : UIView, IItemPurchase
    {
        [Header("UI Refs")]
        [SerializeField] private TextMeshProUGUI PriceText;
        [SerializeField] private Button PurchaseButton;
        [SerializeField] private Button CloseButton;

        [Header("Objects")]
        [SerializeField] private IAPItem IAPItem;
        [SerializeField] private IAPStore IAPStore;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;

        #region Private Variables

        private static RemoveAdsView _loadedPrefab;
        
        private Action _callback;

        #endregion
        
        #region Mono Methods
        
        private void OnEnable()
        {
            PurchaseButton.onClick.AddListener(OnPurchaseButtonPress);
            CloseButton.onClick.AddListener(OnCloseButtonPress);
        }

        private void OnDisable()
        {
            PurchaseButton.onClick.RemoveListener(OnPurchaseButtonPress);
            CloseButton.onClick.RemoveListener(OnCloseButtonPress);
        }
        
        #endregion
        
        #region Public Methods

        public static RemoveAdsView Create(IMainMenuView mainMenuListener, Action callback)
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<RemoveAdsView>("RemoveAdsView");
            }
            
            var removeAdsView = Instantiate(_loadedPrefab);
            removeAdsView.Initialize(mainMenuListener, callback);
            return removeAdsView;
        }
        
        #endregion
        
        #region Private Methods

        private void Initialize(IMainMenuView mainMenuListener, Action callback)
        {
            base.Init(mainMenuListener);
            _callback = callback;

            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            SetupUI();
        }

        private void SetupUI()
        {
            PriceText.text = IAPItem.GetLocalizePrice();
        }
        
        private IEnumerator PostPurchaseSuccess(IAPItem iAPItem)
        {
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            
            var rewardOptions = new RewardOptions
            {
                IAPItem = (StoreIAPItem)iAPItem,
                Feature = Feature.None,
                AnimationType = RewardAnimationType.Economy
            };
            yield return RewardServiceProvider.RewardManager.GiveRewardRoutine(rewardOptions);

            _mainMenuListener?.RefreshOfferButtons();
            Hide();
        }

        private void Hide()
        {
            if (_mainMenuListener != null)
                GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            else
                GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            
            _callback?.Invoke();
            
            Destroy(gameObject);
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnPurchaseButtonPress()
        {
            IAPStore.PurcahseItem(IAPItem, this);
        }

        private void OnCloseButtonPress()
        {
            Hide();
        }
        
        #endregion

        #region IItemPurchase

        void IItemPurchase.PurchaseSuccess(IAPItem iAPItem)
        {
            StartCoroutine(PostPurchaseSuccess(iAPItem));
        }
        
        void IItemPurchase.PurchaseFail(IAPItem iAPItem)
        {
            
        }
        
        #endregion
    }
}