using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

using Core.Utils;
using MainMenu;
using Mindstorm.Variables;
using UI;

namespace BattlePass
{
    public class BattlePassMMButton : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private RectTransform ArtContainer;
        [SerializeField] private GameObject NotificationBadge;
        [SerializeField] private GameObject LockedState;
        [SerializeField] private GameObject UnlockedState;
        [SerializeField] private GameObject ClaimState;
        [SerializeField] private GameObject TimerState;
        [SerializeField] private TextMeshProUGUI LockedText;
        [SerializeField] private TextMeshProUGUI ButtonText;
        [SerializeField] private TextMeshProUGUI NotificationText;
        [SerializeField] private Image LockedImage;
        [SerializeField] private Image FillImage;
        [SerializeField] private Button MMButton;
        [SerializeField] private Button LockedButton;
        
        [Header("Objects")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private BattlePassThemesConfig ThemesConfig;
        
        [Header("Variables")] 
        [SerializeField] private DBBool IsLevelComplete;

        #region Private Variables

        private Animator _animator;
        private IMainMenuView _listener;
        private Coroutine _timerCoroutine;
        private GameObject _art;
        
        private static readonly int CollectAnimation = Animator.StringToHash("Collecting");

        #endregion
        
        #region Properties

        private bool IsLocked => !BattlePassSystem.IsEventAvailable || !BattlePassSystem.IsEventActive;
        private List<BattlePassSystem.CheckPointReward> PendingRewardsList => BattlePassSystem.PendingRewards.List;
        private int FreePendingRewardsCount => PendingRewardsList.Count(x => x.HasFreeRewards);
        private int PaidPendingRewardsCount => PendingRewardsList.Count(x => x.HasPaidRewards);
        private int KeyCount => BattlePassSystem.KeysCountForCheckPoint.GetValue();
        private int BonusBankKeyCount => BattlePassSystem.KeysCountForBonusBank.GetValue();
        private bool IsBonusBankAvailable => BattlePassSystem.HasPremiumPass && BattlePassSystem.HasCompletedAllStages;
        private int BonusBankCheckPoint => BattlePassSystem.BonusBankPendingReward / BattlePassSystem.BattlePassRemoteConfig.BonusBankRewardPerStep;
        private int BonusBankKeysPerStep => BattlePassSystem.BattlePassRemoteConfig.BonusBankKeysPerStep;
        private int LastSeenKeyCount => BattlePassSystem.LastSeenCheckPointIndex.GetValue();
        private BattlePassSystem.BattlePassCheckPoint CurrentCheckPoint => BattlePassSystem.CurrentCheckPoint;
        private bool HasPendingRewards => PendingRewardsCount > 0;
        private int PendingRewardsCount
        {
            get
            {
                int pendingRewards = 0;
                if (BattlePassSystem.HasPremiumPass)
                {
                    pendingRewards += PaidPendingRewardsCount;
                }

                pendingRewards += FreePendingRewardsCount;
                return pendingRewards;
            }
        }
        
        #endregion
        
        #region Mono Methods

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(1f);
        }

        private void OnEnable()
        {
            MMButton.onClick.AddListener(OnMMButtonPressed);
            LockedButton.onClick.AddListener(OnLockedButtonPressed);
        }

        private void OnDisable()
        {
            MMButton.onClick.RemoveListener(OnMMButtonPressed);
            LockedButton.onClick.RemoveListener(OnLockedButtonPressed);
            StopTimerCoroutine();
        }
        
        #endregion
        
        #region Public Methods

        public void Init(IMainMenuView listener)
        {
            _listener = listener;
            
            UpdateButtonState(false);
        }

        public void UpdateButtonState(bool animate)
        {
            if (!BattlePassSystem.CanShowMainMenuBtn() && !BattlePassSystem.CanShowAsLocked)
            {
                gameObject.SetActive(false);
                return;
            }
            
            gameObject.SetActive(true);
            
            SetupUI();

            if (IsLocked) return;
            
            if (animate)
                SetupButtonAnimation();
        }
        
        #endregion
        
        #region Private Methods

        private void SetupUI()
        {
            if (IsLocked)
            {
                UnlockedState.gameObject.SetActive(false);
                LockedState.gameObject.SetActive(true);
                LockedText.text = $"Level {BattlePassSystem.UnlockLevel}";
                SetupTheme();
                return;
            }
            
            var hasPendingRewards = HasPendingRewards;
            
            ClaimState.SetActive(hasPendingRewards);
            TimerState.SetActive(!hasPendingRewards);
            NotificationBadge.SetActive(hasPendingRewards);
            
            NotificationText.text = $"{PendingRewardsCount}";
            
            if (IsBonusBankAvailable)
            {
                FillImage.fillAmount = (float)(BonusBankKeyCount) / BonusBankKeysPerStep;
            }
            else
            {
                FillImage.fillAmount = (float)(KeyCount) / CurrentCheckPoint.KeysCount;
            }
            
            StopTimerCoroutine();
            if (!hasPendingRewards)
            {
                _timerCoroutine = StartCoroutine(TimerCoroutine());
            }
            
            SetupTheme();
        }

        private void SetupTheme()
        {
            var theme = BattlePassSystem.GetTheme();
            
            if (_art == null)
            {
                _art = Instantiate(theme.ThemeData.MMButtonPrefab, ArtContainer);
                _animator = _art.GetComponent<Animator>();
            }

            if (IsLocked)
            {
                ThemesConfig.EventStarted();
                LockedImage.sprite = theme.ThemeData.MMButtonLockedSprite;
                LockedImage.SetNativeSize();
            }
        }

        private void SetupButtonAnimation()
        {
            _animator.enabled = true;
            
            if (IsLevelComplete)
            {
                _animator.SetTrigger(CollectAnimation);
                Feedbacks.Instance.CollectibleSpawn.PlayFeedbacks();
                DOVirtual.DelayedCall(1.2f, () => Feedbacks.Instance.CollectibleToIcon.PlayFeedbacks());
            }
        }
        
        private IEnumerator TimerCoroutine()
        {
            var wait = new WaitForSeconds(1);
            var remainingTime = BattlePassSystem.GetRemainingTime();
            while (remainingTime > 0)
            {
                ButtonText.text = $"{CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime)}";
                yield return wait;
                remainingTime = BattlePassSystem.GetRemainingTime();
            }
            ButtonText.text = $"Finished";
        }
        
        private void StopTimerCoroutine()
        {
            if (_timerCoroutine != null)
            {
                StopCoroutine(_timerCoroutine);
                _timerCoroutine = null;
            }
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnMMButtonPressed()
        {
            StartCoroutine(BattlePassSystem.MainMenuEventBtn());
        }

        private void OnLockedButtonPressed()
        {
            GenericFloaterView.Create($"Unlocks at Level {BattlePassSystem.UnlockLevel}");
        }
        
        #endregion
    }
}