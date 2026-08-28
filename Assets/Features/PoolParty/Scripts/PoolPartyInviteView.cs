using System;
using UnityEngine;
using UnityEngine.UI;
using MainMenu;
using UI;

namespace PoolParty
{
    public class PoolPartyInviteView : PoolPartyPopup
    {
        private static PoolPartyInviteView _loadedPrefab;

        [Header("References")]
        [SerializeField] private Image TitleImage;
        [SerializeField] private Image ArtImage;
        [SerializeField] private Button JoinButton;
        [SerializeField] private Button CloseButton;
        
        private bool _eventJoined;
        private Action _inviteAcceptedCallback;
        private IMainMenuView _mainMenuViewListener;

        #region Public Methods

        public static PoolPartyInviteView Create(IMainMenuView listener, Action inviteAcceptedCallback)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<PoolPartyInviteView>("PoolPartyInviteView");
            }

            var poolPartyInviteView = Instantiate(_loadedPrefab);
            poolPartyInviteView.Init(listener, inviteAcceptedCallback);
            listener?.ViewOpened(poolPartyInviteView);

            return poolPartyInviteView;
        }

        #endregion

        #region Protected Methods

        protected override void PopupOnEnable()
        {
            base.PopupOnEnable();
            JoinButton.onClick.AddListener(OnJoinButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
            PoolPartySounds.PlayBackgroundMusic();
        }

        protected override void PopupOnDisable()
        {
            base.PopupOnDisable();
            JoinButton.onClick.RemoveListener(OnJoinButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            PoolPartySounds.StopSoundsAndMusic();
            _mainMenuViewListener?.ViewClosed();
        }

        #endregion

        #region Private Methods

        private void Init(IMainMenuView listener, Action inviteAcceptedCallback)
        {
            _mainMenuViewListener = listener;
            _inviteAcceptedCallback = inviteAcceptedCallback;
            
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

        #region Button Callbacks
        
        private void OnJoinButtonPressed()
        {
            LogUIInteraction("pool_party_invite_view", UIViewAction.button_press.ToString(), GetUIName(), "button", null);

            if (PoolPartySystem.CurrentEventState.StateId == (int)PoolPartyMacroState.InvitePending)
            {
                _eventJoined = true;
                PoolPartySystem.JoinEvent();
                _inviteAcceptedCallback?.Invoke();
            }

            base.OnCloseButtonPressed();
        }

        private void OnCloseButtonPressed()
        {
            base.OnCloseButtonPressed();
        }
        
        #endregion
    }
}