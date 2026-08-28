using System;
using ApplicationFlow;
using Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class InGameSettingsView : UIView
    {
        [Header("UI Refs")] 
        [SerializeField] private Button RestartButton;
        [SerializeField] private Button HomeButton;
        [SerializeField] private Button ResumeButton;
        [SerializeField] private Button CloseButton;
        [SerializeField] private TextMeshProUGUI VersionText;

        private static InGameSettingsView _loadedPrefab;

        private IGameLoop _listener;

        #region Mono

        private void OnEnable()
        {
            RestartButton.onClick.AddListener(OnRestartButtonPressed);
            HomeButton.onClick.AddListener(OnHomeButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
            ResumeButton.onClick.AddListener(OnCloseButtonPressed);
        }

        private void OnDisable()
        {
            RestartButton.onClick.RemoveListener(OnRestartButtonPressed);
            HomeButton.onClick.RemoveListener(OnHomeButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            ResumeButton.onClick.RemoveListener(OnCloseButtonPressed);
        }

        #endregion

        #region Public Methods

        public static InGameSettingsView Create(IGameLoop listener, bool isMainMenuUnlocked)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<InGameSettingsView>("InGameSettingsView");
            }

            var inGameSettings = Instantiate(_loadedPrefab);
            inGameSettings.Initialize(listener, isMainMenuUnlocked);

            return inGameSettings;
        }

        #endregion

        #region Private Methods

        private void Initialize(IGameLoop listener, bool isMainMenuUnlocked)
        {
            base.Init(listener);
            _listener = listener;
            VersionText.text = $"v{Application.version}";
            HomeButton.gameObject.SetActive(isMainMenuUnlocked);
        }

        #endregion

        #region Callbacks

        private void OnRestartButtonPressed()
        {
            _listener?.OpenLoseLifeView(true);
            Hide(false);
        }

        private void OnHomeButtonPressed()
        {
            _listener?.OpenLoseLifeView(false);
            Hide(false);
        }

        private void OnCloseButtonPressed()
        {
            Hide();
        }

        #endregion

    }
}