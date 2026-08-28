using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

using ApplicationFlow;
using Catalog;
using DailyReward;
using DG.Tweening;
using Gameplay;
using LiveOps;
using Lives;
using MainMenu;
using Mindstorm.CustomExtensions;
using Mindstorm.Variables;
using Monetization;
using PiggyBank;
using BattlePass;
using Profile;
using PoolParty;
using RemoveAds;
using StarterPack;
using TMPro;

namespace UI
{
    public class MainMenuView : UIView, IMainMenuView
    {
        [Header("UI Refs")]
        [SerializeField] private Button PlayButton;
        [SerializeField] private Button SettingsButton;
        [SerializeField] private TextMeshProUGUI LevelText;
        [SerializeField] private List<MainMenuCart> LevelCarts;
        [SerializeField] private MainMenuBar MainMenuBar;
        [SerializeField] private RectTransform ContainerRect;
        [SerializeField] private CanvasGroup MainMenuCanvasGroup;
        [SerializeField] private CanvasGroup NavBarCanvasGroup;
        [SerializeField] private ProfileMMButton ProfileButton;
        [SerializeField] private ProfileItemsRewardView ProfileItemsRewardView;

        [Header("MMButtons")]
        [SerializeField] private RemoveAdsMMButton RemoveAdsButton;
        [SerializeField] private DailyRewardMMButton DailyRewardButton;
        [SerializeField] private PiggyBankMMButton PiggyBankButton;
        [SerializeField] private BattlePassMMButton BattlePassButton;
        [SerializeField] private StarterPackMMButton StarterPackButton;
        [SerializeField] private PoolPartyMMButton PoolPartyButton;

        [Header("Game Objects")]
        [SerializeField] private RectTransform DifficultyBannersRect;
        [SerializeField] private GameObject HardLevelBanner;
        [SerializeField] private GameObject SuperHardLevelBanner;
        
        [Header("Objects")]
        [SerializeField] private MainMenuState MainMenuState;
        [SerializeField] private LevelCompleteAnimationConfig AnimationConfig;
        [SerializeField] private CatalogSystem CatalogSystem;
        [SerializeField] private StoreSystem StoreSystem;
        [SerializeField] private LifeSystem LifeSystem;
        [SerializeField] private LiveOpsSystem LiveOpsSystem;
        [SerializeField] private RemoveAdsSystem RemoveAdsSystem;
        
        [Header("Variables")]
        [SerializeField] private DBInt Level;
        [SerializeField] private DBBool IsLevelComplete;

        #region Private Variables
        
        private Sequence _levelCompleteSequence;
        private NavBarButtonType _currentNavBarButton;
        private UIView _currentView;
        private Coroutine _showCoroutine;

        #endregion
        
        #region Mono

        private void OnEnable()
        {
            LiveOpsSystem.RegisterListeners(this);
            
            PlayButton.onClick.AddListener(OnPlayButtonPressed);
            SettingsButton.onClick.AddListener(OnSettingsButtonPress);
            
            Initialize();
        }

        private void OnDisable()
        {
            PlayButton.onClick.RemoveListener(OnPlayButtonPressed);
            SettingsButton.onClick.RemoveListener(OnSettingsButtonPress);
            
            _levelCompleteSequence?.Kill();
            DifficultyBannersRect.DOKill();
            StopShowCoroutine();
        }

        #endregion
        
        #region Private Functions

        private void Initialize()
        {
            base.Init(this);
            
            SetupUI();
            SetOfferButtons();
            SetupLevelCarts();
            
            ProfileButton.Init(this);
            MainMenuBar.Init(this);
            _currentNavBarButton = NavBarButtonType.Home;
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.SlideIn);
            GlobalView.SetButtonStatus(true);
            StopShowCoroutine();
            _showCoroutine = StartCoroutine(ShowCoroutine());
        }

        private void SetupUI()
        {
            LevelText.text = $"Level {Level.GetValue()}";
        }

        private void SetupDifficultyBanners()
        {
            var level = CatalogSystem.GetCurrentCatalog().GetCurrentLevelConfig();
            HardLevelBanner.SetActive(level.DifficultyLevel == DifficultyLevel.Hard);
            SuperHardLevelBanner.SetActive(level.DifficultyLevel == DifficultyLevel.SuperHard);
            
            DifficultyBannersRect.SetScale(0);
            DifficultyBannersRect.DOScale(1, 0.5f).SetEase(Ease.OutBack);
        }

        private void SetupLevelCarts()
        {
            if (LevelCarts == null || LevelCarts.Count < 3) return;

            var level = Level.GetValue();
            if (IsLevelComplete)
                level -= 1;

            var catalog = CatalogSystem.GetCurrentCatalog();
            var difficulty1 = catalog.GetSpecificLevelConfig(level - 1).DifficultyLevel;
            var difficulty2 = catalog.GetSpecificLevelConfig(level).DifficultyLevel;
            var difficulty3 = catalog.GetSpecificLevelConfig(level + 1).DifficultyLevel;
            
            LevelCarts[0].Init(level, IsLevelComplete ? MainMenuCartState.ColorIdle : MainMenuCartState.GrayIdle, difficulty1);
            LevelCarts[1].Init(level + 1, IsLevelComplete ? MainMenuCartState.GrayIdle : MainMenuCartState.DarkIdle, difficulty2);
            LevelCarts[2].Init(level + 2, MainMenuCartState.DarkIdle, difficulty3);
        }

        private void SetOfferButtons()
        {
            SetIAPOfferButtonState();
            
            RemoveAdsButton.Init(this);
            PiggyBankButton.Init(this);
            DailyRewardButton.Init(this);
            BattlePassButton.Init(this);
            StarterPackButton.Init(this);
            PoolPartyButton.Init(this);
        }

        private void SetIAPOfferButtonState()
        {
            StarterPackButton.gameObject.SetActive(LiveOpsSystem.CanShowStarterPack);
            PiggyBankButton.gameObject.SetActive(LiveOpsSystem.CanShowPiggyBank);
        }

        private IEnumerator ShowCoroutine()
        {
            var isLevelComplete = IsLevelComplete.GetValue();
            yield return LiveOpsSystem.AutoOpenViews(isLevelComplete);
            yield return LiveOpsSystem.MainMenuStart(IsLevelComplete, this);
            AnimateOfferButtons();
            yield return AnimateLevelCarts();
            yield return new WaitForSeconds(0.8f);
            yield return ProfileItemsRewardView.ShowNewProfileItems(this);
            SetupDifficultyBanners();
        }

        private IEnumerator AnimateLevelCarts()
        {
            var wait = new WaitForSeconds(0.5f);
            
            if (!IsLevelComplete)
            {
                LevelCarts[2].SetState(MainMenuCartState.DarkIdle);
                LevelCarts[0].SetState(MainMenuCartState.Color);
                yield return wait;
                LevelCarts[1].SetState(MainMenuCartState.Gray);
                
                yield break;
            }
            
            IsLevelComplete.SetValue(false);
            
            LevelCarts[0].SetState(MainMenuCartState.Out);
            yield return wait;
            LevelCarts[1].SetState(MainMenuCartState.Color);
            yield return wait;
            LevelCarts[2].SetState(MainMenuCartState.Gray);
        }

        private void AnimateOfferButtons()
        {
            PiggyBankButton.UpdateButtonState();
            BattlePassButton.UpdateButtonState(true);
        }

        private void PlayLevel()
        {
            gameObject.SetActive(false);
            MainMenuBar.gameObject.SetActive(false);
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            MainMenuState.Play();
        }

        private void AddView(UIView view)
        {
            _currentView = view;
        }
        
        private void RemoveView()
        {
            _currentView = null;
        }

        private void RefreshOfferButtons()
        {
            RemoveAdsButton.UpdateButtonState();
            PiggyBankButton.UpdateButtonState();
            DailyRewardButton.UpdateButtonState();
            StarterPackButton.UpdateButtonState();
            BattlePassButton.UpdateButtonState(true);
            PoolPartyButton.UpdateButtonState(true);
            SetIAPOfferButtonState();
        }

        private void StopShowCoroutine()
        {
            if (_showCoroutine != null)
            {
                StopCoroutine(_showCoroutine);
                _showCoroutine = null;
            }
        }

        #endregion

        #region Callbacks

        private void OnPlayButtonPressed()
        {
            if (LifeSystem.HasLife)
            {
                PlayLevel();
            }
            else
            {
                RefillLivesView.Create(null, this, (flag) => PlayLevel());
                GlobalView.SetButtonStatus(false);
            }
        }

        private void OnSettingsButtonPress()
        {
            var settingsView = SettingsView.Create();
            AddView(settingsView);
        }

        #endregion

        #region IMainMenuView Implementation

        void IMainMenuView.ViewOpened(UIView openedView)
        {
            AddView(openedView);
        }

        void IMainMenuView.ViewClosed()
        {
            RemoveView();
        }

        void IMainMenuView.SlideOut(bool isLeft)
        {
            ContainerRect.DOKill();
            ContainerRect.SetLocalPositionX(0);
            ContainerRect.DOLocalMoveX(isLeft ? -ContainerRect.rect.width : ContainerRect.rect.width, 0.3f).SetEase(Ease.OutQuad);
        }

        void IMainMenuView.SlideIn(bool isLeft)
        {
            RefreshOfferButtons();
            ContainerRect.DOKill();
            ContainerRect.SetLocalPositionX(isLeft ? -ContainerRect.rect.width : ContainerRect.rect.width);
            ContainerRect.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutQuad);
        }

        void IMainMenuView.SelectNavBarButton(NavBarButtonType buttonType)
        {
            if (_currentNavBarButton == buttonType) return;
            
            switch (buttonType)
            {
                case NavBarButtonType.Home:
                    GlobalView.SetButtonStatus(true);
                    StoreSystem.HideStore();
                    RemoveView();
                    break;
                case NavBarButtonType.Shop:
                    GlobalView.SetButtonStatus(false, true);
                    var storeView = StoreSystem.ShowStore(StoreOpenSource.MainMenu, null, null);
                    AddView(storeView);
                    break;
            }
            
            _currentNavBarButton = buttonType;
        }

        void IMainMenuView.OpenRemoveAdsFsp()
        {
            RemoveAdsSystem.CreateRemoveAdsView(this, null);
        }

        void IMainMenuView.RefreshOfferButtons()
        {
            RefreshOfferButtons();
        }

        bool IMainMenuView.CanOpenView()
        {
            return _currentView == null;
        }

        void IMainMenuView.UpdateProfileButton()
        {
            ProfileButton.UpdateButton();
        }

        void IMainMenuView.ShowMainMenu()
        {
            MainMenuCanvasGroup.alpha = 1;
            NavBarCanvasGroup.alpha = 1;
        }

        void IMainMenuView.HideMainMenu()
        {
            MainMenuCanvasGroup.alpha = 0;
            NavBarCanvasGroup.alpha = 0;
        }

        void IMainMenuView.PlayProfileButtonImpact()
        {
            ProfileButton.PlayImpactAnimation();
        }

        void IMainMenuView.CheckForNewProfileItems()
        {
            ProfileButton.UpdateButton();
            StartCoroutine(ProfileItemsRewardView.ShowNewProfileItems(this));
        }

        #endregion
    }
}
