using System.Collections;
using System.Collections.Generic;
using System.Linq;

using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;

using Core.Utils;
using Mindstorm.Variables;
using UI;

namespace BattlePass
{
    public class BattlePassViewBonusBank : MonoBehaviour
    {
        [Header("Game Objects")] 
        [SerializeField] private GameObject BonusBankUnlockedState;
        [SerializeField] private GameObject BonusBankLockedState;
        
        [Header("Rect Transforms")] 
        [SerializeField] private RectTransform BonusBankLockRect;
        [SerializeField] private RectTransform BonusBankBackground;
        [SerializeField] private RectTransform InfoSectionRectTransform;
        [SerializeField] private RectTransform FillBarSectionRectTransform;
        
        [Header("Texts")] 
        [SerializeField] private TextMeshProUGUI BonusBankAmountText;
        [SerializeField] private TextMeshProUGUI BonusBankUnlockedDescription;
        [SerializeField] private TextMeshProUGUI BonusBankLockedDescription;
        
        [Header("Images")] 
        [SerializeField] private RoundedFillBar BonusBankCheckpointFillBar;
        [SerializeField] private Image BonusBankFillBarCollectionIcon;
        [SerializeField] private Image BgImage;
        [SerializeField] private Image BgGlowImage;

        [Header("Buttons")]
        [SerializeField] private Button BonusBankButton;
        
        [Header("Variables")]
        [SerializeField] private DBInt LastSeenCheckPointKeyCount;
        [SerializeField] private DBInt LastSeenCheckPointIndex;

        [Header("Systems")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private BattlePassAnimationConfig AnimationConfig;
        
        [Header("Coins Refs")]
        [SerializeField] private List<RectTransform> CoinRects;
        [SerializeField] private List<RectTransform> SpawnPositions;
        [SerializeField] private RectTransform DestinationPositions;

        [Header("Config")]
        [SerializeField] private float MoveDuration;
        [SerializeField] private Ease MoveEase;
        [SerializeField] private Vector2 OutControlDelta;
        [SerializeField] private float InControlDelta;
        [SerializeField] private float Delay;
        [SerializeField] private float Cap;
        [SerializeField] private float CircleRadius;
        [SerializeField] private float Angle;

        private IBattlePassView _listener;
        private Sequence _sequence;
        private int _lastSeenCoinsCollected;
        
        private readonly float BonusBankBgLockedStateHeight = 460f;
        private readonly float BonusBankBgUnlockedStateHeight = 560f;
        
        #region Properties
        
        private List<BattlePassSystem.CheckPointReward> PendingRewardsList => BattlePassSystem.PendingRewards.List;
        private int FreePendingRewardsCount => PendingRewardsList.Count(x => x.HasFreeRewards);
        private int PaidPendingRewardsCount => PendingRewardsList.Count(x => x.HasPaidRewards);
        private int RewardPerStep => BattlePassSystem.BonusBankRewardPerStep;
        private int KeysPerStep => BattlePassSystem.BonusBankKeysPerStep;
        private int KeysCount => Mathf.Clamp(BattlePassSystem.KeysCountForBonusBank, 0, KeysPerStep);
        private int LastSeenCoinsCollected => LastSeenCheckPointIndex * RewardPerStep;
        private int MaxCoinReward => BattlePassSystem.BattlePassRemoteConfig.BonusBankMaxReward;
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

        private int BonusBankMaxRequiredKeyCount
        {
            get
            {
                if (BattlePassSystem.BattlePassRemoteConfig.BonusBankRewardPerStep == 0) return 0;
                
                var totalRewards = MaxCoinReward /
                                   BattlePassSystem.BattlePassRemoteConfig.BonusBankRewardPerStep;
                return BattlePassSystem.BattlePassRemoteConfig.BonusBankKeysPerStep * totalRewards;
            }
        }

        private int BonusBankPendingRewards => BattlePassSystem.BonusBankPendingReward;
        
        #endregion
        
        #region Mono Methods

        private void OnEnable()
        {
            BonusBankButton.onClick.AddListener(OnBonusBankPressed);
        }

        private void OnDisable()
        {
            BonusBankButton.onClick.RemoveListener(OnBonusBankPressed);
            
            _sequence?.Kill();
        }
        
        #endregion
        
        #region Public Methods

        public void Init(IBattlePassView listener)
        {
            _listener = listener;
            SetupUI();
        }

        public void SetupUI()
        {
            var theme = BattlePassSystem.GetTheme();
            
            BonusBankFillBarCollectionIcon.sprite = BattlePassSystem.GetCollectionIcon();
            BgImage.color = BattlePassSystem.GetTheme().ThemeData.BankBgColor;
            BgGlowImage.color = BattlePassSystem.GetTheme().ThemeData.BankBgGlowColor;
            _lastSeenCoinsCollected = LastSeenCheckPointIndex * RewardPerStep;
            
            if (BattlePassSystem.HasCompletedAllStages)
            {
                FillBarSectionRectTransform.gameObject.SetActive(true);
                BonusBankBackground.sizeDelta =
                    new Vector2(BonusBankBackground.sizeDelta.x, BonusBankBgUnlockedStateHeight);

                if (BattlePassSystem.HasPremiumPass)
                {
                    BonusBankLockedState.SetActive(false);
                    BonusBankUnlockedState.SetActive(true);
                    
                    if (!(_lastSeenCoinsCollected >= MaxCoinReward))
                    {
                        BonusBankUnlockedDescription.text = string.Format(
                            "Play levels to collect {0}.\nSave {1} coins in the Bonus Bank for every {2} {3}!",
                            theme.CollectibleName,
                            RewardPerStep,
                            KeysPerStep,
                            theme.CollectibleName);
                    }
                    else
                    {
                        BonusBankUnlockedDescription.text = string.Format(
                            "Bonus Bank has been filled!\nClaim your coins when {0} ends!", 
                            theme.Name);
                        
                        FillBarSectionRectTransform.gameObject.SetActive(false);
                    }
                }
                else
                {
                    BonusBankLockedState.SetActive(true);
                    BonusBankUnlockedState.SetActive(false);
                    
                    BonusBankUnlockedDescription.text = string.Format(
                        "Save {0} coins in the Bonus Bank for every {1} {2}!\nActivate the Gold Pass and claim the coins when the event ends!",
                        RewardPerStep,
                        KeysPerStep,
                        theme.CollectibleName);
                }
            }
            else
            {
                LastSeenCheckPointIndex.SetValue(0);
                BonusBankLockedState.SetActive(true);
                BonusBankUnlockedState.SetActive(false);
                FillBarSectionRectTransform.gameObject.SetActive(false);
                BonusBankBackground.sizeDelta =
                    new Vector2(BonusBankBackground.sizeDelta.x, BonusBankBgLockedStateHeight);
                if (BattlePassSystem.HasPremiumPass)
                {
                    BonusBankLockedDescription.text = "Complete all stages to start filling the bonus bank";
                }
                else
                {
                    BonusBankLockedDescription.text = string.Format(
                        "Save {0} coins in the Bonus Bank for every {1} {2}!\nActivate the Gold Pass and claim the coins when the event ends!",
                        RewardPerStep,
                        KeysPerStep,
                        theme.CollectibleName);
                }
            }

            BonusBankAmountText.text =
                $"{LastSeenCheckPointKeyCount.GetValue()}/{KeysPerStep}";
            BonusBankCheckpointFillBar.SetFillAmount((float)LastSeenCheckPointKeyCount.GetValue() / KeysPerStep);
        }
        
        #endregion
        
        #region Animation Methods

        private void HideFillBar()
        {
            Vector3 currentInfoSectionPosition = InfoSectionRectTransform.anchoredPosition;
            Vector3 targetPosition =
                currentInfoSectionPosition - new Vector3(0, FillBarSectionRectTransform.rect.height/2f);
            
            FillBarSectionRectTransform.DOScale(Vector3.zero, 0.5f).OnComplete(() =>
            {
                FillBarSectionRectTransform.gameObject.SetActive(false);
            });

            InfoSectionRectTransform.DOAnchorPos(targetPosition, 0.5f);
        }
        
        public IEnumerator AnimateBonusBankFillBar()
        {
            bool canPlayAnimation = LastSeenCheckPointIndex < BattlePassSystem.BonusBankCheckpointIndex ||
                                    LastSeenCheckPointKeyCount < KeysCount;
            if (BattlePassSystem.BonusBankPendingReward >= MaxCoinReward && !canPlayAnimation)
                yield break;
            
            WaitForSeconds wait = new WaitForSeconds(.5f);

            bool canPlayCoinAnimation = false;
            int currentKeyCount;
            int lastSeenKeyCount;
            yield return wait;
            while (LastSeenCheckPointIndex < BattlePassSystem.BonusBankCheckpointIndex || LastSeenCheckPointKeyCount < KeysCount)
            {
                currentKeyCount = LastSeenCheckPointIndex < BattlePassSystem.BonusBankCheckpointIndex ? KeysPerStep : KeysCount;
                lastSeenKeyCount = LastSeenCheckPointKeyCount.GetValue();
                DOTween.To(() => lastSeenKeyCount, x => lastSeenKeyCount = x, currentKeyCount, 0.5f)
                    .OnUpdate(() =>
                    {
                        BonusBankAmountText.text = $"{lastSeenKeyCount}/{KeysPerStep}";
                        
                        if (!canPlayCoinAnimation)
                            canPlayCoinAnimation = lastSeenKeyCount % KeysPerStep == 0 && lastSeenKeyCount != 0;
                        LastSeenCheckPointKeyCount.SetValue(lastSeenKeyCount);
                    });
                BonusBankCheckpointFillBar.AnimateFillAmount(LastSeenCheckPointIndex < BattlePassSystem.BonusBankCheckpointIndex ? 1 : KeysCount/(float)KeysPerStep, 0.5f);

                if (LastSeenCheckPointIndex < BattlePassSystem.BonusBankCheckpointIndex)
                    LastSeenCheckPointIndex.ApplyChange(1);
                yield return wait;

                if (LastSeenCheckPointKeyCount == KeysPerStep &&
                    LastSeenCheckPointIndex <= BattlePassSystem.BonusBankCheckpointIndex &&
                    LastSeenCheckPointIndex * RewardPerStep < MaxCoinReward)
                {
                    BonusBankAmountText.text = $"0/{KeysPerStep}";
                    BonusBankCheckpointFillBar.SetFillAmount(0);
                    LastSeenCheckPointKeyCount.SetValue(0);
                }
            }
            
            if (canPlayCoinAnimation)
            {
                PlayCoinsAnimation();
            }
            
            if (LastSeenCheckPointIndex == BattlePassSystem.BonusBankCheckpointIndex && LastSeenCheckPointKeyCount.GetValue() < KeysCount)
            {
                BonusBankCheckpointFillBar.AnimateFillAmount(
                    (float)KeysCount / KeysPerStep, 0.5f);

                lastSeenKeyCount = LastSeenCheckPointKeyCount;
                currentKeyCount = Mathf.Clamp(KeysCount, 0, KeysPerStep);
                
                DOTween.To(() => lastSeenKeyCount, x => lastSeenKeyCount = x, currentKeyCount, 0.5f)
                    .OnUpdate(() =>
                    {
                        BonusBankAmountText.text = $"{lastSeenKeyCount}/{KeysPerStep}";
                        if (lastSeenKeyCount % KeysPerStep == 0 && lastSeenKeyCount != 0)
                        {
                            PlayCoinsAnimation();
                            
                            if (LastSeenCheckPointIndex < BattlePassSystem.BonusBankCheckpointIndex)
                                LastSeenCheckPointIndex.ApplyChange(1);
                            BonusBankAmountText.text = $"{KeysPerStep}/{KeysPerStep}";
                            BonusBankCheckpointFillBar.SetFillAmount(1);
                            LastSeenCheckPointKeyCount.SetValue(KeysPerStep);
                        }
                        
                        if (BonusBankPendingRewards < MaxCoinReward)
                        {
                            BonusBankAmountText.text = $"0/{KeysPerStep}";
                            BonusBankCheckpointFillBar.SetFillAmount(0);
                            LastSeenCheckPointKeyCount.SetValue(0);
                        }
                    });
                
                LastSeenCheckPointKeyCount.SetValue(KeysCount);
            }
        }
        
        private void PlayCoinsAnimation()
        {
            var spawnPosition = SpawnPositions[0].anchoredPosition;
            var destinationPosition = DestinationPositions.anchoredPosition;
            
            var outControlPoint = spawnPosition;
            outControlPoint.x += OutControlDelta.x;
            var inControlPoint = destinationPosition;
            inControlPoint.y += InControlDelta;
            float startingAngle = Angle;

            var currentCoinCount = BattlePassSystem.BonusBankPendingReward.GetValue();
            var lastSeenCoinsCount = _lastSeenCoinsCollected;
            
            CoinRects.ForEach(x =>
            {
                x.anchoredPosition = spawnPosition;
                x.localScale = Vector3.zero;
                x.gameObject.SetActive(true);
            });

            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            for (int i = 0; i < CoinRects.Count; i++)
            {
                var star = CoinRects[i];

                startingAngle += 36 * i;
                spawnPosition = CustomUtilities.GetPointOnCircle(spawnPosition, CircleRadius, startingAngle);
                
                outControlPoint.x = spawnPosition.x + (OutControlDelta.x * (i % 2 == 0 ? 1 : 0));
                outControlPoint.y = spawnPosition.y + (OutControlDelta.y * (i % 2 == 0 ? 0 : 1));
                Vector3[] path = { destinationPosition, outControlPoint, inControlPoint };
                float delay = Mathf.Clamp(Delay * i, Delay, Delay * Cap);
                
                star.DOScale(1, .3f).SetEase(Ease.OutBack);
                _sequence.Join(star.DOLocalPath(path, MoveDuration, PathType.CubicBezier).SetEase(MoveEase)
                    .SetDelay(delay).OnComplete(() => star.gameObject.SetActive(false)));
                _sequence.Join(star.DOScale(.4f, MoveDuration).SetEase(MoveEase).SetDelay(delay));
            }
            _sequence.Join(DOTween.To(() => lastSeenCoinsCount, x => lastSeenCoinsCount = x, currentCoinCount, MoveDuration));

            _sequence.OnStart(() =>
            {
                Feedbacks.Instance.EconomyCoinCollect.PlayFeedbacks();
            });

            _sequence.OnComplete(() =>
            {
                if (BonusBankPendingRewards < MaxCoinReward) return;
                HideFillBar();
                BonusBankUnlockedDescription.text = string.Format(
                    "Bonus Bank has been filled! \nClaim your coins when {0} ends!", 
                    this.BattlePassSystem.GetTheme().Name);
            });
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnBonusBankPressed()
        {
            if (BattlePassSystem == null)
            {
                return;
            }
            
            if(!BattlePassSystem.HasPremiumPass || !BattlePassSystem.HasCompletedAllStages) 
            {
                if (BonusBankLockRect == null || AnimationConfig == null)
                    return;
                
                BonusBankLockRect.DOShakeRotation(AnimationConfig.ShakeDuration, AnimationConfig.ShakeStrenght,
                    AnimationConfig.ShakeVibrato)
                    .SetEase(AnimationConfig.ShakeEase)
                    .OnComplete(
                    () =>
                    {
                        BonusBankLockRect.transform.localEulerAngles = Vector3.zero;
                    });
            }

            if (BattlePassSystem.HasPremiumPass && BattlePassSystem.HasCompletedAllStages)
            {
                return;
            }
            
            _listener?.OpenBonusBankSpeechBubble();
        }
        
        #endregion
        
        #region Debug Methods

        [Button]
        void DebugPlayAnimation()
        {
            PlayCoinsAnimation();
        }
        
        #endregion
    }
}