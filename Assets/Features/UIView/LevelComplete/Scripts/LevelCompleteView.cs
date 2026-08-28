using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Sounds;
using Mindstorm.Variables;
using Gameplay;
using LiveOps;
using PiggyBank;

namespace UI
{
    public class LevelCompleteView : UIView
    {
        [Header("UI Refs")] 
        [SerializeField] private Button NextButton;
        [SerializeField] private RVButton RvButton;
        [SerializeField] private TextMeshProUGUI LevelText;
        [SerializeField] private TextMeshProUGUI CoinRewardAmount;
        [SerializeField] private TextMeshProUGUI PiggyCoinRewardAmount;
        [SerializeField] private Animator ViewAnimator;
        [SerializeField] private Animator CrownAnimator;
        [SerializeField] private Animator PiggyAnimator;
        [SerializeField] private GameObject PiggyRewardObject;
        
        [Header("Next Mechanic Refs")]
        [SerializeField] private Image MechanicImage;
        [SerializeField] private TextMeshProUGUI MechanicProgressText;
        [SerializeField] private Slider MechanicProgressFill;
        [SerializeField] private Transform MechanicProgressContainer;
        [SerializeField] private CanvasGroup ProgressBarCanvasGroup;
        [SerializeField] private CanvasGroup NewMechanicCanvasGroup;
        
        [Header("Objects")]
        [SerializeField] private SoundSystem SoundSystem;
        [SerializeField] private LevelCompleteAnimationConfig AnimationConfig;
        [SerializeField] private DBInt Level;
        [SerializeField] private LevelCompleteConfig LevelCompleteConfig;
        [SerializeField] private PiggyBankSystem PiggyBankSystem;
        [SerializeField] private LiveOpsSystem LiveOpsSystem;
        
        #region Private Variables
        
        private Sequence _barFillSequence;
        private Sequence _mechanicUnlockSequence;
        
        private static LevelCompleteView _loadedPrefab;
        
        #endregion

        #region Monocalls

        private void OnEnable()
        {
            NextButton.onClick.AddListener(NextButtonPressed);
        }

        private void OnDisable()
        {
            NextButton.onClick.RemoveListener(NextButtonPressed);
            
            _barFillSequence?.Kill();
            _mechanicUnlockSequence?.Kill();
        }

        #endregion
        
        #region Public Functions
        
        public static LevelCompleteView Create(IGameLoop listener)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<LevelCompleteView>("LevelCompleteView");
            }
            
            var levelCompleteView = Instantiate(_loadedPrefab);
            levelCompleteView.Initialize(listener);

            return levelCompleteView;
        }
        
        #endregion
        
        #region Private Functions
        
        private void Initialize(IGameLoop listener)
        {
            base.Init(listener);
            RvButton.Init(RvSuccessfulCallback);
            SetUI();
            AnimateView();
        }

        private void SetUI()
        {
            CoinRewardAmount.text = "x" + LevelCompleteConfig.CoinRewardAmount;
            PiggyCoinRewardAmount.text = PiggyBankSystem.CanAddMoreToPiggyBank ? "x" + PiggyBankSystem.PiggyRewardCoins : "FULL";
            PiggyRewardObject.SetActive(LiveOpsSystem.CanShowPiggyBank);
        }

        private void AnimateView()
        {
            SoundSystem.PlayLevelCompleteSound();
            SoundSystem.PlayConfettiSound();
            LevelText.text = $"Level {Level.GetValue()}";
            
            ViewAnimator.Play("LevelComplete");
            CrownAnimator.Play("CrownLevelComplete");
            PiggyAnimator.enabled = true;
            var canAddMoreToPiggyBank = PiggyBankSystem.CanAddMoreToPiggyBank;
            DOVirtual.DelayedCall(2.55f, () =>
            {
                if (canAddMoreToPiggyBank) PiggyAnimator.Play("PiggyMM_CoinIn2");
                else PiggyAnimator.Play("PiggyMM_CoinOut");
            });
        }
        
        private void RvSuccessfulCallback()
        {
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            LevelCompleteConfig.RewardRvCoins(GoToMainMenu);
        }

        private void GoToMainMenu()
        {
            _listener?.LevelCompleteNextButton();
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            Hide();
        }
        
        #endregion

        #region Button Callbacks

        private void NextButtonPressed()
        {
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            LevelCompleteConfig.RewardCoins(GoToMainMenu);
        }

        #endregion
    }
}
