using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

using Core.Utils;
using Mindstorm.Store;
using Mindstorm.Variables;
using UI;

namespace BattlePass
{
    public class BattlePassCard : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Sprite CoinSprite;
        [SerializeField] private TextMeshProUGUI CheckPointText;
        [SerializeField] private GameObject StarState;
        [SerializeField] private GameObject Divider1;
        [SerializeField] private GameObject Divider2;
        [SerializeField] private RoundedFillBar FillBar;
        [SerializeField] private RectTransform FillBarParent;
        [SerializeField] private Button StepButton;

        [Header("Free Reward")]
        [SerializeField] private RectTransform FreeRewardParent;
        [SerializeField] private GameObject FreeRewardContainer;
        [SerializeField] private GameObject FreeBoosterRewardContainer;
        [SerializeField] private Image FreeRewardIcon;
        [SerializeField] private Image FreeRewardChestIcon;
        [SerializeField] private Image FreeBoosterRewardIcon;
        [SerializeField] private TextMeshProUGUI FreeRewardAmount;
        [SerializeField] private TextMeshProUGUI FreeBoosterRewardAmount;
        [SerializeField] private GameObject FreeRewardTickMark;
        [SerializeField] private GameObject FreeRewardClaimButton;
        [SerializeField] private Button FreeButton;

        [Header("Paid Reward")] 
        [SerializeField] private RectTransform IAPRewardParent;
        [SerializeField] private GameObject IAPRewardContainer;
        [SerializeField] private GameObject IAPBoosterRewardContainer;
        [SerializeField] private Image IAPRewardIcon;
        [SerializeField] private Image IAPRewardChestIcon;
        [SerializeField] private Image IAPBoosterRewardIcon;
        [SerializeField] private TextMeshProUGUI IAPRewardAmount;
        [SerializeField] private TextMeshProUGUI IAPBoosterRewardAmount;
        [SerializeField] private GameObject IAPRewardTickMark;
        [SerializeField] private GameObject IAPRewardClaimButton;
        [SerializeField] private GameObject LockedState;
        [SerializeField] private RectTransform LockRectTransform;
        [SerializeField] private Button PaidButton;
        
        [Header("Objects")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private BattlePassAnimationConfig AnimationConfig;
        
        [Header("Variables")]
        [SerializeField] private DBInt LastSceneCheckPointIndex;
        
        [Header("Theme")]
        [SerializeField] private Image CentreProgressBgImg;
        [SerializeField] private Image CentreProgressStepImg;
        [SerializeField] private Image LineImg;
        [SerializeField] private Image LineLightImg;
        [SerializeField] private Image FreeCardBgImg;
        [SerializeField] private Image FreeCardDropShadowImg;
        [SerializeField] private Image FreeCardNotchImg;
        [SerializeField] private Image FreeCardNotchShadowImg;
        [SerializeField] private Image FreeCardInnerImg;
        [SerializeField] private Image PaidCardBgGlowImg;
        
        private List<IAPReward> _freeRewards;
        private List<IAPReward> _paidRewards;
        private int _rewardIndex;
        private IBattlePassView _battlePassViewListener;
        
        #region Properties
        
        private List<BattlePassSystem.CheckPointReward> PendingRewardsList => BattlePassSystem.PendingRewards.List;
        private bool IsComplete => _rewardIndex < LastSceneCheckPointIndex.GetValue();
        private bool IsFreeRewardAvailable
        {
            get
            {
                var reward =
                    PendingRewardsList.FirstOrDefault(x => x.CheckPointIndex == _rewardIndex && x.HasFreeRewards);
                if (reward != null) return true;
                return false;
            }
        }
        private bool IsIAPRewardAvailable
        {
            get
            {
                var reward =
                    PendingRewardsList.FirstOrDefault(x => x.CheckPointIndex == _rewardIndex && x.HasPaidRewards);
                if (reward != null) return true;
                return false;
            }
        }
        
        #endregion
        
        #region Mono Methods
        
        private void OnEnable()
        {
            FreeButton.onClick.AddListener(OnFreeButtonPressed);
            PaidButton.onClick.AddListener(OnPaidButtonPressed);
            StepButton.onClick.AddListener(OnStepButtonPressed);
        }

        private void OnDisable()
        {
            FreeButton.onClick.RemoveListener(OnFreeButtonPressed);
            PaidButton.onClick.RemoveListener(OnPaidButtonPressed);
            StepButton.onClick.RemoveListener(OnStepButtonPressed);
        }
        
        #endregion

        #region Public Methods
        
        public void Init(List<IAPReward> freeRewards, List<IAPReward> paidRewards, int rewardIndex,IBattlePassView listener)
        {
            _rewardIndex = rewardIndex;
            _freeRewards = freeRewards;
            _paidRewards = paidRewards;
            _battlePassViewListener = listener;
            
            SetupCardUI();
        }

        public void SetupCardUI(bool canAnimate = false)
        {
            if (_rewardIndex < 1)
            {
                StarState.SetActive(true);
                CheckPointText.gameObject.SetActive(false);
            }
            
            if (IsComplete)
            {
                CheckPointText.text = $"{_rewardIndex}";
                SetFreeRewardState(canAnimate);
                SetIAPRewardState(canAnimate);
            }
            else
            {
                CheckPointText.text = $"{_rewardIndex}";
            }
            
            SetupFreeReward();
            SetupIAPReward();
            SetFillBar();
            ApplyTheme();
        }

        public void SetFreeRewardState(bool canAnimate)
        {
            if (IsFreeRewardAvailable)
            {
                if (canAnimate)
                {
                    FreeRewardClaimButton.transform.localScale = Vector3.zero;
                    FreeRewardClaimButton.gameObject.SetActive(true);
                    FreeRewardClaimButton.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
                }
                FreeRewardClaimButton.SetActive(true);
                FreeRewardTickMark.SetActive(false);
            }
            else
            {
                FreeRewardTickMark.SetActive(true);
                FreeRewardClaimButton.SetActive(false);
            }
        }

        public void SetIAPRewardState(bool canAnimate)
        {
            SetupIAPReward();
            if (!BattlePassSystem.HasPremiumPass) return;
            if (IsIAPRewardAvailable)
            {
                if (canAnimate)
                {
                    IAPRewardClaimButton.transform.localScale = Vector3.zero;
                    IAPRewardClaimButton.gameObject.SetActive(true);
                    IAPRewardClaimButton.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack);
                }
                IAPRewardClaimButton.SetActive(true);
                IAPRewardTickMark.SetActive(false);
            }
            else 
            {
                IAPRewardTickMark.SetActive(true);
                IAPRewardClaimButton.SetActive(false);
            }
        }
        
        public void UpdateCard()
        {
            AnimateFillBar();
            DOVirtual.DelayedCall(.3f, () => SetupCardUI(true));
        }

        public Tween TweenUpdateCard(float duration)
        {
            return FillBar.TweenAnimateFillAmount(1, duration).OnComplete(() => SetupCardUI(true));
        }
        
        public void TurnOnDivider()
        {
            Divider1.transform.localScale = Vector3.one;
            Divider2.transform.localScale = Vector3.one;
        }
        public void AnimateDivider(float value)
        {
            Feedbacks.Instance.BattlePassDivider.PlayFeedbacks();
            Divider1.transform.DOScaleX(value, 0.5f);
            Divider2.transform.DOScaleX(value, 0.5f);
        }
        
        #endregion
        
        #region Private Methods

        private void SetupFreeReward()
        {
            if (_freeRewards.Count > 1)
            {
                FreeRewardChestIcon.gameObject.SetActive(true);
                FreeBoosterRewardIcon.gameObject.SetActive(false);
                FreeBoosterRewardAmount.gameObject.SetActive(false);
                return;
            }
            
            var currentReward = _freeRewards[0];
            bool isCoinReward = IsCoinReward(currentReward.RewardType);
            bool isTimeBasedReward = currentReward.RewardType.IsTimeBasedReward;
            bool isBooster = !isCoinReward && !isTimeBasedReward;
            
            if (isBooster)
            {
                FreeRewardContainer.SetActive(false);
                FreeBoosterRewardContainer.SetActive(true);
                FreeBoosterRewardIcon.sprite = currentReward.RewardType.GetIcon;
                FreeBoosterRewardAmount.text = $"x{currentReward.RewardAmount}";
                return;
            }
            
            FreeRewardIcon.sprite = currentReward.RewardType.GetIcon;
            FreeRewardAmount.text = $"x{currentReward.RewardAmount}";
            FreeRewardAmount.gameObject.SetActive(true);

            if (isCoinReward) 
                FreeRewardIcon.sprite = CoinSprite;
            if (isTimeBasedReward)
                FreeRewardAmount.text =
                    $"{CustomUtilities.TimeFromSecondsSingleLetter(currentReward.RewardAmount)}";
        }
        
        private void SetupIAPReward()
        {
            LockedState.SetActive(!BattlePassSystem.HasPremiumPass);
            
            if (_paidRewards.Count > 1)
            {
                IAPRewardChestIcon.gameObject.SetActive(true);
                IAPBoosterRewardIcon.gameObject.SetActive(false);
                IAPBoosterRewardAmount.gameObject.SetActive(false);
                return;
            }
            
            IAPRewardContainer.SetActive(true);
            var currentReward = _paidRewards[0];
            bool isCoinReward = IsCoinReward(currentReward.RewardType);
            bool isTimeBasedReward = currentReward.RewardType.IsTimeBasedReward;
            bool isBooster = !isCoinReward && !isTimeBasedReward;
            
            if (isBooster)
            {
                IAPRewardContainer.SetActive(false);
                IAPBoosterRewardContainer.SetActive(true);
                IAPBoosterRewardIcon.sprite = _paidRewards[0].RewardType.GetIcon;
                IAPBoosterRewardAmount.text = $"x{_paidRewards[0].RewardAmount}";
                return;
            }

            IAPRewardIcon.sprite = _paidRewards[0].RewardType.GetIcon;
            IAPRewardAmount.text = $"x{_paidRewards[0].RewardAmount}";
            IAPRewardAmount.gameObject.SetActive(true);
            
            if (isCoinReward) 
                IAPRewardIcon.sprite = CoinSprite;
            if (isTimeBasedReward) 
                IAPRewardAmount.text = $"{CustomUtilities.TimeFromSecondsSingleLetter(_paidRewards[0].RewardAmount)}";
        }

        private void ApplyTheme()
        {
            var theme = BattlePassSystem.GetTheme();
            var themeData = theme.ThemeData;
            
            CentreProgressBgImg.color = themeData.CentreProgressBgColor;
            CentreProgressStepImg.color = themeData.CentreProgressStepColor;
            CentreProgressBgImg.color = themeData.CentreProgressBgColor;
            LineImg.color = themeData.TierLineColor;
            LineLightImg.color = themeData.TierLineLightColor;
            
            FreeCardBgImg.color = themeData.CardBgColor;
            FreeCardDropShadowImg.color = themeData.CardDropShadowColor;
            FreeCardNotchImg.color = themeData.CardNotchColor;
            FreeCardNotchShadowImg.color = themeData.CardNotchShadowColor;
            FreeCardInnerImg.color = themeData.CardInnerColor;
            PaidCardBgGlowImg.color = themeData.CardBgGlowColor;
        }

        private void SetFillBar()
        {
            if (IsComplete)
            {
                FillBar.SetFillAmount(1);
            }
            else
            {
                FillBar.SetFillAmount(0);
            }
        }

        private void AnimateFillBar()
        {
            FillBar.AnimateFillAmount(1, .3f);
        }

        private void OpenFreeRewardSpeechBubble()
        {
            _battlePassViewListener?.OpenInfoSpeechBubble(FreeRewardParent,
                BattlePassInfoPopup.BattlePassBubbleTypes.FreeRewardBubble, IsComplete, IsFreeRewardAvailable,
                _freeRewards);
        }

        private void OpenIAPRewardSpeechBubble()
        {
            if (!BattlePassSystem.HasPremiumPass) 
            {
                Feedbacks.Instance.PadlockShake.PlayFeedbacks();
                LockRectTransform
                    .DOShakeRotation(AnimationConfig.ShakeDuration, AnimationConfig.ShakeStrenght,
                        AnimationConfig.ShakeVibrato).SetEase(AnimationConfig.ShakeEase).OnComplete(
                        () =>
                        {
                            LockRectTransform.transform.localEulerAngles = Vector3.zero;
                        });
            }

            _battlePassViewListener?.OpenInfoSpeechBubble(IAPRewardParent,
                BattlePassInfoPopup.BattlePassBubbleTypes.IAPRewardBubble, IsComplete, IsIAPRewardAvailable,
                _paidRewards);
        }
        
        private bool IsCoinReward(IAPRewardType rewardType)
        {
            return rewardType.name.ToLower().Contains("coin");
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnFreeButtonPressed()
        {
            Haptics.HapticsSystem.PlayLightHaptic();
            
            if (!IsFreeRewardAvailable)
            {
                OpenFreeRewardSpeechBubble();
                return;
            }

            bool result = _battlePassViewListener.FreeRewardClaimed(FreeRewardParent, _rewardIndex);

            if (result)
            {
                Feedbacks.Instance.ButtonClick.PlayFeedbacks();
                
                FreeRewardTickMark.transform.localScale = Vector3.zero;
                SetupCardUI();
                FreeRewardTickMark.transform.DOScale(1, .5f).SetEase(Ease.OutBack);
            }
        }
        
        private void OnPaidButtonPressed()
        {
            Haptics.HapticsSystem.PlayLightHaptic();
            
            if (!IsIAPRewardAvailable || !BattlePassSystem.HasPremiumPass)
            {
                OpenIAPRewardSpeechBubble();
                return;
            }

            bool result = _battlePassViewListener.PaidRewardClaimed(IAPRewardParent, _rewardIndex);

            if (result)
            {
                Feedbacks.Instance.ButtonClick.PlayFeedbacks();
                
                IAPRewardTickMark.transform.localScale = Vector3.zero;
                SetupCardUI();
                IAPRewardTickMark.transform.DOScale(1, .5f).SetEase(Ease.OutBack);
            }
        }

        private void OnStepButtonPressed()
        {
            Haptics.HapticsSystem.PlayLightHaptic();
            
            _battlePassViewListener?.OpenInfoSpeechBubble(FillBarParent, BattlePassInfoPopup.BattlePassBubbleTypes.FillBarBubble, IsComplete);
        }
        
        #endregion
    }
}