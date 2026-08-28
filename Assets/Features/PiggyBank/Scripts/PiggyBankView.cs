using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;
using TMPro;

using MainMenu;
using Mindstorm.Store;
using Monetization;
using PiggyBank;
using Rewards;

namespace UI
{
    public class PiggyBankView : UIView
    {
        [Header("UI References")]
        [SerializeField] private Button CloseButton;
        [SerializeField] private Button InfoButton;
        [SerializeField] private Image BarFillImage;
        [SerializeField] private Animator PiggyAnimator;
        [SerializeField] private TextMeshProUGUI CurrentCoinsText;
        [SerializeField] private TextMeshProUGUI MaxCoinsText;
        [SerializeField] private GameObject PurchaseOverlay;
        [SerializeField] private CanvasGroup FloaterCanvasGroup;
        
        [Header("Break Button References")]
        [SerializeField] private Button BreakButton;
        [SerializeField] private ButtonClick BreakButtonBehavior;
        [SerializeField] private GameObject GoldenImageBaseObject;
        [SerializeField] private Image TopImage;
        [SerializeField] private Sprite EnabledTopSprite;
        [SerializeField] private Sprite DisabledTopSprite;
        [SerializeField] private Image BaseImage;
        [SerializeField] private Color EnabledBaseColor;
        [SerializeField] private Color DisabledBaseColor;
        [SerializeField] private TextMeshProUGUI PriceText;
        [SerializeField] private TextMeshProUGUI BreakTextTransform;
        
        [Header("Objects")]
        [SerializeField] private PiggyBankSystem PiggyBankSystem;
        [SerializeField] private PiggyBankConfig PiggyBankConfig;
        [SerializeField] private PiggyBankAnimationConfig AnimationConfig;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;

        #region Private Variables

        private Sequence _barAnimationSequence;
        private Sequence _buttonBreakSequence;
        private Sequence _floaterSequence;

        private static PiggyBankView _loadedPrefab;
        
        private static readonly int PiggyFull = Animator.StringToHash("PiggyFull");
        private static readonly int PiggyIdle = Animator.StringToHash("PiggyIdle");
        private static readonly int PiggyBreak = Animator.StringToHash("Break");

        #endregion

        #region Properties

        private bool HasNewPiggyBankValue => PiggyBankSystem.GetLastSeenPiggyBankCoins() < PiggyBankConfig.MaxCoins;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            BreakButton.onClick.AddListener(OnBreakButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
            InfoButton.onClick.AddListener(OnInfoButtonPressed);
        }

        private void OnDisable()
        {
            BreakButton.onClick.RemoveListener(OnBreakButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            InfoButton.onClick.RemoveListener(OnInfoButtonPressed);
            
            _barAnimationSequence?.Kill();
            _buttonBreakSequence?.Kill();
            _floaterSequence?.Kill();
        }

        #endregion

        #region Public Functions

        public static PiggyBankView Create(IMainMenuView listener)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<PiggyBankView>("PiggyBankView");
            }
            var piggyBankView = Instantiate(_loadedPrefab);
            piggyBankView.Initialize(listener);
            
            return piggyBankView;
        }

        public void PiggyBankPurchaseSuccessful(IAPItem iAPItem)
        {
            StartCoroutine(PostPurchaseSuccess(iAPItem));
        }

        public void SetPurchaseOverlayActive(bool active)
        {
            PurchaseOverlay.SetActive(active);
        }

        #endregion

        #region Private Functions

        private void Initialize(IMainMenuView listener)
        {
            base.Init(listener);
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            SetupUI();
            SetupPiggyBankAnimation();
        }

        private void SetupUI()
        {
            SetupButton(PiggyBankSystem.IsPiggyBankFull && !HasNewPiggyBankValue);
            BarAnimation(HasNewPiggyBankValue);
            PiggyBankSystem.SetHasSeenPiggyBankValue();
        }

        private void SetupButton(bool isEnabled)
        {
            PriceText.text = $"{PiggyBankSystem.GetPriceText()}";
            
            TopImage.sprite = isEnabled ? EnabledTopSprite : DisabledTopSprite;
            BaseImage.color = isEnabled ? EnabledBaseColor : DisabledBaseColor;
            
            GoldenImageBaseObject.SetActive(isEnabled);
            BreakTextTransform.gameObject.SetActive(!isEnabled);
            PriceText.gameObject.SetActive(isEnabled);

            BreakButtonBehavior.SetCanPlayCTA(isEnabled);
        }

        private void SetupPiggyBankAnimation()
        {
            PiggyAnimator.Play(PiggyBankSystem.IsPiggyBankFull ? PiggyFull : PiggyIdle);
        }

        private void BarAnimation(bool hasNewPiggyBankValue)
        {
            MaxCoinsText.text = PiggyBankConfig.MaxCoins.ToString();
            var currentCoins = PiggyBankSystem.CurrentPiggyBankCoins;
            var lastSeenCoinValue = PiggyBankSystem.GetLastSeenPiggyBankCoins();
            
            var progress = currentCoins / (float)PiggyBankConfig.MaxCoins;
            BarFillImage.fillAmount = lastSeenCoinValue / (float)PiggyBankConfig.MaxCoins;
            
            _barAnimationSequence = DOTween.Sequence();
            _barAnimationSequence.Append(BarFillImage.DOFillAmount(progress, 1f)
                .OnUpdate(() =>
                {
                    CurrentCoinsText.text = Mathf.RoundToInt(BarFillImage.fillAmount * PiggyBankConfig.MaxCoins).ToString();
                }));

            _barAnimationSequence.OnComplete(() =>
            {
                if (hasNewPiggyBankValue && PiggyBankSystem.IsPiggyBankFull) BreakButtonTextAnimation();
            });
            
            _barAnimationSequence.Play();
        }
        
        private void BreakButtonTextAnimation()
        {
            _buttonBreakSequence?.Kill();
            _buttonBreakSequence = DOTween.Sequence();
            var buttonTransform = BreakButton.transform;

            _buttonBreakSequence.AppendCallback(() =>
            {
                SetupButton(true);
            });
            _buttonBreakSequence.Append(buttonTransform.DOScale(AnimationConfig.ScaleUpTarget, AnimationConfig.ScaleUpDuration)
                .SetEase(AnimationConfig.ScaleUpEase));
            _buttonBreakSequence.Append(buttonTransform.DOScale(1, AnimationConfig.ScaleDownDuration)
                .SetEase(AnimationConfig.ScaleDownEase));
            
            _buttonBreakSequence.Play();
        }

        private void FloaterAnimation()
        {
            _floaterSequence?.Kill();
            _floaterSequence = DOTween.Sequence();
            
            FloaterCanvasGroup.gameObject.SetActive(true);
            var floaterTransform = FloaterCanvasGroup.transform;
            var originalPosition = floaterTransform.localPosition;
            
            _floaterSequence.Append(FloaterCanvasGroup.DOFade(1, AnimationConfig.FloaterDuration)
                .SetEase(AnimationConfig.FloaterEase));
            _floaterSequence.Join(floaterTransform.DOLocalMoveY(AnimationConfig.FloaterVerticalMovement, AnimationConfig.FloaterDuration)
                .SetEase(AnimationConfig.FloaterEase));

            _floaterSequence.AppendInterval(AnimationConfig.FloaterDelay);
            
            _floaterSequence.Append(FloaterCanvasGroup.DOFade(0, AnimationConfig.FloaterDisappearDuration));
            
            _floaterSequence.OnComplete(() =>
            {
                FloaterCanvasGroup.gameObject.SetActive(false);
                floaterTransform.localPosition = originalPosition;
            });

            _floaterSequence.OnKill(() =>
            {
                FloaterCanvasGroup.gameObject.SetActive(false);
                FloaterCanvasGroup.alpha = 0;
                floaterTransform.localPosition = originalPosition;
            });
            
            _floaterSequence.Play();
        }

        #endregion

        #region IENumerators

        private IEnumerator PostPurchaseSuccess(IAPItem iAPItem)
        {
            SetPurchaseOverlayActive(false);
            CloseButton.interactable = false;
            InfoButton.interactable = false;
            PiggyAnimator.SetTrigger(PiggyBreak);
            yield return new WaitForSeconds(1.5f);
            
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
        
        #region Override Functions

        public override void Hide(bool resumeGameplay = true)
        {
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            GlobalView.SetButtonStatus(true);
            base.Hide(resumeGameplay);
        }

        #endregion

        #region Button Callbacks

        private void OnBreakButtonPressed()
        {
            if (PiggyBankSystem.IsPiggyBankFull) PiggyBankSystem.BuyPiggyBankIAP();
            else FloaterAnimation();
        }

        private void OnCloseButtonPressed()
        {
            Hide();
        }

        private void OnInfoButtonPressed()
        {
            PiggyBankInfoView.Create();
        }

        #endregion
    }
}