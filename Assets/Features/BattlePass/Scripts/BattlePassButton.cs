using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Analytics;
using TMPro;
using UnityEngine;

using Core.Utils;
using DG.Tweening;
using Features.ServerTime;
using UI;
using UnityEngine.UI;
using LiveOps;
using Utilities;

namespace BattlePass
{
    public class BattlePassButton : GameEventButtonBase
    {
        [SerializeField] private BattlePassSystem BattlePassSystem;
        
        [SerializeField] private GameObject NotificationBadge;
        [SerializeField] private GameObject BottomBarNormalState;
        [SerializeField] private GameObject BottomBarCollectState;
        [SerializeField] private RectTransform ArtContainerRect;
        
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private TextMeshProUGUI NotificationText;
        [SerializeField] private TextMeshProUGUI HeadingText;
        [SerializeField] private Image FillImage;
        [SerializeField] private TextMeshProUGUI FloaterText;
        
        [SerializeField] private GameEventButtonAnimation ButtonAnimation;
        
        private Sequence _openButtonSequence;
        private BattlePassButtonTheme _artObject;
        private BattlePassThemesConfig.BattlePassTheme _appliedTheme;

        private List<BattlePassSystem.CheckPointReward> PendingRewardsList => BattlePassSystem.PendingRewards.List;
        private int FreePendingRewardsCount => PendingRewardsList.Count(x => x.HasFreeRewards);
        private int PaidPendingRewardsCount => PendingRewardsList.Count(x => x.HasPaidRewards);
        private int KeyCount => BattlePassSystem.KeysCountForCheckPoint.GetValue();
        private int BonusBankKeyCount => BattlePassSystem.KeysCountForBonusBank.GetValue();

        private bool IsBonusBankAvailable => BattlePassSystem.HasPremiumPass && BattlePassSystem.HasCompletedAllStages;

        private int BonusBankCheckPoint
        {
            get
            {
                return BattlePassSystem.BonusBankPendingReward / BattlePassSystem.BattlePassRemoteConfig.BonusBankRewardPerStep;
            }
        }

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

        private void Awake()
        {
            BattlePassSystem.BattlePassButton = this;
        }

        protected override void SetupButton()
        {
            base.SetupButton();

            _unlockLevel = BattlePassSystem.UnlockLevel;

            if (BattlePassSystem.CanShowAsLocked)
            {
                SetupLockedState(true);
            }
            else if (BattlePassSystem.CanShowUnlockAnimation)
            {
                SetupLockedState(false);
            }
            else
            {
                SetButtonState(BattlePassSystem.CanShowMainMenuBtn());
                SetupUI();
                
                var theme = BattlePassSystem.GetTheme();
                HeadingText.text = theme.Name;

                if (_artObject != null)
                {
                    Animator = _artObject.Animator;
                }
            }
        }

        protected override void HandleEnable()
        {
            base.HandleEnable();
            //LanguageUpdatedEvent.Handler += UpdateLockedText;
        }

        protected override void HandleDisable()
        {
            base.HandleDisable();
            _openButtonSequence?.Kill();
            //LanguageUpdatedEvent.Handler -= UpdateLockedText;
        }

        public override string GetFeatureName()
        {
            if (_appliedTheme == null)
            {
                return base.GetFeatureName();
            }
            
            return _appliedTheme.Name;
        }

        private void Update()
        {
            if (!_isLocked && !HasPendingRewards && Time.frameCount % 10 == 0)
            {
                UpdateTime();
            }
        }

        protected override void SetupLockedState(bool canClick)
        {
            SetupTheme();
            if (_artObject != null)
            {
                TargetImages.AddRange(_artObject.ThemeImages);
                LockedObjectsToDisable.AddRange(_artObject.LockedObjectsToDisable);
                Animator = _artObject.Animator;
                
                if (_artObject.Particles != null)
                {
                    _artObject.Particles.ForEach(x => x.gameObject.SetActive(false));
                }
            }
            
            base.SetupLockedState(canClick);
            UpdateLockedText();
            SetButtonState(true);
        }

        private void UpdateLockedText()
        {
            if (_isLocked)
            {
                TimerText.fontStyle = FontStyles.Normal;
                TimerText.text = $"Lv {BattlePassSystem.UnlockLevel}";
            }
        }

        private void UpdateTime()
        {
            int remainingTime = BattlePassSystem.GetRemainingTime();
            SetButtonState(BattlePassSystem.CanShowMainMenuBtn());
            if (remainingTime > 0)
            {
                TimerText.text = CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime);
            }
            else
            {
                TimerText.text = "Finished";
            }
        }

        public void Init(bool isLevelComplete)
        {
            if (_isLocked)
            {
                return;
            }

            SetupUI(!isLevelComplete);
            if (IsBonusBankAvailable)
            {
                SetFillBarForBonusBank(isLevelComplete);
            }
            else
            {
                SetFillBarForAnimation(isLevelComplete);
            }
        }

        private void SetupUI(bool canSetFillBar = false)
        {
            SetupTheme();

            try
            {
                if (canSetFillBar && IsBonusBankAvailable) FillImage.fillAmount = (float)(BonusBankKeyCount) / BonusBankKeysPerStep;
                else if (canSetFillBar) FillImage.fillAmount = (float)(KeyCount) / CurrentCheckPoint.KeysCount;
                SetButtonState(BattlePassSystem.CanShowMainMenuBtn());
                BottomBarCollectState.SetActive(HasPendingRewards);
                NotificationBadge.SetActive(HasPendingRewards);
                BottomBarNormalState.SetActive(!HasPendingRewards);

                NotificationText.text = $"{PendingRewardsCount}";
                if (HasPendingRewards)
                {
                    PlayCollectCTA();
                }
                else
                {
                    _openButtonSequence?.Kill();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[ERR][BattlePassButton] {e.Message} | Stack trace: {e.StackTrace}");
            }
        }
        
        private void SetupTheme()
        {
            var currentTheme = BattlePassSystem.GetTheme(); //GetLockedIconTheme();
            if (currentTheme == null)
            {
                return;
            }

            if (_artObject == null || _appliedTheme != currentTheme)
            {
                _appliedTheme = currentTheme;
                _theme = _appliedTheme.Theme;

                if (_artObject != null)
                {
                    Destroy(_artObject.gameObject);
                }
                
                var artPrefab = _appliedTheme.ThemeData.MMButtonPrefab;
                // if (artPrefab != null)
                //     _artObject = Instantiate(artPrefab, ArtContainerRect);
            }
        }

        private void PlayCollectCTA()
        {
            _openButtonSequence?.Kill();
            _openButtonSequence = DOTween.Sequence();
            _openButtonSequence.Append(BottomBarCollectState.transform.DOScale(.9f, .3f));
            _openButtonSequence.Append(BottomBarCollectState.transform.DOScale(1.05f, .1f));
            _openButtonSequence.Append(BottomBarCollectState.transform.DOScale(.95f, .1f));
            _openButtonSequence.Append(BottomBarCollectState.transform.DOScale(1f, .05f));
            _openButtonSequence.AppendInterval(2f);
            _openButtonSequence.SetLoops(-1);

            _openButtonSequence.Play();
        }

        public void OnViewClosed()
        {
            SetupUI();
            if (IsBonusBankAvailable && BonusBankKeyCount - 1 < 0 && BonusBankCheckPoint > 0)
            {
                FillImage.fillAmount = (float)0 / BonusBankKeysPerStep;
                return;
            }
            if (KeyCount - 1 < 0 && BattlePassSystem.CheckPointIndex > 0)
            {
                FillImage.fillAmount = (float)0 / CurrentCheckPoint.KeysCount;
            }
        }

        private void SetFillBarForAnimation(bool isLevelComplete)
        { 
            if (!isLevelComplete)return;
            if ((KeyCount - 1) < 0 && BattlePassSystem.CheckPointIndex > 0)
            {
                BattlePassSystem.BattlePassCheckPoint checkPoint =
                    BattlePassSystem.GetCheckPoint(BattlePassSystem.CheckPointIndex - 1);
                FillImage.fillAmount = (float)(checkPoint.KeysCount - 1) / checkPoint.KeysCount;
            }
            else
            {
                FillImage.fillAmount = (float)(KeyCount-1) / CurrentCheckPoint.KeysCount;
            }
        }

        private void SetFillBarForBonusBank(bool isLevelComplete)
        {
            if (!isLevelComplete)return;
            if ((BonusBankKeyCount - 1) < 0 && BonusBankCheckPoint > 0)
            {
                FillImage.fillAmount = (float)(BonusBankKeysPerStep - 1) / BonusBankKeysPerStep;
            }
            else
            {
                FillImage.fillAmount = (float)(BonusBankKeyCount-1) / BonusBankKeysPerStep;
            }
        }
        
        public void FloaterAnimation(bool isLevelComplete)
        {
            if (FloaterText == null || BattlePassSystem.MainMenuListener == null) return;

            if (isLevelComplete && gameObject.activeInHierarchy)
            {
                //StartCoroutine(ButtonAnimation.PlayRewardAnimation(GameEventType.BattlePass));

                DOVirtual.DelayedCall(.8f, () =>
                {
                    if (IsBonusBankAvailable)
                    {
                        AnimateBonusBankFillBar();
                    }
                    else
                    {
                        AnimateFillBar();
                    }
                });
            }
        }

        public void AnimateFillBar()
        { 
            if (KeyCount - 1 < 0 && BattlePassSystem.CheckPointIndex > 0)
            {
                BattlePassSystem.BattlePassCheckPoint checkPoint =
                    BattlePassSystem.GetCheckPoint(BattlePassSystem.CheckPointIndex - 1);
                FillImage.DOFillAmount((float)(checkPoint.KeysCount) / checkPoint.KeysCount,0.5f);
            }
            else
            { 
                FillImage.DOFillAmount((float)(KeyCount) / CurrentCheckPoint.KeysCount,0.5f);
            }
        }
        
        public void AnimateBonusBankFillBar()
        { 
            if (BonusBankKeyCount - 1 < 0 && BonusBankCheckPoint > 0)
            {
                FillImage.DOFillAmount((float)(BonusBankKeysPerStep) / BonusBankKeysPerStep,0.5f);
            }
            else
            { 
                FillImage.DOFillAmount((float)(BonusBankKeyCount) / BonusBankKeysPerStep,0.5f);
            }
        }

        private void SetButtonState(bool state)
        {
            try
            {
                gameObject.SetActive(state && GlobalTime.IsValidSessionTime);
            }
            catch (Exception e)
            {
                if(gameObject!=null)
                    gameObject.SetActive(false);
            }
            
        }

        public void OnClick()
        {
            if (!_canClick)
            {
                return;
            }
            
            Haptics.HapticsSystem.PlaySelectionHaptic();
            
            string uiName = _isLocked ? "battle_pass_locked_mm_icon" : "battle_pass_mm_icon";
            //AnalyticsButtonClickLogger.LogButtonClickEvent(uiName, UIView.UIViewAction.button_press.ToString(), "main_menu", "button", null);

            if (_isLocked)
            {
                OnLockedItemClick();
            }
            else
            {
                Feedbacks.Instance.ButtonClick.PlayFeedbacks();
                StartCoroutine(BattlePassSystem.MainMenuEventBtn());
            }
        }
    }
}