using System;
using System.Collections;
using Analytics;
using Catalog;
using DG.Tweening;
using UnityEngine;
using Gameplay;
using LiveOps;
using Lives;
using MainMenu;
using QualitySettings;
using Mindstorm.Events;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;
using Monetization;
using Sirenix.OdinInspector;
using Sounds;
using StateMachine;
using UI;
using Utilities;

namespace ApplicationFlow
{
    [CreateAssetMenu(fileName = "GameState", menuName = "State Machine/GameState")]
    public class GameState : AppState, IGameLoop
    {
        [Header("State Variables")]
        [SerializeField] protected int ScenceIndex = 1;
        [SerializeField] protected AppState MainMenuState;
        
        [Header("Events")]
        [SerializeField] private GameEvent LevelFailedGameEvent;
        [SerializeField] private GameEvent LevelCompletedGameEvent;

        [Header("Objects")] 
        [SerializeField] private FirebaseRemoteData FirebaseRemoteData;
        [SerializeField] private LifeSystem LifeSystem;
        [SerializeField] private InterstitialSystem InterstitialSystem;
        [SerializeField] private BannerAdSysyem BannerAdSystem;
        [SerializeField] private QualitySettingsSystem QualitySettingsSystem;
        [SerializeField] private InAppReview InAppReview;
        [SerializeField] private BackgroundSounds BackgroundSounds;
        [SerializeField] private DBInt Level;
        [SerializeField] private DBBool IsLevelComplete;
        [SerializeField] private StoreSystem StoreSystem;
        [SerializeField] private LiveOpsSystem LiveOpsSystem;
        [SerializeField] private FspSystem FspSystem;
        [SerializeField] private MainMenuConfig MainMenuConfig;
        
        [Header("Prefabs")] 
        [SerializeField] private GameLoop GameLoopPrefab;
        
        [NonSerialized] private bool _loadingCompleted;
        [NonSerialized] private GameLoop _gameLoop;
        [NonSerialized] private UIView _currentView;
        
        public static bool FirstLevelStart = true;
        
        #region Protected Methods
        
        public bool Restart()
        {
            _listener.ChangeState(this, this);
            return true;
        }

        #endregion
        
        #region Public Methods
        
        public override IEnumerator Init(IAppState listener, AppState prevState)
        {
            if (prevState != this)
            {
                _loadingCompleted = false;
                Loading.Init();
                Loading.LoadingCompleted += OnLoadingCompleted;
                yield return SceneLoader.LoadWithMinTime(ScenceIndex, MinWaitTime);
                yield return new WaitUntil(() => _loadingCompleted);
            }

            yield return base.Init(listener, prevState);
            yield return Reset();
            
            QualitySettingsSystem.ApplyInGameQualitySettings();
            _gameLoop = FindObjectOfType<GameLoop>();
            if (_gameLoop != null)
            {
                var isLevelRestart = prevState == this;
                if (isLevelRestart)
                {
                    _gameLoop.GameStateStarted(this);
                }
                
                var delay = isLevelRestart ? 0 : 0.5f;

                var difficulty = _gameLoop.GetLevelDifficulty();
                if (ShowLevelDifficultyView(difficulty))
                    delay += 2f;
                
                DOVirtual.DelayedCall(delay, () =>
                {
                    _gameLoop.ShowGameHudViewLevelStart(FirstLevelStart);
                });
            }
            BannerAdSystem.Show("gameplay");
            InAppReview.LoadRequestInfo();

            FirstLevelStart = false;
            BackgroundSounds.Init(false);
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            GlobalView.SetButtonStatus(false);
            if (SoundSettings.IsMusicEnabled)
                BackgroundSounds.PlayBackgroundMusic();
        }

        private IEnumerator Reset()
        {
            if (_gameLoop != null)
            {
                yield return _gameLoop.Cleanup();
            }
            
            _gameLoop = null;
            yield return null;
        }
        
        public override IEnumerator Exit()
        {
            yield return Reset();
            yield return base.Exit();
            SceneLoader.UnloadScene(ScenceIndex);
        }

        private void GoToMainMenu()
        {
            if (MainMenuConfig.IsMainMenuUnlocked)
            {
                _currentView = null;
                BannerAdSystem.Hide();
                _gameLoop?.GameStateExited();
                BackgroundSounds.StopBackgroundMusic();
                _listener.ChangeState(this, MainMenuState);
            }
            else
            {
                Restart();
            }
        }

        #endregion

        #region Private Functions
        
        private void OnLoadingCompleted()
        {
            _loadingCompleted = true;
            Loading.LoadingCompleted -= OnLoadingCompleted;
        }
        
        private void TryShowInter(string placement, Action<bool> callback)
        {
            Feedbacks.Instance.StartCoroutine(InterstitialMainMenuCoroutine(placement, callback));
        }
        
        private IEnumerator InterstitialMainMenuCoroutine(string placement,Action<bool> callback)
        {
            yield return InterstitialSystem.Show(placement, callback);
        }

        private void HideExistingView()
        {
            if (_currentView != null) _currentView.Hide();
        }

        private void AddView(UIView view)
        {
            if (_currentView != null) _currentView.Hide();
            _currentView = view;
        }

        private bool ShowLevelDifficultyView(DifficultyLevel difficulty)
        {
            bool isHardLevel = difficulty == DifficultyLevel.Hard;
            bool isSuperHardLevel = difficulty == DifficultyLevel.SuperHard;

            var isDifficultLevel = isHardLevel || isSuperHardLevel;

            if (isDifficultLevel)
                LevelDifficultyView.Create(this, isHardLevel, isSuperHardLevel);
            
            return isDifficultLevel;
        }

        #endregion
       
        #region IGameLoop

        void IGameLoop.GameplayQuit(int score)
        {
           
        }

        void IGameLoop.Revive()
        { 
            if (SoundSettings.IsMusicEnabled) 
                BackgroundSounds.PlayBackgroundMusic();
            
            AnalyticsSystem.OnLevelRevived?.Invoke();
        }

        bool IGameLoop.CanSave()
        {
            return true;
        }

        void IGameLoop.AppOpen()
        {
           
        }

        void IGameLoop.AppQuit()
        {
            
        }
        
        void IGameLoop.LevelStarted(bool isResume)
        {
            _isLevelFailed = false;
           AnalyticsSystem.OnLevelStarted?.Invoke();
        }

        [Button]
        void IGameLoop.Complete(int score)
        {
            AnalyticsSystem.OnLevelCompleted?.Invoke();
            _gameLoop.HideHud();
            HideExistingView();
            BackgroundSounds.StopBackgroundMusic();
            LiveOpsSystem.PreLevelComplete();
            LevelCompleteView.Create(this);
            InAppReview.TriggerInAppRatingFlow();
            Level.ApplyChange(1);
            LevelCompletedGameEvent?.Invoke();
            IsLevelComplete.SetValue(true);
            FirebaseRemoteData.FetchDataAsync();
            LiveOpsSystem.PostLevelComplete();
        }

        [NonSerialized] private bool _isLevelFailed = false;
        [Button]
        void IGameLoop.Fail()
        {
            _isLevelFailed = true;
            BackgroundSounds.StopBackgroundMusic();
            LiveOpsSystem.LevelFail();
            LevelFailView.Create(this, MainMenuConfig.IsMainMenuUnlocked);
            LevelFailedGameEvent?.Invoke();
            AnalyticsSystem.OnLevelFailed?.Invoke();
        }

        void IGameLoop.OutOfSlots()
        {
            HideExistingView();
        }

        void IGameLoop.LevelRestart()
        {
            if (LifeSystem.HasLife)
            {
                Restart();
            }
            else
            {
                TryOPenRefillLives();
            }
        }

        private void TryOPenRefillLives()
        {
            ((IGameLoop)this).OpenRefillLivesView((flag)=>
            {
                if (flag)
                {
                    Restart();
                    return;
                }
                
                if(_isLevelFailed)
                {
                    LevelFailView.Create(this, MainMenuConfig.IsMainMenuUnlocked);
                }
            });
        }
        
        void IGameLoop.LevelCompleteNextButton()
        {
            var placement = "level_complete";
            TryShowInter(placement,(adShown) =>
            {
                if (adShown)
                {
                    FspSystem.HasSeenInter();
                }
                
                GoToMainMenu();
            });
            
        }

        void IGameLoop.GoToMainMenu(bool abandon)
        {
            if (abandon)
            {
                LiveOpsSystem.LevelAbandon();
                AnalyticsSystem.OnLevelAbandoned?.Invoke("main_menu");
            }
            
            GoToMainMenu();
        }

        void IGameLoop.AddView(UIView view)
        {
            AddView(view);
        }

        void IGameLoop.CloseView(UIView view, bool resumeGameplay)
        {
            if (view == _currentView) _currentView = null;
        }
        
        public bool IsAnyViewOpened()
        {
            return _currentView != null;
        }
        
        void IGameLoop.OpenInGameSettingsView()
        {
            InGameSettingsView.Create(this, MainMenuConfig.IsMainMenuUnlocked);
        }

        void IGameLoop.OpenRefillLivesView(Action<bool> callback)
        {
            RefillLivesView.Create(this, null, callback);
        }

        void IGameLoop.CloseRefillLivesView(ViewCloseReason reason)
        {
            if (reason == ViewCloseReason.Restart)
                Restart();
        }

        void IGameLoop.OpenStore(StoreOpenSource source, Action callback)
        {
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None, true);
            StoreSystem.ShowStore(source, null, () =>
            {
                GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
                callback?.Invoke();
            });
        }
        
        void IGameLoop.OpenLoseLifeView(bool isRestart)
        {
            LoseLifeView.Create(this, isRestart);
        }
        
        #endregion
    }
    
    public enum ViewCloseReason
    {
        None,
        Close,
        Refill,
        Fail,
        Reset,
        Revive,
        Home,
        Abandon,
        Restart,
    }
}
