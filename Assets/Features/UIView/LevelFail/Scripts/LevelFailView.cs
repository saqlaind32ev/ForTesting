using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Sounds;
using Gameplay;
using Lives;

namespace UI
{
    public class LevelFailView : UIView
    {
        [Header("UI Refs")] 
        [SerializeField] private GameObject LimitedLivesObject;
        [SerializeField] private GameObject InfiniteLivesObject;
        
        [Header("Buttons")]
        [SerializeField] private Button RestartButton;
        [SerializeField] private Button HomeButton;
        
        [Header("Objects")]
        [SerializeField] private SoundSystem SoundSystem;
        [SerializeField] private LifeSystem LifeSystem;
        
        #region Private Variables

        private Sequence _sequence;
        
        private static LevelFailView _loadedPrefab;

        #endregion
        
        #region Monocalls

        private void OnEnable()
        {
            RestartButton.onClick.AddListener(OnRestartButtonPressed);
            HomeButton.onClick.AddListener(OnHomeButtonPressed);
        }

        private void OnDisable()
        {
            RestartButton.onClick.RemoveListener(OnRestartButtonPressed);
            HomeButton.onClick.RemoveListener(OnHomeButtonPressed);
            _sequence?.Kill();
        }

        #endregion
        
        #region Public Functions

        public static LevelFailView Create(IGameLoop listener, bool isMainMenuUnlocked)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<LevelFailView>("LevelFailView");
            }
            
            var levelFailView = Instantiate(_loadedPrefab);
            levelFailView.Initialize(listener, isMainMenuUnlocked);
            
            return levelFailView;
        }

        #endregion
        
        #region Private Functions

        private void Initialize(IGameLoop listener, bool isMainMenuUnlocked)
        {
            base.Init(listener);
            HomeButton.gameObject.SetActive(isMainMenuUnlocked);
            
            LimitedLivesObject.SetActive(!LifeSystem.IsInfiniteLivesBoosterActive);
            InfiniteLivesObject.SetActive(LifeSystem.IsInfiniteLivesBoosterActive);
            
            SoundSystem.PlayFailSound();
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnRestartButtonPressed()
        {
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            _listener?.LevelRestart();
            Hide(false);
        }

        private void OnHomeButtonPressed()
        {
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            _listener?.GoToMainMenu();
        }
        
        #endregion
    }
}