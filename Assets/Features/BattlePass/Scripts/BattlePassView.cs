using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

using UI;
using Core.Utils;
using Mindstorm.Store;
using Mindstorm.Variables;
using Monetization;
using Rewards;

namespace BattlePass
{
    public class BattlePassView : UIView, IBattlePassView
    {
        public BattlePassSystem BattlePassSystem;

        [SerializeField] private List<BattlePassCard> BattlePassCards;
        [SerializeField] private BattlePassAnimation BattlePassAnimation;
        [SerializeField] private RectTransform BonusBankSpeechRect;
        [SerializeField] private RectTransform ViewportRect;
        [SerializeField] private RectTransform ScrollRectTransform;
        [SerializeField] private RectTransform ActivateButtonRect;
        [SerializeField] private BattlePassAnimationConfig AnimationConfig;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;
        
        [Header("Images")]
        [SerializeField] private RoundedFillBar TopFillBar;
        [SerializeField] private Image FillBarCollectionIcon;

        [Header("Buttons")]
        [SerializeField] private Button InfoButton;
        [SerializeField] private Button ItemProgressButton;
        [SerializeField] private Button ActivateButton;
        [SerializeField] private Button CloseButton;

        [Header("Texts")]
        [SerializeField] private TextMeshProUGUI FillBarText;
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private TextMeshProUGUI FillBarLevelText;

        [Header("Game Objects")]
        [SerializeField] private BattlePassInfoView InfoView;
        [SerializeField] private BattlePassViewBonusBank BonusBank;
        [SerializeField] private BattlePassInfoPopup InfoSpeechBubble;
        [SerializeField] private BattlePassFTUE FTUE;
        [SerializeField] private GameObject EconomyCollectionParticles;
        [SerializeField] private GameObject ParticlesContainer;
        [SerializeField] private GameObject ActivatedButton;
            
        [Header("Variables")]
        [SerializeField] private DBInt LastSeenCheckPointIndex;
        [SerializeField] private DBInt LastSeenCheckPointKeyCount;
        
        [Header("Theme")]
        [SerializeField] private RectTransform MainArtContainerRect;
        [SerializeField] private TextMeshProUGUI TitleText;
        [SerializeField] private Image BgImg;
        [SerializeField] private Image LineImg;
        [SerializeField] private Image LineLightImg;
        [SerializeField] private Image HeaderBgImg;
        [SerializeField] private Image HeaderDarkLineImg;
        [SerializeField] private Image HeaderBottomDarkLineImg;
        [SerializeField] private Image HeaderTopDarkLineImg;
        [SerializeField] private Image GoldenPassBgGlowImg;
        [SerializeField] private Image TimerBgImg;
        [SerializeField] private Image TimerBg2Img;
        [SerializeField] private Image TimerClockImg;
        [SerializeField] private Image CollectableProgressBgImg;
        [SerializeField] private Image StepBgImg;
        [SerializeField] private Image CollectableImg;
        [SerializeField] private Image BGPatternImg;

        private bool _canShowFTUE = false;
        private bool _canClaim = true;
        private Sequence _buttonCTATween;
        private Coroutine _passActivationCoroutine;
        
        private static readonly string BATTLE_PASS_ACTIVATE_BUTTON_PLACEMENT = "battle_pass_view_activate";
        
        #region Properties
        
        private List<BattlePassSystem.CheckPointReward> PendingRewardsList => BattlePassSystem.PendingRewards.List;
        private int KeysCount => BattlePassSystem.KeysCount;
        private int KeysCountForCheckPoint => BattlePassSystem.KeysCountForCheckPoint;
        private int RemainingTime => BattlePassSystem.GetRemainingTime();
        private BattlePassSystem.BattlePassCheckPoint CurrentCheckPoint => BattlePassSystem.CurrentCheckPoint;
        private int CheckPointsCount => BattlePassSystem.CheckPointsCount;
        private int CheckPointIndex => Mathf.Clamp(BattlePassSystem.CheckPointIndex, 0, CheckPointsCount - 1);
        private bool CanShowBattlePassFTUE
        {
            get => BattlePassSystem.CanShowBattlePassFTUE;
            set => BattlePassSystem.CanShowBattlePassFTUE.SetValue(value);
        }
        
        #endregion

        #region Mono Methods
        
        private void OnEnable()
        {
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
            InfoButton.onClick.AddListener(OnInfoButtonPressed);
            ItemProgressButton.onClick.AddListener(OnItemProgressButtonPressed);
            ActivateButton.onClick.AddListener(OnActivateButtonPressed);
        }

        private void OnDisable()
        {
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            InfoButton.onClick.RemoveListener(OnInfoButtonPressed);
            ItemProgressButton.onClick.RemoveListener(OnItemProgressButtonPressed);
            ActivateButton.onClick.RemoveListener(OnActivateButtonPressed);
        }
        
        private void Update()
        {
            if (TimerText != null && Time.frameCount % 10 == 0)
            {
                UpdateTime();
            }
        }
        
        #endregion

        #region Public Methods
        
        public void Initialize()
        {
            Init();
        }
        
        public void PostActivatePremiumPass()
        {
            if (_passActivationCoroutine != null)
            {
                return;
            }
            
            _buttonCTATween.Kill();
            ActivateButtonRect.gameObject.SetActive(false);
            ActivatedButton.SetActive(true);
            _passActivationCoroutine = StartCoroutine(AnimationOnIAPPurchase());
        }

        public override void Close(bool resumeGameplay = true)
        {
            BattlePassSystem.ViewClosed();
            base.Close(resumeGameplay);
        }

        public void ScrollValueChanged(Vector2 value)
        {
            Vector3 topViewportPosition = ScrollRectTransform.TransformPoint(new Vector3(0, 1300, 0));
            Vector3 bottomViewportPosition = ScrollRectTransform.TransformPoint(new Vector3(0, -1500, 0));
            
            foreach (BattlePassCard card in BattlePassCards)
            {
                Vector3 elementViewportPosition = card.transform.position;
                card.gameObject.SetActive(elementViewportPosition.y <= topViewportPosition.y &&
                                          elementViewportPosition.y >= bottomViewportPosition.y);
            }
        }
        
        #endregion
        
        #region Protected / Private Methods

        protected override void Init()
        {
            base.Init();
            _passActivationCoroutine = null;
            
            SetupUI();
            SetFillBar();

            if (BattlePassSystem.HasCompletedAllStages && LastSeenCheckPointIndex >= CheckPointIndex)
            {
                BattlePassAnimation.SetScrollPosition(0);

                TopFillBar.SetFillAmount(CurrentCheckPoint.KeysCount / (float)CurrentCheckPoint.KeysCount);
                FillBarText.text = $"{CurrentCheckPoint.KeysCount}/{CurrentCheckPoint.KeysCount}";
                FillBarLevelText.text = $"{LastSeenCheckPointIndex.GetValue()-1}";
            }
            else
            {
                if (LastSeenCheckPointIndex > 0 && LastSeenCheckPointIndex < BattlePassCards.Count)
                   BattlePassCards[LastSeenCheckPointIndex].TurnOnDivider();
                BattlePassAnimation.SetScrollPosition(LastSeenCheckPointIndex > 2
                    ? LastSeenCheckPointIndex - 2
                    : 0, CheckPointsCount);
            }
            
            gameObject.SetActive(true);
            InfoView.Init();
            BonusBank.Init(this);
            FTUE.Init(this);
            StartCoroutine(AnimateView());
        }

        private void SetupUI()
        {
            for (int i = 0; i < CheckPointsCount; i++)
            {
                BattlePassCards[i].gameObject.SetActive(true);

                var checkPoint = GetCheckpoint(i);
                var freeRewards = BattlePassSystem.GetIAPRewards(checkPoint.FreeRewardsList);
                var paidRewards = BattlePassSystem.GetIAPRewards(checkPoint.PaidRewardsList);
                
                BattlePassCards[i].Init(freeRewards, paidRewards, i, this);
            }
            ActivateButtonRect.gameObject.SetActive(!BattlePassSystem.HasPremiumPass);
            ActivatedButton.SetActive(BattlePassSystem.HasPremiumPass);
            
            ApplyTheme();

            if (!BattlePassSystem.HasPremiumPass)
            {
                PlayCTAAnimation();
            }
            
            UpdateTime();
        }

        private void ApplyTheme()
        {
            var theme = BattlePassSystem.GetTheme();
            var themeData = theme.ThemeData;
            
            var artPrefab = themeData.TopArtPrefab;
            if (artPrefab != null)
                Instantiate(artPrefab, MainArtContainerRect);
            
            TitleText.text = theme.Name;
            BgImg.color = themeData.BgColor;
            LineImg.color = themeData.LineColor;
            LineLightImg.color = themeData.LineLightColor;
            HeaderBgImg.color = themeData.HeaderBgColor;
            HeaderDarkLineImg.color = themeData.HeaderDarkLineColor;
            HeaderBottomDarkLineImg.color = themeData.HeaderBottomDarkLineColor;
            HeaderTopDarkLineImg.color = themeData.HeaderTopDarkLineColor;
            GoldenPassBgGlowImg.color = themeData.CardBgGlowColor;
            TimerBgImg.color = themeData.TimerBgColor;
            TimerBg2Img.color = themeData.TimerBgColor;
            TimerClockImg.color = themeData.TimerClockColor;
            StepBgImg.color = themeData.StepBgColor;
            CollectableProgressBgImg.color = themeData.CollectableProgressBgColor;
            CollectableImg.sprite = theme.CollectibleIcon;
            CollectableImg.SetNativeSize();
            BGPatternImg.sprite = themeData.PatternTexture;
            BGPatternImg.color = themeData.PatternMaterialColor;
        }

        private void SetFillBar()
        {
            FillBarCollectionIcon.sprite = BattlePassSystem.GetCollectionIcon();
            TopFillBar.SetFillAmount(LastSeenCheckPointKeyCount.GetValue()/(float)CurrentCheckPoint.KeysCount);
            FillBarText.text = $"{LastSeenCheckPointKeyCount.GetValue()}/{CurrentCheckPoint.KeysCount}";
            FillBarLevelText.text = $"{LastSeenCheckPointIndex.GetValue()}";
        }

        private void UpdateTime()
        {
            if (TimerText == null) return;
        
            if (RemainingTime > 0)
            {
                TimerText.text = $"{CustomUtilities.TimeFromSecondsDoubleLetter(RemainingTime)}";
            }
            else
            {
                TimerText.text = "Finished";
            }
        }
        
        private BattlePassSystem.BattlePassCheckPoint GetCheckpoint(int index)
        {
            return BattlePassSystem.GetCheckPoint(index);
        }
        
        #endregion
        
        #region Animation Methods
        
        private IEnumerator AnimationOnIAPPurchase()
        {
            var wait = new WaitForSeconds(0.3f);
            yield return wait;
            BattlePassAnimation.ScrollAnimation(0,CheckPointsCount,0.3f);
            yield return wait;
            for (int i = 0; i < LastSeenCheckPointIndex; i++)
            {
                BattlePassAnimation.ScrollAnimation(i,CheckPointsCount,0.3f);
                BattlePassCards[i].SetIAPRewardState(true);
                yield return wait;
            }

            BonusBank.SetupUI();
            _passActivationCoroutine = null;
        }

        private IEnumerator AnimateView()
        {
            var wait = new WaitForSeconds(0.5f);
            yield return new WaitForSeconds(0.1f);
            if (BattlePassSystem.HasCompletedAllStages && LastSeenCheckPointIndex >= CheckPointsCount) 
            {
                yield return BonusBank.AnimateBonusBankFillBar();
                yield break;
            }
            BattlePassAnimation.SetScrollPosition(LastSeenCheckPointIndex  >2?LastSeenCheckPointIndex-1:0,CheckPointsCount);
            if (LastSeenCheckPointIndex.GetValue() == 0)
            {
                LastSeenCheckPointIndex.ApplyChange(1);
                TopFillBar.SetFillAmount(0);
                FillBarText.text = $"{0}/{GetCheckpoint(LastSeenCheckPointIndex.GetValue()).KeysCount}";
                
                FillBarLevelText.text = $"{LastSeenCheckPointIndex.GetValue()}";
                BattlePassCards[LastSeenCheckPointIndex-1].UpdateCard();
            }

            int lastSeenIndex = LastSeenCheckPointIndex.GetValue();
            while (LastSeenCheckPointIndex < CheckPointIndex)
            {
                LastSeenCheckPointKeyCount.SetValue(0);
                
                yield return AnimateFillBar(GetCheckpoint(LastSeenCheckPointIndex).KeysCount);
                Feedbacks.Instance.BattlePassBoosterClaim.PlayFeedbacks();
                Instantiate(EconomyCollectionParticles, ParticlesContainer.transform);
                
                LastSeenCheckPointIndex.ApplyChange(1);
                TopFillBar.SetFillAmount(0);
                FillBarText.text = $"{0}/{GetCheckpoint(LastSeenCheckPointIndex.GetValue()).KeysCount}";
                FillBarLevelText.text = $"{LastSeenCheckPointIndex.GetValue()}";
            }
            if (lastSeenIndex < CheckPointIndex)
            {
                BattlePassCards[lastSeenIndex].AnimateDivider(0f);
                yield return new WaitForSeconds(0.5f);
            }
            if (LastSeenCheckPointIndex == CheckPointIndex && LastSeenCheckPointKeyCount.GetValue()<KeysCountForCheckPoint)
            {
                yield return AnimateFillBar(KeysCountForCheckPoint);
                
                LastSeenCheckPointKeyCount.SetValue(KeysCountForCheckPoint);
                if (KeysCountForCheckPoint >= CurrentCheckPoint.KeysCount)
                {
                    Feedbacks.Instance.BattlePassBoosterClaim.PlayFeedbacks();
                    Instantiate(EconomyCollectionParticles, ParticlesContainer.transform);
                    LastSeenCheckPointIndex.ApplyChange(1);
                    TopFillBar.SetFillAmount(0);
                    FillBarText.text = $"{0}/{GetCheckpoint(Math.Clamp(CheckPointIndex+1,0,CheckPointsCount-1)).KeysCount}";
                    FillBarLevelText.text = $"{LastSeenCheckPointIndex.GetValue()}";
                }
            }

            bool canPlayParticles = lastSeenIndex < CheckPointIndex;
            bool canScroll = lastSeenIndex < CheckPointIndex && CheckPointIndex > 2;
            float scrollSpeed = 0f;

            if (canScroll)
            {
                int index = CheckPointIndex > 2 ? CheckPointIndex : 0;
                if (CheckPointIndex >= CheckPointsCount - 1)
                {
                    index = Mathf.Min(index + 2, CheckPointsCount);
                }
                scrollSpeed = BattlePassAnimation.ScrollAnimation(index, CheckPointsCount, 0.5f);
            }

            float step = scrollSpeed / Mathf.Max(0.1f, CheckPointIndex - lastSeenIndex);

            Sequence seq = DOTween.Sequence();
            seq.SetEase(Ease.OutQuad);
            for (int i = lastSeenIndex; i <= CheckPointIndex; i++)
            {
                if (i == CheckPointIndex && KeysCountForCheckPoint < CurrentCheckPoint.KeysCount) break;
                seq.Append(BattlePassCards[i].TweenUpdateCard(step));
            }

            if (CanShowBattlePassFTUE)
            {
                CanShowBattlePassFTUE = false;
                yield return FTUE.ShowFTUE();
            }
            
            yield return new WaitForSeconds(scrollSpeed);

            if (LastSeenCheckPointIndex < BattlePassCards.Count)
            {
                if (canScroll)
                {
                    BattlePassCards[LastSeenCheckPointIndex].AnimateDivider(1f);
                }
                else
                {
                    BattlePassCards[LastSeenCheckPointIndex].TurnOnDivider();
                }
            }
            else
            {
                LastSeenCheckPointKeyCount.SetValue(0);
                if (BattlePassSystem.HasCompletedAllStages)
                {
                    BattlePassAnimation.SetScrollPosition(0);
                    TopFillBar.SetFillAmount(CurrentCheckPoint.KeysCount / (float)CurrentCheckPoint.KeysCount);
                    FillBarText.text = $"{CurrentCheckPoint.KeysCount}/{CurrentCheckPoint.KeysCount}";
                    FillBarLevelText.text = $"{LastSeenCheckPointIndex.GetValue() - 1}";
                }
                BonusBank.SetupUI();
            }
        }

        private IEnumerator AnimateFillBar(int keysCount)
        {
            int keyCountsForCheckPoint = GetCheckpoint(LastSeenCheckPointIndex).KeysCount;
            TopFillBar.AnimateFillAmount((float)keysCount/(float)keyCountsForCheckPoint,0.5f);
            int lastSeenKeyCount = LastSeenCheckPointKeyCount.GetValue();
            DOTween.To(() => lastSeenKeyCount, x => lastSeenKeyCount = x, keysCount, 0.5f)
                .OnUpdate(() =>
                {
                    FillBarText.text = $"{lastSeenKeyCount}/{keyCountsForCheckPoint}";
                    FillBarLevelText.text = $"{LastSeenCheckPointIndex.GetValue()}";
                }).SetEase(Ease.OutCubic);
            yield return new WaitForSeconds(0.5f);
        }
        
        private void PlayCTAAnimation()
        {
            Vector2 originalSize = ActivateButtonRect.sizeDelta;
            
            _buttonCTATween?.Kill();
            _buttonCTATween = DOTween.Sequence();
            _buttonCTATween.AppendInterval(2.3f);
            _buttonCTATween.Append(ActivateButtonRect.DOSizeDelta(originalSize + AnimationConfig.ActivateButtonSizeDownValue, 
                AnimationConfig.ActivateButtonSizeDownDuration));
            _buttonCTATween.Join(ActivateButtonRect.DOAnchorPosY(ActivateButtonRect.anchoredPosition.y + 20f,
                AnimationConfig.ActivateButtonSizeDownDuration));
            _buttonCTATween.Append(ActivateButtonRect.DOSizeDelta(originalSize + AnimationConfig.ActivateButtonSizeUpValue, 
                AnimationConfig.ActivateButtonSizeUpDuration));
            _buttonCTATween.Join(ActivateButtonRect.DOAnchorPosY(ActivateButtonRect.anchoredPosition.y - 10f,
                AnimationConfig.ActivateButtonSizeUpDuration));
            _buttonCTATween.Append(ActivateButtonRect.DOSizeDelta(originalSize + AnimationConfig.ActivateButtonSizeDownValue2, 
                AnimationConfig.ActivateButtonSizeDownDuration2));
            _buttonCTATween.Join(ActivateButtonRect.DOAnchorPosY(ActivateButtonRect.anchoredPosition.y,
                AnimationConfig.ActivateButtonSizeDownDuration2));
            _buttonCTATween.Append(ActivateButtonRect.DOSizeDelta(originalSize + AnimationConfig.ActivateButtonSizeUpValue2, 
                AnimationConfig.ActivateButtonSizeUpDuration2));
            _buttonCTATween.SetLoops(-1, LoopType.Restart);
        }
        
        #endregion

        #region Button Callbacks

        private void OnInfoButtonPressed()
        {
            InfoView.gameObject.SetActive(true);
        }

        private void OnItemProgressButtonPressed()
        {
            InfoView.gameObject.SetActive(true);
        }

        private void OnActivateButtonPressed()
        {
            LogUIInteraction(BATTLE_PASS_ACTIVATE_BUTTON_PLACEMENT, UIViewAction.open.ToString(), BATTLE_PASS_ACTIVATE_BUTTON_PLACEMENT,
                "popup");
            BattlePassSystem.ShowIAPView(false, purchaseSuccessCallback: null);
        }
        
        private void OnCloseButtonPressed()
        {
            Close();
        }

        #endregion
        
        #region IBattlePassView

        void IBattlePassView.OpenInfoSpeechBubble(RectTransform rectTransform,BattlePassInfoPopup.BattlePassBubbleTypes bubbleType,bool isStageComplete,bool isRewardPending=false,List<IAPReward> rewards=null)
        {
            if (bubbleType == BattlePassInfoPopup.BattlePassBubbleTypes.IAPRewardBubble &&
                !BattlePassSystem.HasPremiumPass)
            {
                OnActivateButtonPressed();
                return;
            }
            InfoSpeechBubble.Init(rectTransform,bubbleType,isStageComplete,isRewardPending,rewards);
        }

        bool IBattlePassView.FreeRewardClaimed(RectTransform rectTransform, int index)
        {
            if (!_canClaim) return false;
            
            var position = ViewportRect.InverseTransformPoint(rectTransform.position);
            position = new Vector3(Mathf.Abs(position.x), position.y + 250f, 0);

            var rewards = GetCheckpoint(index).FreeRewardsList;
            _canClaim = true;

            Action callback = null;
            if (!_canClaim)
            {
                callback = () => { _canClaim = true; };
            }

            var rewardOptions = new RewardOptions
            {
                Rewards = BattlePassSystem.GetIAPRewards(rewards),
                Feature = Feature.BattlePass,
                Placement = $"battle_pass_{index}",
                AnimationType = RewardAnimationType.Economy,
                FloaterStartPos = position,
                Callback = callback
            };
            RewardServiceProvider.RewardManager.GiveReward(rewardOptions);

            BattlePassSystem.ClaimFreeReward(index);
            FTUE.RewardClaimed();

            return true;
        }

        bool IBattlePassView.PaidRewardClaimed(RectTransform rectTransform, int index)
        {
            if (!_canClaim) return false;

            var position = ViewportRect.InverseTransformPoint(rectTransform.position);
            position = new Vector3(Mathf.Abs(position.x) + 675f, position.y + 250f, 0);

            var rewards = GetCheckpoint(index).PaidRewardsList;
            _canClaim = true;

            Action callback = null;
            if (!_canClaim)
            {
                callback = () => { _canClaim = true; };
            }

            var rewardOptions = new RewardOptions
            {
                Rewards = BattlePassSystem.GetIAPRewards(rewards),
                Feature = Feature.BattlePass,
                Placement = $"battle_pass_paid_{index}",
                AnimationType = RewardAnimationType.Economy,
                FloaterStartPos = position,
                Callback = callback
            };
            RewardServiceProvider.RewardManager.GiveReward(rewardOptions);

            BattlePassSystem.ClaimPaidReward(index);

            return true;
        }

        void IBattlePassView.OpenBonusBankSpeechBubble()
        {
            if (!BattlePassSystem.HasPremiumPass)
            {
                OnActivateButtonPressed();
            }
        }

        GameObject IBattlePassView.GetInfoView()
        {
            return InfoView.gameObject;
        }
        
        #endregion
    }
}