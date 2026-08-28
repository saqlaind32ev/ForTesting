using System;
using System.Collections;
using System.Collections.Generic;
using Features.ServerTime;
using UnityEngine;
using Sirenix.OdinInspector;
using LiveOps;
using Monetization;
using Mindstorm.Store;
using Mindstorm.Variables;
using Profile;

namespace PoolParty
{
    //[CreateAssetMenu(fileName = "PoolPartySystem", menuName = "Live Ops/Pool Party/PoolPartySystem")]
    public class PoolPartySystem : ScriptableObject
    {
        [Title("Data")]
        [Range(1, 100)] public int MaxUsers;
        public int MaxLevelsToComplete;
        public IAPReward IAPReward;

        [Title("Variables")]
        [SerializeField] private DBBool PoolPartyEventHasPendingRewards;
        [SerializeField] private DBInt GameLevel;
        [SerializeField] private DBInt PoolPartyEventState;
        [SerializeField] private DBInt PoolPartyEventUserCount;
        [SerializeField] private DBInt PoolPartyEventWinStreak;
        [SerializeField] private DBInt PoolPartyEventStreakCount;
        [SerializeField] private DBInt PoolPartyEventJoinedStreak;
        [SerializeField] private DBInt PoolPartyEventLifetimeWins;
        [SerializeField] private DBInt PoolPartyEventLifetimeJoins;
        [SerializeField] private DBInt PoolPartyEventLastSeenStreakCount;
        [SerializeField] private DBString PoolPartyEventEntitiesData;
        [SerializeField] private DBString PoolPartyEventUserDataJson;

        [Title("Objects")]
        [SerializeField] private UserProfileAvatars UserProfileAvatars;
        [SerializeField] private PoolPartyTimer PoolPartyTimer;
        [SerializeField] private PoolPartyRemoteConfig PoolPartyRemoteConfig;
        [SerializeField] private PoolPartyThemesConfig PoolPartyThemesConfig;

        #region NonSerialized Fields

        [NonSerialized] private bool _canUpdateJoinStreak;
        [NonSerialized] public bool CanShowLockedState = true;
        [NonSerialized] public ILiveOpsContext LiveOpsListener;
        [NonSerialized] public IGameEventButton GameEventButtonListener;
        [NonSerialized] public IPoolPartyMMButton ButtonListener;
        [NonSerialized] public MainMenu.IMainMenuView MainMenuListener;
        [NonSerialized] private PoolPartyState _currentEventState;
        [NonSerialized] private PoolPartyEntities _poolPartyEntities;
        [NonSerialized] private PoolPartyMacroState _currentSessionLastEventState;

        #endregion

        #region User Data

        public PoolPartyUserData UserData
        {
            get
            {
                var json = PoolPartyEventUserDataJson.GetValue();
                var userData = JsonUtility.FromJson<PoolPartyUserData>(json);
                if (userData == null)
                {
                    userData = new PoolPartyUserData();
                }

                return userData;
            }
        }

        private void ResetUserData()
        {
            var userData = new PoolPartyUserData();
            SaveUserData(userData);
        }

        public void SaveUserData(PoolPartyUserData userData)
        {
            var json = JsonUtility.ToJson(userData);
            PoolPartyEventUserDataJson.SetValue(json);
        }

        #endregion

        #region Public Methods/Properties

        public int UnlockLevel => PoolPartyRemoteConfig.MinLevel;

        public PoolPartyState CurrentEventState
        {
            get
            {
                if (_currentEventState == null)
                {
                    _currentEventState = PoolPartyStateFactory.LoadState(this);

                    // For first time
                    if (CurrentEventMacroState == PoolPartyMacroState.Inactive
                        && EndTime <= 0)
                    {
                        int endTime = IsEventDay ? CurrentTimeEpoch + 10 : NextEventStartTime;
                        SetStateEndTime(endTime);
                    }

                }

                return _currentEventState;
            }
        }

        public PoolPartyMacroState CurrentEventMacroState
        {
            get
            {
                return (PoolPartyMacroState)PoolPartyEventState.GetValue();
            }
        }

        public List<PoolPartyStep> PoolPartyEventSteps
        {
            get
            {
                return Data.PoolPartySteps;
            }
        }

        public PoolPartyRemoteData Data
        {
            get
            {
                return PoolPartyRemoteConfig.Config;
            }
        }

        public List<PoolPartyEntityData> Entities
        {
            get
            {
                if (_poolPartyEntities?.Entities == null)
                {
                    CreateEntities();
                }

                return _poolPartyEntities.Entities;
            }
        }

        public PoolPartyMacroState CurrentSessionLastEventState
        {
            get
            {
                return _currentSessionLastEventState;
            }
        }

        public bool IsFeatureEnabled
        {
            get
            {
                if (Data == null)
                {
                    return false;
                }

                return Data.IsEnabled;
            }
        }

        public bool CanAutoOpenView
        {
            get
            {
                if (!IsFeatureEnabled)
                {
                    return false;
                }

                return Data.CanAutoOpenViews;
            }
        }

        public bool IsEventDay
        {
            get
            {
                if (!IsFeatureEnabled)
                {
                    return false;
                }

                return PoolPartyTimer.IsEventDay(Data.ActiveDaysOfWeek);
            }
        }

        public bool IsStreakComplete
        {
            get
            {
                return CompletedLevels >= MaxLevelsToComplete;
            }
        }

        public bool IsCurrentStreakGreaterThanLastSeenStreak
        {
            get
            {
                return PoolPartyEventLastSeenStreakCount < CompletedLevels;
            }
        }

        public bool HasStateTimeExpired
        {
            get
            {
                return PoolPartyTimer.HasStateTimeExpired();
            }
        }

        public int RemainingLevels
        {
            get
            {
                return MaxLevelsToComplete - CompletedLevels;
            }
        }

        public int ActiveEventDuration
        {
            get
            {
                return Data.EventDuration;
            }
        }

        public int CoolDownDuration
        {
            get
            {
                return Data.CoolDownDuration;
            }
        }

        public int NextEventStartTime
        {
            get
            {
                return PoolPartyTimer.NextEventStartTime(Data.ActiveDaysOfWeek);
            }
        }

        public int EndTime
        {
            get
            {
                return PoolPartyTimer.StateEndTimeEpoch;
            }
        }

        public int TotalRewardAmount
        {
            get
            {
                return Data.RewardCoinsAmount;
            }
        }

        public int CurrentTimeEpoch
        {
            get
            {
                return PoolPartyTimer.CurrentTimeEpoch;
            }
        }

        public bool HasLevel
        {
            get
            {
                if (GameLevel >= Data.MinLevel &&
                    (GameLevel < Data.MaxLevel || Data.MaxLevel <= 0))
                {
                    return true;
                }

                return false;
            }
        }

        public bool HasPendingRewards
        {
            get
            {
                return PoolPartyEventHasPendingRewards.GetValue();
            }

            set
            {
                PoolPartyEventHasPendingRewards.SetValue(value);
            }
        }

        public bool IsEventAvailable
        {
            get
            {
                if (Data == null)
                {
                    return false;
                }

                return IsFeatureEnabled && HasLevel && IsEventDay;
            }
        }

        public bool CanShowMMIcon
        {
            get
            {
                var isInactiveAndExpired =
                    CurrentEventMacroState == PoolPartyMacroState.Inactive && HasStateTimeExpired;
                var isNotInactive = CurrentEventMacroState != PoolPartyMacroState.Inactive;
                return IsEventAvailable && (isInactiveAndExpired || isNotInactive);
            }
        }

        public int UserCount
        {
            get
            {
                return PoolPartyEventUserCount.GetValue();
            }
        }

        public int CompletedLevels
        {
            get
            {
                return PoolPartyEventStreakCount.GetValue();
            }

            private set
            {
                PoolPartyEventStreakCount.SetValue(value);
            }
        }

        public string GetDescriptionText
        {
            get
            {
                return CurrentEventState.GetDescription();

            }
        }

        public bool CanShowAsLocked
        {
            get
            {
                return CanShowLockedState && IsFeatureEnabled && IsEventDay && !HasLevel;
            }
        }

        public bool CanShowUnlockAnimation
        {
            get
            {
                return CanShowLockedState && IsFeatureEnabled && IsEventDay && HasLevel &&
                    UnlockLevel == GameLevel.GetValue() && LiveOpsListener != null &&
                    !LiveOpsListener.IsUnlocked(Feature.PoolParty);
            }
        }
        
        public string GetEventProgress => $"{CompletedLevels}/{MaxLevelsToComplete}";

        public bool IsEventActive => CurrentEventMacroState == PoolPartyMacroState.Active; 
        
        public bool IsEventFailed => CurrentEventMacroState == PoolPartyMacroState.Fail; 

        public void InitButtonListener(IGameEventButton gameEventBtnListener, IPoolPartyMMButton PoolPartyBtnListener)
        {
            GameEventButtonListener = gameEventBtnListener;
            ButtonListener = PoolPartyBtnListener;
            MainMenuInit();
        }

        public void Init()
        {
            PoolPartyRemoteConfig.Init();
            LoadEntities();
        }

        public void MainMenuInit()
        {
            UpdateCurrentSessionLastEventState(CurrentEventState.StateId);

            if (!GlobalTime.IsAvailable) return;

            CurrentEventState.MainMenuInit();
            HandleDailyJoinStreak();
        }

        public void SetStateEndTime(int time)
        {
            PoolPartyTimer.SetStateEndTime(time);
        }

        public void UpdateLastSeenStreakCount()
        {
            if (PoolPartyEventLastSeenStreakCount >= MaxLevelsToComplete
                || PoolPartyEventLastSeenStreakCount == CompletedLevels)
                return;
            
            PoolPartyEventLastSeenStreakCount.SetValue(CompletedLevels);
        }

        public void IncrementStreak()
        {
            if (CompletedLevels >= MaxLevelsToComplete) return;
            
            PoolPartyEventStreakCount.ApplyChange(1);
        }

        public void ChangeState(PoolPartyState newEventState)
        {
            if (CurrentEventState == newEventState) return;
            
            UpdateCurrentSessionLastEventState(CurrentEventState.StateId);

            PoolPartyEventState.SetValue(newEventState.StateId);
            _currentEventState = newEventState;
        }

        public void LevelFail()
        {
            if (!GlobalTime.IsAvailable) return;

            CurrentEventState.LevelFail();

            if (CurrentEventMacroState != PoolPartyMacroState.Inactive
                && CurrentEventMacroState != PoolPartyMacroState.Complete)
            {
                UpdateCurrentSessionLastEventState(CurrentEventState.StateId);
            }
        }

        public void LevelRevive()
        {
            if (!GlobalTime.IsAvailable) return;

            CurrentEventState.LevelRevive();
        }

        public void LevelComplete()
        {
            if (!GlobalTime.IsAvailable) return;

            CurrentEventState.LevelComplete();
        }

        public void LevelFailStart()
        {
            if (!GlobalTime.IsAvailable) return;

            CurrentEventState.LevelFailStart();
        }

        public void InviteAccepted()
        {
            if (!GlobalTime.IsAvailable) return;

            CreateEntities();
        }

        public void EventCompleted()
        {
            PoolPartyStateComplete nextState = new PoolPartyStateComplete(this);
            ChangeState(nextState);

            HasPendingRewards = true;
            PoolPartyEventWinStreak.ApplyChange(1);
            PoolPartyEventLifetimeWins.ApplyChange(1);
        }

        public void EventFailed()
        {
            PoolPartyEventWinStreak.SetValue(0);
        }

        public void JoinEvent()
        {
            ChangeToActive();
            PoolPartyEventLifetimeJoins.ApplyChange(1);

            if (_canUpdateJoinStreak)
            {
                _canUpdateJoinStreak = false;
                PoolPartyTimer.UpdateLastJoinDate();
                PoolPartyEventJoinedStreak.ApplyChange(1);
            }
        }

        public void RemoveEntitiesAtIndexes(List<int> indexes)
        {
            if (indexes.Count < 0) return;

            for (int i = 0; i < indexes.Count; i++)
            {
                if (indexes[i] < 0 || indexes[i] >= Entities.Count) continue;
                
                Entities.RemoveAt(indexes[i]);
            }
            
            PoolPartyEventEntitiesData.SetValue(JsonUtility.ToJson(_poolPartyEntities));
        }

        public void RemoveEntities(int count)
        {
            int index = Entities.Count - 1;
            
            for (int i = 0; i < count; i++)
            {
                if (index < 0) break;

                Entities.RemoveAt(index--);
            }
            
            PoolPartyEventEntitiesData.SetValue(JsonUtility.ToJson(_poolPartyEntities));
        }
        
        public void UpdateUserCount(int step)
        {
            if (step >= PoolPartyEventSteps.Count)
            {
                Debug.LogError($"[ERR][CQE] Step = {step} is greater than PoolPartyEventSteps = {PoolPartyEventSteps.Count}");
                return;
            }
            
            PoolPartyStep currentStepBalance = PoolPartyEventSteps[step];
            int remainingUserCount = UnityEngine.Random.Range(currentStepBalance.MinPlayers, currentStepBalance.MaxPlayers);

            PoolPartyEventUserCount.SetValue(remainingUserCount);
        }

        public void DivideEventRewardAmongWinners()
        {
            IAPReward.SetAmount(Data.RewardCoinsAmount / PoolPartyEventUserCount);
        }

        public bool MainMenuButtonTimeExpire()
        {
            return CurrentEventState.MainMenuButtonTimeExpire();
        }
        
        public void PlayUnlockEventAnimation(Action callback)
        {
            if (CanShowUnlockAnimation && GameEventButtonListener != null)
            {
                LiveOpsListener.MarkUnlocked(Feature.PoolParty);
                GameEventButtonListener.PlayUnlockAnimation(callback);
                return;
            }

            callback?.Invoke();
        }

        public PoolPartyThemesConfig.PoolPartyTheme GetTheme()
        {
            return PoolPartyThemesConfig.GetTheme();
        }
        
        #endregion

        #region Private Methods
        
        private void ResetStreak()
        {
            CompletedLevels = 0;
            PoolPartyEventUserCount.SetValue(MaxUsers);
            PoolPartyEventLastSeenStreakCount.SetValue(0);
            PoolPartyEventHasPendingRewards.SetValue(false);
        }

        private void UpdateCurrentSessionLastEventState(int stateID)
        {
            _currentSessionLastEventState = (PoolPartyMacroState)stateID;
        }

        private void CreateEntities()
        {
            int maxEntities = MaxUsers - 1;

            _poolPartyEntities = new PoolPartyEntities
            {
                Entities = new List<PoolPartyEntityData>(maxEntities)
            };

            for (int i = 0; i < maxEntities; i++)
            {
                PoolPartyEntityData entityData = 
                    new PoolPartyEntityData(
                        UserProfileAvatars.GetRandomAvatarId(),
                        UserProfileAvatars.GetRandomFrameId()
                        );

                Entities.Add(entityData);
            }

            PoolPartyEventEntitiesData.SetValue(JsonUtility.ToJson(_poolPartyEntities));
        }

        private void LoadEntities()
        {
            _poolPartyEntities =
                JsonUtility.FromJson<PoolPartyEntities>(PoolPartyEventEntitiesData.GetValue());
        }
        
        public bool CanShowMainMenuIcon()
        {
            if (!GlobalTime.IsAvailable) return false;

            return CurrentEventState.CanShowMainMenuIcon();
        }

        private void HandleDailyJoinStreak()
        {
            int daysSinceLastJoin = PoolPartyTimer.GetDaysSinceLastJoin();

            switch (daysSinceLastJoin)
            {
                case 0:
                    // Cannot increment join streak because it's same day
                    _canUpdateJoinStreak = false;
                    break;
                case 1:
                    // Consecutive day, can increment streak
                    _canUpdateJoinStreak = true;
                    break;
                case > 1:
                    // Reset streak
                    _canUpdateJoinStreak = true;
                    PoolPartyEventJoinedStreak.SetValue(0);
                    break;
            }
        }
        
        #endregion

        #region Internal Methods
        
        internal void ChangeToInActive()
        {
            PoolPartyStateInactive nextState = new PoolPartyStateInactive(this);

            ChangeState(nextState);
            ResetStreak();

            int endTime;

            if (CurrentSessionLastEventState == PoolPartyMacroState.Complete)
            {
                endTime = NextEventStartTime;
            }
            else
            {
                endTime = IsEventDay ? CurrentTimeEpoch + 10 : NextEventStartTime;
            }

            SetStateEndTime(endTime);
        }

        internal void ChangeToActive()
        {
            PoolPartyStateActive nextState = new PoolPartyStateActive(this);

            ChangeState(nextState);
            SetStateEndTime(nextState.Duration + CurrentTimeEpoch);
        }

        internal void ChangeToInvitePending()
        {
            PoolPartyStateInvitePending nextState = new PoolPartyStateInvitePending(this);

            ChangeState(nextState);
            ResetStreak();
            ResetUserData();
            SetStateEndTime(PoolPartyTimer.SecondsTillCurrentDayEnd);
            PoolPartyThemesConfig.EventStarted();
        }

        internal void ChangeToCooldown()
        {
            PoolPartyStateCooldown nextState = new PoolPartyStateCooldown(this);
            int nextTime = nextState.Duration + CurrentTimeEpoch;

            if (PoolPartyTimer.SecondsTillCurrentDayEnd < nextTime)
            {
                ChangeToInActive();
                SetStateEndTime(NextEventStartTime);
            }
            else
            {
                ChangeState(nextState);
                ResetStreak();
                SetStateEndTime(nextTime);
            }
        }

        #endregion

        #region IEnumerators

        public IEnumerator MainMenuStart(bool isLevelComplete)
        {
            if (!GlobalTime.IsAvailable) yield break;

            yield return CurrentEventState.MainMenuStart(isLevelComplete);
        }

        public IEnumerator AutoOpenView(bool isLevelComplete)
        {
            if (!GlobalTime.IsAvailable) yield break;

            yield return CurrentEventState.AutoOpenView(isLevelComplete);
        }

        public IEnumerator MainMenuEventBtn()
        {
            if (!GlobalTime.IsAvailable) yield break;

            yield return CurrentEventState.MainMenuEventBtn();
        }

        #endregion

        #region Analytics

        public int WinStreak => PoolPartyEventWinStreak.GetValue();
        
        public int JoinedStreak => PoolPartyEventJoinedStreak.GetValue();

        public int LifetimeWins => PoolPartyEventLifetimeWins.GetValue();

        public int LifetimeJoins => PoolPartyEventLifetimeJoins.GetValue();

        public string GetEventStatus()
        {
            /*if (!IsFeatureEnabled)
            {
                return GameEventsAnalyticStatus.EVENT_DISABLED;
            }

            if (!HasLevel)
            {
                return GameEventsAnalyticStatus.EVENT_USER_NOT_ELIGIBLE;
            }

            if (CurrentEventMacroState == PoolPartyEventMacroState.InvitePending)
            {
                if (UserData.InviteViewShown)
                {
                    return GameEventsAnalyticStatus.EVENT_INVITE_NOT_ACCEPTED;
                }
                else
                {
                    return GameEventsAnalyticStatus.EVENT_INVITE_PENDING;
                }
            }

            if (IsEventActive)
            {
                return GameEventsAnalyticStatus.EVENT_IN_PROGRESS;
            }

            if (CurrentEventMacroState == PoolPartyEventMacroState.Complete || (UserData.FinishViewShown && IsEventDay))
            {
                return GameEventsAnalyticStatus.EVENT_COMPLETED;
            }

            if (CurrentEventMacroState == PoolPartyEventMacroState.Fail || CurrentEventMacroState == PoolPartyEventMacroState.Cooldown)
            {
                return GameEventsAnalyticStatus.EVENT_FAILED;
            }

            if (!IsEventDay)
            {
                return GameEventsAnalyticStatus.EVENT_NOT_SCHEDULED;
            }

            return GameEventsAnalyticStatus.EVENT_EXPIRED;*/

            return "";
        }

        public int? GetLevelsToAccept()
        {
            var userData = UserData;
            if (userData.InviteViewShown)
            {
                return userData.LevelsToAccept;
            }

            return null;
        }

        #endregion

        #region Debug Methods

        [Title("Debug Options")]
        [Button(ButtonSizes.Large)]
        public void PrintCurrentState()
        {
            Debug.LogError($"Current State = {(PoolPartyMacroState) CurrentEventState.StateId}");
        }

        [Button(ButtonSizes.Large)]
        public void PrintCurrentSessionLastEventState()
        {
            Debug.LogError($"Current Session Last Event State = {CurrentSessionLastEventState}");
        }

        [Button(ButtonSizes.Large)]
        public void DebugExpireState()
        {
            SetStateEndTime(CurrentTimeEpoch + 10);
        }

        [Button(ButtonSizes.Large)]
        public void DebugLevelFail()
        {
            LevelFailStart();
        }
        
        [Button(ButtonSizes.Large)]
        public void DebugLevelComplete()
        {
            LevelComplete();
        }

        [Button(ButtonSizes.Large)]
        public void DebugEventComplete()
        {
            CompletedLevels = MaxLevelsToComplete;
            UpdateUserCount(MaxLevelsToComplete - 1);
            LevelComplete();
        }
        
        [Button(ButtonSizes.Large)]
        public void DebugChangeToInActiveState()
        {
            ChangeToInActive();
        }
        
        [Button(ButtonSizes.Large)]
        public void DebugChangeToCooldownState()
        {
            ChangeToCooldown();
        }
        
        [Button(ButtonSizes.Large)]
        public void DebugChangeToInvitePendingState()
        {
            ChangeToInvitePending();
        }

        [Button(ButtonSizes.Large)]
        public void DebugShowMatchMakingView()
        {
            if (Entities == null)
            {
                Debug.LogError("[INFO][CQES] No entities found, creating entities");
                CreateEntities();
            }

            CurrentEventState.ShowMatchMakingView(null);
        }

        [Button(ButtonSizes.Large)]
        public void DebugPrintNextEventStartTime()
        {
            Debug.LogError($"[INFO][CQES] Next event start time = " +
                $"{Core.Utils.CustomUtilities.TimeFromSecondsDoubleLetter(NextEventStartTime - PoolPartyTimer.CurrentTimeEpoch)}");
        }

        [Button(ButtonSizes.Large)]
        public void DebugPrintCurrentStateExpireTime()
        {
            Debug.LogError($"[INFO][CQES] Current state expire time = " +
                $"{Core.Utils.CustomUtilities.TimeFromSecondsDoubleLetter(EndTime - PoolPartyTimer.CurrentTimeEpoch)}");
        }

        #endregion
    }
}