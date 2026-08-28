using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using Sirenix.OdinInspector;

using Mindstorm.CustomExtensions;
using Mindstorm.Store;
using Mindstorm.Variables;
using Features.ServerTime;
using Lives;
using LiveOps;
using Rewards;
using MainMenu;
using Monetization;
using Economy;
using Utilities;

namespace BattlePass
{
    // [CreateAssetMenu(menuName = "Live Ops/Battle Pass/Battle Pass System", fileName = "BattlePassSystem")]
    public class BattlePassSystem : ScriptableObject, IItemPurchase//, IFrameSource
    {
        //public delegate void EventHandler(FrameType type);
        //public static EventHandler GoldPassPurchased;
        
        public bool HasFailPenalty;
        public bool RepeatLastCheckpoint;
        
        [Header("Objects")]
        [SerializeField] public BattlePassRemoteConfig BattlePassRemoteConfig;
        [SerializeField] public BattlePassThemesConfig BattlePassThemesConfig;
        [SerializeField] private LifeSystem LifeSystem;
        [SerializeField] private LiveOpsRewardData LiveOpsRewardData;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;
        
        [Header("Rewards")]
        [SerializeField] private IAPRewardType CoinRewardType;
        [SerializeField] private StoreIAPItem BattlePassIAPItem;
        
        [Header("Views")]
        public BattlePassView BattlePassView;
        public BattlePassEndView BattlePassEndView;
        public BattlePassIAPView BattlePassIAPView;
        public BattlePassBonusBankView BattlePassBonusBankView;
        public BattlePassInviteView BattlePassInviteView;
        
        //[Header("Avatars")]
        //public UserProfileAvatars UserProfileAvatars;
        //public UserProfile UserProfile;
        
        #region Variables
        
        [FoldoutGroup("Variables")] [Header("Ints")]
        [FoldoutGroup("Variables")] public DBInt StateIndex;
        [FoldoutGroup("Variables")] public DBInt LastTime;
        [FoldoutGroup("Variables")] public DBInt KeysCount;
        [FoldoutGroup("Variables")] public DBInt KeysCountForCheckPoint;
        [FoldoutGroup("Variables")] public DBInt CheckPointIndex;
        [FoldoutGroup("Variables")] public DBInt GameLevel;
        [FoldoutGroup("Variables")] public DBInt KeysCountForBonusBank;
        [FoldoutGroup("Variables")] public DBInt BonusBankPendingReward;
        [FoldoutGroup("Variables")] public DBInt LastPlayedDate;
        [FoldoutGroup("Variables")] public DBInt LastSeenCheckPointIndex;
        [FoldoutGroup("Variables")] public DBInt LastSeenCheckPointKeyCount;
        [FoldoutGroup("Variables")] public DBInt BonusBankCheckpointIndex;

        [FoldoutGroup("Variables")] [Header("Strings")]
        [FoldoutGroup("Variables")] public DBString PendingRewardsJson;
        [FoldoutGroup("Variables")] public DBString BattlePassUserDataJson;

        [FoldoutGroup("Variables")] [Header("Bools")]
        [FoldoutGroup("Variables")] public DBBool HasGoldPass;
        [FoldoutGroup("Variables")] public DBBool BattlePassActive;
        [FoldoutGroup("Variables")] public DBBool CanShowBattlePassFTUE;
        
        #endregion

        #region Private / NonSerialized Variables
        
        [NonSerialized] public ILiveOpsContext LiveOpsListener;
        [NonSerialized] public IMainMenuView MainMenuListener;
        [NonSerialized] public RewardsList PendingRewards;
        [NonSerialized] public BattlePassView MainView;
        [NonSerialized] public BattlePassButton BattlePassButton;
        [NonSerialized] public bool CanShowLockedState = true;
        
        [NonSerialized] private BattlePassState _currentState;
        [NonSerialized] private bool _hasUpdatedCount;
        [NonSerialized] private Action _purchaseSuccessCallback = null;
        [NonSerialized] private BattlePassIAPView _iAPView = null;
        [NonSerialized] private IItemPurchase _purchaseListener = null;
        [NonSerialized] private List<BattlePassCheckPoint> _checkPoints;
        
        private static readonly string ITEM_COLLECTED_PLACEMENT = "battle_pass";

        #endregion
        
        #region User Data

        public BattlePassUserData UserData
        {
            get
            {
                var json = BattlePassUserDataJson.GetValue();
                var data = JsonUtility.FromJson<BattlePassUserData>(json);
                if (data == null)
                {
                    data = new BattlePassUserData();

                    if (CurrentState.StateId() == (int)BattlePassMacroState.Active) // For existing users
                    {
                        data.InviteViewShown = true;
                    }
                }

                return data;
            }
        }

        public void SaveUserData(BattlePassUserData userData)
        {
            var json = JsonUtility.ToJson(userData);
            BattlePassUserDataJson.SetValue(json);
        }

        #endregion

        #region Properties

        public int BonusBankFillPct => (BonusBankPendingReward * 100)/ BattlePassRemoteConfig.BonusBankMaxReward;
        public int BonusBankRewardPerStep => BattlePassRemoteConfig.BonusBankRewardPerStep;
        public int BonusBankKeysPerStep => BattlePassRemoteConfig.BonusBankKeysPerStep;
        private DateTime CurrentTime => GlobalTime.Now;
        
        public bool IsEventEnabled => BattlePassRemoteConfig.IsFeatureEnabled;// && ServerTime.IsValidSessionTime;
        public int UnlockLevel => BattlePassRemoteConfig.MinLevel;
        public bool HasLevel => BattlePassRemoteConfig.HasLevel;
        public bool IsEventActive
        {
            get
            {
                BattlePassActive.SetValue(CurrentState is BattlePassStateActive);
                return BattlePassActive && !GetTheme().IsNull;
            }
        }

        public bool HasPremiumPass => HasGoldPass;
        public bool HasStateTimeExpired => CurrentTime.ToUnixTimeSeconds() > LastTime;
        public bool IsEventAvailable => IsEventEnabled && HasLevel;
        public bool IsBonusBankFull => BonusBankPendingReward >= BattlePassRemoteConfig.BonusBankMaxReward;
        public bool HasCompletedAllStages => CheckPointIndex >= CheckPointsCount && !RepeatLastCheckpoint;
        public GameObject IAPView => _iAPView != null ? _iAPView.gameObject : null;
        
        public bool CanShowAsLocked
        {
            get
            {
                if (!GlobalTime.IsValidSessionTime) return false;

                return CanShowLockedState && IsEventEnabled && !GetTheme().IsNull && !HasLevel;
            }
        }

        public bool CanShowUnlockAnimation
        {
            get
            {
                if (!GlobalTime.IsValidSessionTime) return false;

                return CanShowLockedState && IsEventEnabled && !GetTheme().IsNull &&
                    GameLevel.GetValue() == UnlockLevel && LiveOpsListener != null &&
                    !LiveOpsListener.IsUnlocked(Feature.BattlePass);
            }
        }

        public bool CanStartBattlePass
        {
            get
            {
                if (!GlobalTime.IsAvailable) return false;
                
                var date = DateTimeOffset.FromUnixTimeSeconds(LastPlayedDate);
                bool isFirstDay = CurrentTime.Day == 1;
                bool isEveningTime = CurrentTime.Hour >= 18;
                
                if (date.Year != CurrentTime.Year) return (isFirstDay && isEveningTime) || !isFirstDay;
                bool hasEventExpired = HasStateTimeExpired;
                bool hasTheme = hasEventExpired || !GetTheme().IsNull;

                return date.Month != CurrentTime.Month && ((isFirstDay && isEveningTime) || !isFirstDay) && hasTheme;
            }
        }
        
        public bool SeasonalFrameUnlockCondition => true;

        public BattlePassState CurrentState
        {
            get
            {
                if (_currentState == null)
                {
                    _currentState = GetState();

                    if (LastTime.GetValue() == 0)
                    {
                        var time = GetExpirationTime();
                        SetStateExpireTime(time);
                    }
                }

                if (PendingRewards == null)
                {
                    PendingRewards = JsonUtility.FromJson<RewardsList>(PendingRewardsJson);

                    if (PendingRewards == null)
                    {
                        PendingRewards = new RewardsList();
                    }

                    if (PendingRewards.List == null)
                    {
                        PendingRewards.List = new List<CheckPointReward>();
                    }
                }

                return _currentState;
            }
        }

        public StoreIAPItem GetCurrentIAPItem()
        {
            if (!IsEventActive) return null;
            
            var theme = GetTheme();
            if (theme.IsNull || HasPremiumPass)
            {
                return null;
            }

            var iapItem = BattlePassIAPItem;
            iapItem.Title = theme.Name;

            return iapItem;
        }
        
        public BattlePassCheckPoint GetCheckPoint(int index)
        {
            if (_checkPoints == null)
            {
                _checkPoints = BattlePassRemoteConfig.CheckPoints;
            }
            
            int clampedIndex = Mathf.Clamp(index, 0, CheckPointsCount - 1);
            
            return _checkPoints[clampedIndex];
        }

        public BattlePassCheckPoint CurrentCheckPoint => GetCheckPoint(CheckPointIndex);
        public int CheckPointsCount
        {
            get
            {
                if (_checkPoints == null)
                {
                    _checkPoints = BattlePassRemoteConfig.CheckPoints;
                }
                
                return _checkPoints.Count;
            }
        }

        public Sprite GetAvatar() => null;//UserProfileAvatars.GetSprite(UserProfile.AvatarId);
        public Sprite GetCollectionIcon() => BattlePassThemesConfig.GetTheme().CollectibleIcon;
        //public FrameInfo GetSeasonalFrame() => BattlePassThemesConfig.GetSeasonalFrame();
        
        #endregion

        #region Public Methods
        
        public BattlePassThemesConfig.BattlePassTheme GetTheme()
        {
            return BattlePassThemesConfig.GetTheme();
        }
        
        public void SplashStateInit()
        {
            //UserProfileAvatars.AddFrameSourceListener(this);
        }

        public void MainMenuInit(bool isLevelComplete)
        {
            _checkPoints = BattlePassRemoteConfig.CheckPoints;
        }

        public void MainMenuExit()
        {
            if(MainView!=null)
                Destroy(MainView.gameObject);
            MainView = null;
        }

        public IEnumerator MainMenuStart(bool isLevelComplete)
        {
            yield return CurrentState.MainMenuStart();

            if (BattlePassButton != null)
            {
                BattlePassButton.Init(isLevelComplete);
            }
        }

        public IEnumerator AutoOpenView(bool isLevelComplete)
        {
            yield return CurrentState.AutoOpenView(isLevelComplete);
        }
        
        public IEnumerator PlayCollectableAnimation(bool isLevelComplete, Action callback)
        {
            callback?.Invoke();
            
            if (BattlePassButton != null && _hasUpdatedCount)
            {
                _hasUpdatedCount = false;
                yield return new WaitForSeconds(.2f);
                BattlePassButton.FloaterAnimation(isLevelComplete);
            }
        }

        public void ViewClosed()
        {
            if (BattlePassButton!=null && GlobalTime.IsValidSessionTime)
                BattlePassButton.OnViewClosed();
        }

        public bool CanShowMainMenuBtn()
        {
            return CurrentState.CanShowMainMenuBtn();
        }
        
        public IEnumerator MainMenuEventBtn()
        {
            yield return CurrentState.MainMenuEventBtn();
        }

        public void LevelComplete()
        {
            try
            {
                CurrentState.LevelComplete();
            }
            catch (Exception e)
            {
                Debug.LogError(
                    $"[ERR][BattlePassSystem] Error occurred in {(BattlePassMacroState)CurrentState.StateId()} state on LevelComplete: {e.Message}");
            }
        }

        public void LevelFailStart()
        {
            if (HasFailPenalty)
                CurrentState.LevelFailStart();
        }

        public void LevelFail()
        {
            if (HasFailPenalty)
                CurrentState.LevelFail();
        }

        public void LevelRevive()
        {
            if (HasFailPenalty)
                CurrentState.LevelRevive();
        }

        public void ShowIAPView(bool isComingFromRevive, IItemPurchase purchase)
        {
            _purchaseListener = purchase;
            ShowIAPView(isComingFromRevive, (Action)null);
        }

        public void ShowIAPView(bool isComingFromRevive, Action purchaseSuccessCallback)
        {
            if (HasPremiumPass)
            {
                return;
            }
            
            _purchaseSuccessCallback = purchaseSuccessCallback;

            BattlePassIAPView view = Instantiate(BattlePassIAPView);
            view.Init(this, isComingFromRevive);
            _iAPView = view;
        }

        public List<IAPReward> GetIAPRewards(List<LiveOpsRewardItem> liveOpsRewards)
        {
            var liveOpsReward = new LiveOpsReward()
            {
                RewardsList = liveOpsRewards
            };

            return LiveOpsRewardData.GetRewardList(liveOpsReward);
        }
        
        public void ClaimFreeReward(int checkPointIndex)
        {
            if (PendingRewards == null || PendingRewards.List == null) return;
            
            var freeReward =
                PendingRewards.List.FirstOrDefault(x => x.CheckPointIndex == checkPointIndex && x.HasFreeRewards);

            if (freeReward != null)
            {
                BattlePassCheckPoint checkPoint = GetCheckPoint(checkPointIndex);
                
                if (checkPoint == null) return;

                if (!freeReward.HasPaidRewards)
                {
                    PendingRewards.List.Remove(freeReward);
                }
                else
                {
                    var index = PendingRewards.List.IndexOf(freeReward);
                    PendingRewards.List[index].HasFreeRewards = false;
                }
                
                PendingRewardsJson.SetValue(JsonUtility.ToJson(PendingRewards));
            }
        }
        
        public void ClaimPaidReward(int checkPointIndex)
        {
            if (PendingRewards == null || PendingRewards.List == null) return;
            
            var paidReward =
                PendingRewards.List.FirstOrDefault(x => x.CheckPointIndex == checkPointIndex && x.HasPaidRewards);

            if (paidReward != null)
            {
                BattlePassCheckPoint checkPoint = GetCheckPoint(checkPointIndex);
                
                if (checkPoint == null) return;

                if (!paidReward.HasFreeRewards)
                {
                    PendingRewards.List.Remove(paidReward);
                }
                else
                {
                    var index = PendingRewards.List.IndexOf(paidReward);
                    PendingRewards.List[index].HasPaidRewards = false;
                }

                PendingRewardsJson.SetValue(JsonUtility.ToJson(PendingRewards));
            }
        }
        
        public IEnumerator ClaimAllRewards()
        {
            yield return CurrentState.ShowEventEndView();
            
            if (HasPremiumPass && BonusBankPendingReward > 0)
            {
                yield return CurrentState.ShowBankView();

                IAPReward bankReward = new IAPReward(BonusBankPendingReward, CoinRewardType);
                
                BonusBankPendingReward.ResetToDefaultValue();

                var rewardOptions = new RewardOptions
                {
                    Reward = bankReward,
                    Feature = Feature.BattlePass,
                    Placement = "battle_pass_bonus_bank",
                    AnimationType = RewardAnimationType.Economy,
                };

                yield return RewardServiceProvider.RewardManager.GiveRewardRoutine(rewardOptions);
            }

            if (PendingRewards.List.Count <= 0 ||
                (!HasPremiumPass && PendingRewards.List.Count(x => x.HasFreeRewards) == 0))
            {
                CurrentState.RewardsClaimed();
                yield break;
            }

            yield return ShowClaimAllRewardsView("Here are your unclaimed rewards!", null);
            
            CurrentState.RewardsClaimed();
            EconomyAnimationEvents.PlayCoinCounterTextAnimation();
            MainMenuListener?.RefreshOfferButtons();
        }

        public IEnumerator ShowClaimAllRewardsView(string descriptionText,Action PostClaimAll)
        {
            List<IAPReward> rewardsList = GetCombinedRewardsList();

            if (rewardsList.Count <= 0)
            {
                PostClaimAll?.Invoke();
                yield break;
            }

            if (HasPremiumPass)
            {
                PendingRewards.List.Clear();
            }
            else
            {
                PendingRewards.List.ForEach(x => x.HasFreeRewards = false);
            }
            
            PendingRewardsJson.SetValue(JsonUtility.ToJson(PendingRewards));

            var theme = BattlePassThemesConfig.GetTheme();

            var viewData = new CollectiveRewardsViewData
            {
                Description = descriptionText,
            };

            var rewardOptions = new RewardOptions
            {
                Rewards = rewardsList,
                Feature = Feature.BattlePass,
                Placement = ITEM_COLLECTED_PLACEMENT,
                CollectiveRewardsViewData = viewData,
                AnimationType = RewardAnimationType.Collective
            };

            yield return RewardServiceProvider.RewardManager.GiveRewardRoutine(rewardOptions);
            
            PostClaimAll?.Invoke();
        }

        public IEnumerator InviteAccepted()
        {
            yield return CurrentState.InviteAccepted();
        }

        public void BoughtGoldPass()
        {
            HasGoldPass.SetValue(true);
            GiveSpecialFrame();
            LifeSystem.BuyExtraLivesBooster();
        }

        public void IncrementStreak()
        {
            if (HasCompletedAllStages)
            {
                IncrementBonusBank();
                return;
            }

            BattlePassCheckPoint checkPoint = GetCheckPoint(CheckPointIndex);
            KeysCount.ApplyChange(1);
            KeysCountForCheckPoint.ApplyChange(1);
            _hasUpdatedCount = true;
            
            while (KeysCountForCheckPoint >= checkPoint.KeysCount)
            {
                KeysCountForCheckPoint.ApplyChange(-checkPoint.KeysCount);
                CheckPointIndex.ApplyChange(1);

                PendingRewards.List.Add(
                    new CheckPointReward()
                    {
                        TotalKeysCount = KeysCount,
                        CheckPointIndex = CheckPointIndex - 1,
                    });

                PendingRewardsJson.SetValue(JsonUtility.ToJson(PendingRewards));

                if (CheckPointIndex >= CheckPointsCount)
                {
                    if (RepeatLastCheckpoint)
                    {
                        CheckPointIndex.SetValue(CheckPointsCount - 1);
                    }

                    var difference = checkPoint.KeysCount - KeysCountForCheckPoint;

                    if (difference < 0)
                    {
                        KeysCount.ApplyChange(difference);
                    }
                    
                    KeysCountForCheckPoint.SetValue(checkPoint.KeysCount);
                    break;
                }
            }
        }

        public int GetRemainingTime()
        {
            return LastTime - CurrentTime.ToUnixTimeSeconds();
        }
        
        #endregion
        
        #region Private Methods
        
        private int GetExpirationTime()
        {
            var today = CurrentTime.Date;
            var daysInMonth = DateTime.DaysInMonth(today.Year, today.Month);
            var remainingDaysCount = daysInMonth - today.Day;
            var nextMonthDate = CurrentTime.Date.AddDays(remainingDaysCount + 1);
            
            return nextMonthDate.ToUnixTimeSeconds();
        }
        
        private BattlePassState GetState()
        {
            var macroState = (BattlePassMacroState)StateIndex.GetValue();

            switch (macroState)
            {
                case BattlePassMacroState.Active:
                    return new BattlePassStateActive(this);
                case BattlePassMacroState.InvitePending:
                    return new BattlePassStateInvitePending(this);
                case BattlePassMacroState.UpdateGame:
                    return new BattlePassStateUpdateGame(this);
            }

            return new BattlePassStateInactive(this);
        }
        
        private void ChangeState(BattlePassState eventState)
        {
            StateIndex.SetValue(eventState.StateId());
            _currentState = eventState;
        }
        
        private void SetStateExpireTime(int time)
        {
            LastTime.SetValue(time);
        }
        
        private void IncrementBonusBank()
        {
            if (!HasPremiumPass || BonusBankPendingReward >= BattlePassRemoteConfig.BonusBankMaxReward)
            {
                return;
            }

            KeysCountForBonusBank.ApplyChange(1);
            _hasUpdatedCount = true;
            if (KeysCountForBonusBank >= BattlePassRemoteConfig.BonusBankKeysPerStep && BonusBankPendingReward < BattlePassRemoteConfig.BonusBankMaxReward)
            {
                BonusBankPendingReward.ApplyChange(BattlePassRemoteConfig.BonusBankRewardPerStep);
                KeysCountForBonusBank.SetValue(0);
                BonusBankCheckpointIndex.ApplyChange(1);
            }
        }

        private List<IAPReward> GetCombinedRewardsList()
        {
            List<IAPReward> rewardsList = new List<IAPReward>();
            var pendingRewards = PendingRewards.List.ToList();
            List<BattlePassCheckPoint> checkPointsList = new List<BattlePassCheckPoint>();
            for (int i = 0; i < CheckPointsCount; i++)
                checkPointsList.Add(GetCheckPoint(i));

            pendingRewards.ForEach(x =>
            {
                if (x.HasFreeRewards)
                {
                    var liveOpsReward = new LiveOpsReward()
                    {
                        RewardsList = checkPointsList[x.CheckPointIndex].FreeRewardsList.ToList()
                    };
                    var iapRewards =
                        LiveOpsRewardData.GetRewardList(liveOpsReward);
                    rewardsList.AddRange(iapRewards);
                }
                if (HasPremiumPass && x.HasPaidRewards)
                {
                    var liveOpsReward = new LiveOpsReward()
                    {
                        RewardsList = checkPointsList[x.CheckPointIndex].PaidRewardsList.ToList()
                    };
                    var iapRewards =
                        LiveOpsRewardData.GetRewardList(liveOpsReward);
                    rewardsList.AddRange(iapRewards);
                }
            });

            Dictionary<IAPRewardType, IAPReward> combinedRewards = new Dictionary<IAPRewardType, IAPReward>();
            
            rewardsList.ForEach(x =>
            {
                if (combinedRewards.ContainsKey(x.RewardType))
                {
                    var reward = combinedRewards[x.RewardType];

                    reward.SetAmount(reward.RewardAmount + x.RewardAmount);
                }
                else
                {
                    IAPReward reward = new IAPReward(x.RewardAmount, x.RewardType);
                    combinedRewards.Add(x.RewardType, reward);
                }
            });
            return combinedRewards.Values.ToList();
        }

        internal IEnumerator StartEvent()
        {
            ResetEvent();
            var nextState = new BattlePassStateActive(this);
            ChangeState(nextState);
            SetStateExpireTime(GetExpirationTime());

            var checkpointReward = new CheckPointReward()
            {
                CheckPointIndex = 0,
                TotalKeysCount = 0,
            };
            PendingRewards.List.Add(checkpointReward);
            PendingRewardsJson.SetValue(JsonUtility.ToJson(PendingRewards));
            BonusBankPendingReward.SetValue(0);

            LastPlayedDate.SetValue(CurrentTime.ToUnixTimeSeconds());
            yield return CurrentState.ShowMainView();
        }
        
        private void ResetEvent()
        {
            KeysCount.SetValue(0);
            KeysCountForCheckPoint.SetValue(0);
            KeysCountForBonusBank.SetValue(0);
            CheckPointIndex.SetValue(1);
            BonusBankPendingReward.SetValue(0);
            BonusBankCheckpointIndex.SetValue(0);
            
            HasGoldPass.SetValue(false);
            LifeSystem.ResetExtraLivesBooster();
            
            PendingRewards.List.Clear();
            PendingRewardsJson.SetValue(JsonUtility.ToJson(PendingRewards));
            LastSeenCheckPointIndex.SetValue(0);
            LastSeenCheckPointKeyCount.SetValue(0);

            RemoveSeasonalFrame();
        }

        internal void ChangeToInActive()
        {
            var inactiveState = new BattlePassStateInactive(this);
            ChangeState(inactiveState);
            ResetEvent();
            SaveUserData(new BattlePassUserData());
            // if (GetTheme().IsNull)
            // SetStateExpireTime(GetExpirationTime());
        }

        internal void ChangeToInvitePending()
        {
            var newState = new BattlePassStateInvitePending(this);
            ChangeState(newState);
            ResetEvent();
            BattlePassThemesConfig.EventStarted();
            SetStateExpireTime(GetExpirationTime());
        }

        private void ChangeToUpdateGame()
        {
            var newState = new BattlePassStateUpdateGame(this);
            ChangeState(newState);

            if (BattlePassButton != null)
            {
                BattlePassButton.gameObject.SetActive(false);
            }
        }
                
        private void GiveSpecialFrame()
        {
            /*var frameData = UserProfileAvatars.GetFrameByType(FrameType.BattlePass);
            UserProfile.AddFrame(frameData.Item2);
            
            GoldPassPurchased?.Invoke(FrameType.BattlePass);*/
        }

        private void RemoveSeasonalFrame()
        {
            /*var frameData = UserProfileAvatars.GetFrameByType(FrameType.BattlePass);
            UserProfile.SetFrameId(0);
            UserProfile.RemoveFrame(frameData.Item2);*/
        }

        internal void GameUpdated()
        {
            var newState = new BattlePassStateInvitePending(this);
            ChangeState(newState);
            ResetEvent();
            SetStateExpireTime(GetExpirationTime());
        }
        
        #endregion

        #region Debug Methods

        [Title("Debug Methods")]
        
        [Button]
        private void DebugPrintCurrentState()
        {
            Debug.LogError($"Current State: {CurrentState}");
        }
        
        [Button]
        public void DebugExpireState()
        {
            int nowUnix = CurrentTime.ToUnixTimeSeconds();
            SetStateExpireTime(nowUnix + 10);
            LastPlayedDate.SetValue(0);
        }

        [Button]
        public void DebugLevelComplete()
        {
            IncrementStreak();
        }

        [Button]
        public void DebugCompleteStages()
        {
            KeysCount.SetValue(500);
            KeysCountForCheckPoint.SetValue(500);
            IncrementStreak();
            KeysCount.ApplyChange(CurrentCheckPoint.KeysCount-1);
            KeysCountForCheckPoint.ApplyChange(CurrentCheckPoint.KeysCount-1);
        }

        [Button]
        public void DebugFillBonusBank()
        {
            if (!HasPremiumPass) return; 
            
            BonusBankPendingReward.SetValue(BattlePassRemoteConfig.BonusBankMaxReward);
            KeysCountForBonusBank.SetValue(0);
        }

        [Button]
        public void DebugCompleteBonusBankIteration()
        {
            if (!HasPremiumPass || !HasCompletedAllStages) return;

            var requiredLevels = BattlePassRemoteConfig.BonusBankKeysPerStep - KeysCountForBonusBank.GetValue();
            for (int i = 0; i < requiredLevels; i++)
            {
                IncrementBonusBank();
            }
        }

        [Button]
        public void DebugBuyGoldPass()
        {
            BoughtGoldPass();
        }

        public void DebugResetLastDate()
        {
            LastPlayedDate.ResetToDefaultValue();
        }
        
        #endregion
        
        #region Purchase Methods

        public void PurchaseSuccess(IAPItem iAPItem)
        {
            try
            {
                if (_purchaseListener == null) // Buying from main view
                {
                    var rewardOptions = new RewardOptions
                    {
                        IAPItem = (StoreIAPItem)iAPItem,
                        Feature = Feature.BattlePass
                    };
                    RewardServiceProvider.RewardManager.GiveReward(rewardOptions);
                }
                
                if (_iAPView != null)
                {
                    _iAPView.Hide();
                    _iAPView = null;
                }

                if (MainView != null)
                {
                    MainView.PostActivatePremiumPass();
                }

                if (_purchaseListener != null)
                    _purchaseListener.PurchaseSuccess(iAPItem);
                
                if (_purchaseSuccessCallback != null)
                    _purchaseSuccessCallback?.Invoke();
                
                _purchaseListener = null;
                _purchaseSuccessCallback = null;
            }
            catch (Exception e)
            {
                BoughtGoldPass();
                
                Debug.LogError($"[ERR][BattlePassSystem] PurchaseSuccess: {e.Message} | {e.StackTrace}");
            }
        }

        public void PurchaseFail(IAPItem iAPItem)
        {
            if (_iAPView != null)
            {
                _iAPView.SetPurchaseOverlayState(false);
            }
            
            if (_purchaseListener != null && iAPItem != null)
            {
                _purchaseListener.PurchaseFail(iAPItem);
            }

            _purchaseSuccessCallback = null;
            _purchaseListener = null;
        }

        #endregion
        
        #region IFrameSource

        //FrameInfo IFrameSource.GetFrame() => BattlePassThemesConfig.GetSeasonalFrame();
        //GraphView.FrameType IFrameSource.FrameType => FrameType.BattlePass;

        //bool IFrameSource.IsEventActive => !GetTheme().IsNull;

        #endregion
        
        #region Data Classes
        
        [Serializable]
        public class BattlePassCheckPoint
        {
            public int KeysCount;
            public List<LiveOpsRewardItem> FreeRewardsList;
            public List<LiveOpsRewardItem> PaidRewardsList;
        }

        [Serializable]
        public class CheckPointReward
        {
            public int TotalKeysCount;
            public int CheckPointIndex;
            public bool HasFreeRewards = true;
            public bool HasPaidRewards = true;
        }
        
        [Serializable]
        public class RewardsList
        {
            public List<CheckPointReward> List;
        }
        
        #endregion
    }
}