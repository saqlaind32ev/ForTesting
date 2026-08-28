using System;
using System.Collections;
using Analytics;
using CustomerSupport;
using UnityEngine;

using Haptics;
using LiveOps;
using MainMenu;
using Mindstorm.Store;
using Mindstorm.Variables;
using Sounds;
using StateMachine;
using TMPro;
using UI;
using Utilities;

namespace ApplicationFlow
{
    [CreateAssetMenu(fileName = "SplashState", menuName = "State Machine/SplashState")]
    public class SplashState : AppState
    {
        [Header("State Variables")]
        [SerializeField] private AppState NextState;
        
        [Header("Variables")]
        [SerializeField] private DBBool MusicEnabled;
        [SerializeField] private DBBool SoundEnabled;
        [SerializeField] private DBBool HapticsEnabled;
        
        [Header("Objects")]
        [SerializeField] private GameState GameState;
        [SerializeField] private AnalyticsSystem AnalyticsSystem;
        [SerializeField] private BackgroundSounds BackgroundSounds;
        [SerializeField] private MainMenuState MainMenuState;
        [SerializeField] private IAPStore IAPStore;
        [SerializeField] private LiveOpsSystem LiveOpsSystem;
        [SerializeField] private MainMenuConfig MainMenuConfig;
        [SerializeField] private HelioCustomerSupport HelioCustomerSupport;

        [Header("Other References")] 
        [SerializeField] private TMP_FontAsset MainFontAsset;
        
        [NonSerialized] private float _fetchStartTime;

        #region Properties

        public override bool CanAddMinWaitTime => true;

        #endregion
        
        public override IEnumerator Init(IAppState listener, AppState prevState)
        {
            yield return base.Init(listener, prevState);
            yield return null;
            
            SoundSettings.Initialize(BackgroundSounds, MusicEnabled, SoundEnabled);
            HapticsSystem.Initialize(HapticsEnabled);
            UsernameValidator.Initialize(MainFontAsset);
            
            AnalyticsSystem.Init();
            LiveOpsSystem.SplashStateInit();
            HelioCustomerSupport.Init();
            var isMainMenuUnlocked = MainMenuConfig.IsMainMenuUnlocked;
            _listener.ChangeState(this, isMainMenuUnlocked ? NextState : GameState);
            
            IAPStore.Initialize(null);
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
        }

        public override IEnumerator Exit()
        {
            yield return base.Exit();
            SceneLoader.UnloadScene(0);
        }
    }
}
