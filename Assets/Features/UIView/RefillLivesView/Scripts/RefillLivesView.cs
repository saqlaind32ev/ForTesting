using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using Analytics;
using TMPro;

using ApplicationFlow;
using DG.Tweening;
using Economy;
using Gameplay;
using MainMenu;
using Monetization;
using UI;

namespace Lives
{
    public class RefillLivesView : UIView
    {
        [Header("UI Refs")]
        [SerializeField] private TextMeshProUGUI DescriptionText;
        [SerializeField] private TextMeshProUGUI RefillLivesPrice;
        [SerializeField] private RectTransform ViewRect;
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private TextMeshProUGUI TimerInfoText;
        [SerializeField] private Canvas Canvas;
        [SerializeField] private CanvasGroup ContainerCanvasGroup;
        
        [Header("Game Objects")]
        [SerializeField] private GameObject InfiniteLivesObject;
        [SerializeField] private GameObject TimerObject;
        [SerializeField] private GameObject FullLivesText;
        
        [Header("Buttons")]
        [SerializeField] private Button BuyButton;
        [SerializeField] private RVButton RvButton;
        [SerializeField] private Button FreeButton;
        [SerializeField] private Button CloseButton;

        [Header("Objects")] 
        [SerializeField] private LifeSystem LifeSystem;
        [SerializeField] private Coin Coins;
        
        #region Private Variables

        private int _livesToRefill;
        private Action<bool> _closeCallback;
        private Sequence _viewFadeSequence;
        private static RefillLivesView _loadedPrefab;

        private const float NormalViewHeight = 1300;
        private const float ShortViewHeight = 1050;
        private const int InGameSortingLayer = 14;
        private const int MainMenuSortingLayer = 17;
        
        #endregion

        #region Properties

        private bool IsInGame => _listener != null;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            BuyButton.onClick.AddListener(OnBuyButtonPressed);
            FreeButton.onClick.AddListener(OnFreeButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
            RvButton.Init(RvSuccessfulCallback);
        }

        private void OnDisable()
        {
            BuyButton.onClick.RemoveListener(OnBuyButtonPressed);
            FreeButton.onClick.RemoveListener(OnFreeButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            
            _viewFadeSequence?.Kill();
        }

        #endregion

        #region Public Functions

        public static RefillLivesView Create(IGameLoop gameListener, IMainMenuView mainMenuListener, Action<bool> closeCallback = null)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<RefillLivesView>("RefillLivesView");
            }
            
            var refillLivesView = Instantiate(_loadedPrefab);
            refillLivesView.Initialize(gameListener, mainMenuListener, closeCallback);
            
            return refillLivesView;
        }

        #endregion

        #region Private Functions

        private void Initialize(IGameLoop gameListener,  IMainMenuView mainMenuListener, Action<bool> closeCallback)
        {
            base.Init(gameListener, mainMenuListener);
            _closeCallback = closeCallback;
            
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            
            _livesToRefill = LifeSystem.MaxLivesCount - LifeSystem.GetLivesCount();
            SetupView(_livesToRefill == 0);
            
            Canvas.sortingOrder = IsInGame ? InGameSortingLayer : MainMenuSortingLayer;
        }

        private void SetupView(bool isFullLives)
        {
            var hasInfiniteLives = LifeSystem.IsInfiniteLivesBoosterActive;
            InfiniteLivesObject.SetActive(hasInfiniteLives);

            var hasFreeLives = LifeSystem.IsFreeLivesRefillAvailable;
            BuyButton.gameObject.SetActive(!isFullLives && !hasFreeLives && !hasInfiniteLives);
            RvButton.gameObject.SetActive(!isFullLives && !hasFreeLives && !hasInfiniteLives && LifeSystem.CanShowRv);
            FreeButton.gameObject.SetActive(hasFreeLives && !hasInfiniteLives && !isFullLives);
            TimerObject.SetActive(hasInfiniteLives || !isFullLives);
            DescriptionText.gameObject.SetActive(isFullLives && !hasInfiniteLives);
            
            RefillLivesPrice.text = (LifeSystem.RefillPrice * _livesToRefill).ToString();
            FullLivesText.SetActive(isFullLives && !hasInfiniteLives);

            var viewHeight = hasInfiniteLives || isFullLives ? ShortViewHeight : NormalViewHeight;
            ViewRect.sizeDelta = new Vector2(ViewRect.sizeDelta.x, viewHeight);
            
            if (hasInfiniteLives)
            {
                TimerInfoText.text = "Infinite Lives";
                StartCoroutine(UpdateTimerCoroutine());
            }
            else if (isFullLives)
            {
                DescriptionText.text = "Lives Full";
            }
            else
            {
                TimerInfoText.text = "Next life in ";
                StartCoroutine(UpdateTimerCoroutine());
            }
        }

        private void RvSuccessfulCallback()
        {
            LifeSystem.AddRvLives();
            SetCanvasGroupInteractable(false);
            LivesAnimationView.Create(1, IsInGame, CloseRefillLivesView);
        }

        private void RefillAllLives()
        {
            LifeSystem.RefillLives();
            Coins.Remove(LifeSystem.RefillPrice * _livesToRefill, EconomyRewardType.lives, EconomyRewardName.lives, _livesToRefill, UIPlacement.refill_lives_view);
            SetCanvasGroupInteractable(false);
            LivesAnimationView.Create(_livesToRefill, IsInGame, CloseRefillLivesView);
        }

        private void CloseRefillLivesView()
        {
            if (IsInGame)
            {
                LifeSystem.SpendLife();
                _listener.CloseRefillLivesView(ViewCloseReason.Restart);
            }
            _closeCallback?.Invoke(true);
            Hide();
        }

        private void SetCanvasGroupInteractable(bool isInteractable)
        {
            ContainerCanvasGroup.interactable = isInteractable;
        }

        private void ViewFadeOutAnimation()
        {
            _viewFadeSequence?.Kill();
            _viewFadeSequence = DOTween.Sequence();
            
            _viewFadeSequence.Append(ContainerCanvasGroup.DOFade(0.0f, 0.5f));

            _viewFadeSequence.OnComplete(() =>
            {
                gameObject.SetActive(false);
                ContainerCanvasGroup.alpha = 1f;
            });
        }

        #endregion

        #region Override Functions

        public override void Hide(bool resumeGameplay = true)
        {
            if (IsInGame) GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            else GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            
            base.Hide(resumeGameplay);
        }

        #endregion
        
        #region Coroutines
        
        private IEnumerator UpdateTimerCoroutine()
        {
            var secondsRemaining = LifeSystem.GetRemainingTime();
            while (secondsRemaining >= 0)
            {
                int minutes = secondsRemaining / 60;
                int seconds = secondsRemaining % 60;
                string timeString = $"{minutes}M {seconds:D2}s";

                TimerText.text = timeString;

                yield return new WaitForSeconds(1f);
                secondsRemaining--;
            }
            DescriptionText.text = "00M 00s";
            CloseRefillLivesView();
        }
        
        #endregion

        #region Button Callbacks

        private void OnBuyButtonPressed()
        {
            if (Coins.GetValue() >= LifeSystem.RefillPrice * _livesToRefill)
            {
                RefillAllLives();
            }
            else
            {
                if (IsInGame)
                {
                    _listener.OpenStore(StoreOpenSource.InGameLives, null);
                }
                else if (_mainMenuListener != null)
                {
                    Hide();
                    GlobalView.GlobalViewListener.OpenStore(StoreOpenSource.MainMenuLives);
                }
            }
        }

        private void OnFreeButtonPressed()
        {
            LifeSystem.UseFreeLivesRefill();
            SetCanvasGroupInteractable(false);
            LivesAnimationView.Create(_livesToRefill, IsInGame, CloseRefillLivesView);
        }

        private void OnCloseButtonPressed()
        {
            if (IsInGame) _closeCallback?.Invoke(false);
            else GlobalView.SetButtonStatus(true);
            _listener?.CloseRefillLivesView(ViewCloseReason.None);
            Hide();
        }

        #endregion
    }
}
