using System;
using System.Collections;
using Core.ForceUpdate;
using MainMenu;
using UnityEngine;

using Monetization;
using QualitySettings;
using Sounds;
using UI;
using LiveOps;
using StateMachine;

namespace ApplicationFlow
{
    [CreateAssetMenu(fileName = "MainMenuState", menuName = "State Machine/MainMenuState")]
    public class MainMenuState : AppState
    {
        [Header("State Variables")]
        [SerializeField] protected int SceneIndex = 2;
        [SerializeField] protected AppState GameState;
        
        [Header("Objects")]
        [SerializeField] private QualitySettingsSystem QualitySettingsSystem;
        [SerializeField] private BackgroundSounds BackgroundSounds;
        [SerializeField] private StoreSystem StoreSystem;
        [SerializeField] private LiveOpsSystem LiveOpsSystem;
        [SerializeField] private ForceUpdateConfig ForceUpdateConfig;

        #region Private Variables

        [NonSerialized] private bool _loadingCompleted;
        [NonSerialized] private float _fetchStartTime;
        [NonSerialized] private UIView _currentView;
        [NonSerialized] private NavBarButtonType _currentNavBarButton;

        #endregion

        #region Public Methods

        public override IEnumerator Init(IAppState listener, AppState prevState)
        {
            LiveOpsSystem.Init();
            
            _listener = listener;
            _loadingCompleted = false;
            Loading.Init();
            Loading.LoadingCompleted += OnLoadingCompleted;
            var minWaitTime = GetMinWaitTime(prevState);
            yield return SceneLoader.LoadWithMinTime(SceneIndex, minWaitTime);
            
            yield return new WaitUntil(() => _loadingCompleted);
            yield return base.Init(listener, prevState);
            
            QualitySettingsSystem.ApplyMainMenuQualitySettings();
            
            BackgroundSounds.Init(true);
            if (SoundSettings.IsMusicEnabled)
                BackgroundSounds.PlayMenuMusic();
            
            ForceUpdateConfig.MainMenuStateEntered();
        }
        
        public override IEnumerator Exit()
        {
            LiveOpsSystem.MainMenuExit();
            BackgroundSounds.StopMenuMusic();
            
            yield return base.Exit();
            SceneLoader.UnloadScene(SceneIndex);
        }
        
        public void Play()
        {
            _listener.ChangeState(this, GameState);
        }
        
        #endregion

        #region Private Functions

        private float GetMinWaitTime(AppState state)
        {
            return state.CanAddMinWaitTime ? -1 : MinWaitTime;
        }
        private void OnLoadingCompleted()
        {
            _loadingCompleted = true;
            Loading.LoadingCompleted -= OnLoadingCompleted;
        }
        
        private void AddView(UIView view)
        {
            if (_currentView != null) Destroy(_currentView.gameObject);
            _currentView = view;
        }
        
        private void RemoveView()
        {
            _currentView = null;
        }

        #endregion
    }
}
