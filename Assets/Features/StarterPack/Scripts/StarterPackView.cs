using System;
using System.Collections;
using System.Collections.Generic;
using Gameplay;
using UnityEngine;
using UnityEngine.UI;

using MainMenu;
using Mindstorm.Store;
using Monetization;
using Rewards;
using TMPro;
using UI;

namespace StarterPack
{
    public class StarterPackView : UIView
    {
        [Header("UI References")] 
        [SerializeField] private Button BuyButton;
        [SerializeField] private Button CloseButton;
        [SerializeField] private Transform MainRewardContainer;
        [SerializeField] private Transform ItemsContainer;
        [SerializeField] private MainRewardElement MainRewardElement;
        [SerializeField] private RewardElement RewardElementPrefab;
        [SerializeField] private GameObject PurchaseOverlay;
        [SerializeField] private TextMeshProUGUI PriceText;
        
        [Header("Objects")]
        [SerializeField] private StarterPackSystem StarterPackSystem;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;

        #region Private Variables

        [NonSerialized] private Action _closeCallback;
        [NonSerialized] private IAPReward _mainReward;
        
        private static StarterPackView _loadedPrefab;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            BuyButton.onClick.AddListener(OnBuyButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }

        private void OnDisable()
        {
            BuyButton.onClick.RemoveListener(OnBuyButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
        }

        #endregion

        #region Public Functions

        public static StarterPackView Create(IMainMenuView mainMenuView, IGameLoop gameLoop, StoreIAPItem starterPackItem, Action closeCallback)
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<StarterPackView>("StarterPackView");
            }
            
            var starterPackView = Instantiate(_loadedPrefab);
            starterPackView.Initialize(mainMenuView, gameLoop, starterPackItem, closeCallback);
            
            return starterPackView;
        }

        public void SetPurchaseOverlayActive(bool active)
        {
            PurchaseOverlay.SetActive(active);
        }

        public void StartPostPurchaseSuccess(IAPItem iAPItem)
        {
            StartCoroutine(PostPurchaseSuccess(iAPItem));
        }

        #endregion

        #region Private Functions

        private void Initialize(IMainMenuView mainMenuView, IGameLoop gameLoop, StoreIAPItem starterPackItem, Action closeCallback)
        {
            base.Init(gameLoop, mainMenuView);
            _closeCallback = closeCallback;
            SpawnRewards(starterPackItem);
            PriceText.text = GetPriceText(starterPackItem);
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
        }

        private void Hide()
        {
            if (_mainMenuListener != null)
                GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            else
                GlobalView.UpdateGlobalView(GlobalViewState.Previous, GlobalViewAnimationType.None);
            
            _closeCallback?.Invoke();
            base.Hide();
        }

        private void SpawnRewards(StoreIAPItem starterPackItem)
        {
            var mainReward = MainRewardElement.GetMainReward(starterPackItem);
            
            var rewards = starterPackItem.Rewards;
            foreach (var reward in rewards)
            {
                if (reward != mainReward)
                {
                    SpawnRewardItem(reward);
                }
            }
        }
        
        private void SpawnRewardItem(IAPReward reward)
        {
            var item = Instantiate(RewardElementPrefab, ItemsContainer);
            item.Init(reward);
        }
        
        private string GetPriceText(StoreIAPItem starterPackItem)
        {
            var currencyType = starterPackItem.CurrencyType;
            switch (currencyType)
            {
                case StoreCurrencyType.Hard:
                    return starterPackItem.GetLocalizePrice();
                default:
                    return "Free";
            }
        }

        #endregion

        #region IENumerators

        private IEnumerator PostPurchaseSuccess(IAPItem iAPItem)
        {
            SetPurchaseOverlayActive(false);
            CloseButton.interactable = false;
            BuyButton.interactable = false;
            
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.SlideIn);
            GlobalView.SetButtonStatus(false);
            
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

        #endregion

        #region Button Callbacks

        private void OnBuyButtonPressed()
        {
            StarterPackSystem.BuyMasterOffer();
        }

        private void OnCloseButtonPressed()
        {
            Hide();
        }

        #endregion
    }
}