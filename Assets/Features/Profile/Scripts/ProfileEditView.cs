using System.Collections.Generic;
using MainMenu;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Profile
{
    public class ProfileEditView : UIView, IProfileView
    {
        [Header("UI References")] 
        [SerializeField] private Button SaveButton;
        [SerializeField] private Button EditButton;
        [SerializeField] private Button CloseButton;
        [SerializeField] private TextMeshProUGUI UsernameText;
        [SerializeField] private List<ProfileEditTabButton> TabButtons;
        
        [Header("User Profile")]
        [SerializeField] private Image UserAvatarImage;
        [SerializeField] private Image UserFrameImage;
        
        [Header("Selection Views")]
        [SerializeField] private AvatarSelectionView AvatarPanelView;
        [SerializeField] private FrameSelectionView FramePanelView;
        
        [Header("Objects")]
        [SerializeField] private UserProfile UserProfile;
        [SerializeField] private UserProfileAvatars UserProfileAvatars;

        #region Private Variables

        private ProfileEditTabButton _selectedTab;
        private UserProfileSelectionItem _selectedProfileItem;
        private int _selectedAvatarId;
        private int _selectedFrameId;
        
        private static ProfileEditView _loadedPrefab;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            SaveButton.onClick.AddListener(OnSaveButtonPressed);
            EditButton.onClick.AddListener(OnEditButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }

        private void OnDisable()
        {
            SaveButton.onClick.RemoveListener(OnSaveButtonPressed);
            EditButton.onClick.RemoveListener(OnEditButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
        }

        #endregion

        #region Public Functions

        public static ProfileEditView Create(IMainMenuView listener)
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<ProfileEditView>("ProfileEditView");
            }

            var profileEditView = Instantiate(_loadedPrefab);
            profileEditView.Initialize(listener);

            return profileEditView;
        }

        #endregion

        #region Private Functions

        private void Initialize(IMainMenuView listener)
        {
            base.Init(listener);
            
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            
            _selectedAvatarId = UserProfile.AvatarId;
            _selectedFrameId = UserProfile.FrameId;
            
            SetupUserProfile();
            SetupPanels();
            SetupTabButtons();
        }

        private void SetupUserProfile()
        {
            UserAvatarImage.sprite = UserProfileAvatars.GetAvatarSprite(UserProfile.AvatarId);
            UserFrameImage.sprite = UserProfileAvatars.GetFrameSprite(UserProfile.FrameId);
            UsernameText.text = UserProfile.UserName;
        }

        private void SetupPanels()
        {
            AvatarPanelView.Init(this, UserProfile.AvatarId);
            FramePanelView.Init(this, UserProfile.FrameId);
        }

        private void SetupTabButtons()
        {
            for (int i = 0; i < TabButtons.Count; i++)
            {
                TabButtons[i].Init(this, i == 0);
            }
            SelectTabButton(TabButtons[0]);
        }

        private void UpdateSelectionView()
        {
            if (_selectedTab == null) return;
            
            var tabType = _selectedTab.ProfileTab;
            AvatarPanelView.gameObject.SetActive(tabType == ProfileEditTabType.Avatars);
            FramePanelView.gameObject.SetActive(tabType == ProfileEditTabType.Frames);
            
            if (tabType == ProfileEditTabType.Avatars) AvatarPanelView.ScrollToNewItemsSequence();
            if (tabType == ProfileEditTabType.Frames) FramePanelView.ScrollToNewItemsSequence();
        }

        private void UpdateUserAvatar()
        {
            UserAvatarImage.sprite = UserProfileAvatars.GetAvatarSprite(_selectedAvatarId);
        }
        
        private void UpdateUserFrame()
        {
            UserFrameImage.sprite = UserProfileAvatars.GetFrameSprite(_selectedFrameId);
        }

        private void SelectTabButton(ProfileEditTabButton tabButton)
        {
            if (_selectedTab == tabButton) return;
            
            if (_selectedTab != null) _selectedTab.DeselectButton();
            _selectedTab = tabButton;
            _selectedTab.SelectButton();
            UpdateSelectionView();
        }
        
        private void UpdateUsername()
        {
            UsernameText.text = UserProfile.UserName;
        }

        #endregion
        
        #region IProfileView Implementation

        void IProfileView.SelectTab(ProfileEditTabButton tabButton)
        {
            SelectTabButton(tabButton);
        }

        void IProfileView.UpdateAvatar(UserProfileSelectionItem profileItem)
        {
            _selectedAvatarId = profileItem.Index;
            UpdateUserAvatar();
        }
        
        void IProfileView.UpdateFrame(UserProfileSelectionItem profileItem)
        {
            _selectedFrameId = profileItem.Index;
            UpdateUserFrame();
        }

        bool IProfileView.HasNewItems(ProfileEditTabType tabType)
        {
            switch (tabType)
            {
                case ProfileEditTabType.Avatars:
                    return UserProfile.HasUnclaimedAvatars();
                case ProfileEditTabType.Frames:
                    return UserProfile.HasUnclaimedFrames();
                default:
                    return false;
            }
        }

        void IProfileView.MarkUnclaimedItemsAsClaimed(ProfileEditTabType tabType)
        {
            switch (tabType)
            {
                case ProfileEditTabType.Avatars:
                    AvatarPanelView.MarkUnclaimedItemsAsClaimed();
                    break;
                case ProfileEditTabType.Frames:
                    FramePanelView.MarkUnclaimedItemsAsClaimed();
                    break;
            }
        }

        #endregion

        #region Button Callbacks

        private void OnSaveButtonPressed()
        {
            UserProfile.SetUserData(UsernameText.text, _selectedAvatarId, _selectedFrameId);
            _mainMenuListener?.UpdateProfileButton();
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            Hide();
        }
        
        private void OnEditButtonPressed()
        {
            ChangeUsernameView.Create(UpdateUsername);
        }
        
        private void OnCloseButtonPressed()
        {
            _mainMenuListener?.UpdateProfileButton();
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            Hide();
        }

        #endregion
    }
}
