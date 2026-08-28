using System;
using UnityEngine;
using UnityEngine.UI;
using UI;

namespace PoolParty
{
    public class PoolPartyCooldownView : PoolPartyPopup
    {
        private static PoolPartyCooldownView _loadedPrefab;

        [Header("References")]
        [SerializeField] private Image TitleImage;
        [SerializeField] private Image ArtImage;
        [SerializeField] private Button CloseButton;
        
        private Action _viewCloseCallback;
        private MainMenu.IMainMenuView _mainMenuViewListener;

        #region Public Methods/Properties

        public static PoolPartyCooldownView Create(MainMenu.IMainMenuView listener, Action viewCloseCallback)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<PoolPartyCooldownView>("PoolPartyCooldownView");
            }

            var poolPartyCooldownView = Instantiate(_loadedPrefab);
            poolPartyCooldownView.Init(listener, viewCloseCallback);
            listener?.ViewOpened(poolPartyCooldownView);

            return poolPartyCooldownView;
        }

        #endregion

        #region Private Methods

        private void Init(MainMenu.IMainMenuView listener, Action viewCloseCallback)
        {
            _mainMenuViewListener = listener;
            _viewCloseCallback = viewCloseCallback;
            
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            
            SetupTheme();
        }
        
        private void SetupTheme()
        {
            var theme = PoolPartySystem.GetTheme();
            TitleImage.sprite = theme.ThemeData.TitleSprite;
            ArtImage.sprite = theme.ThemeData.InviteViewSprite;
        }

        #endregion

        #region Protected Methods

        protected override void PopupOnEnable()
        {
            base.PopupOnEnable();
            PoolPartySounds.PlayBackgroundMusic();
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }

        protected override void PopupOnDisable()
        {
            base.PopupOnDisable();
            PoolPartySounds.StopSoundsAndMusic();
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
        }

        public override void OnCloseButtonPressed()
        {
            base.OnCloseButtonPressed();
            _mainMenuViewListener?.ViewClosed();
            _viewCloseCallback?.Invoke();
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
        }

        #endregion
    }
}