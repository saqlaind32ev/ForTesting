using Sounds;
using UnityEngine;
using UnityEngine.UI;

namespace Profile
{
    public class ProfileEditTabButton : MonoBehaviour
    {
        [Header("Configuration")]
        [SerializeField] private ProfileEditTabType TabType;
        
        [Header("UI References")]
        [SerializeField] private Button Button;
        [SerializeField] private Image ButtonTopImage;
        [SerializeField] private Image ButtonBaseImage;
        [SerializeField] private Animator TabButtonAnimator;
        [SerializeField] private GameObject NotificationIcon;
        
        [Header("Button Sprites/Colors")]
        [SerializeField] private Sprite SelectedTopSprite;
        [SerializeField] private Sprite UnselectedTopSprite;
        [SerializeField] private Color SelectedBaseColor;
        [SerializeField] private Color UnselectedBaseColor;
        
        [Header("Objects")]
        [SerializeField] private SoundSystem SoundSystem;

        #region Private Variables

        private IProfileView _listener;
        
        private readonly int _animatorPress = Animator.StringToHash("IsPress");
        private readonly int _animatorRelease = Animator.StringToHash("IsRelease");

        #endregion

        #region Properties
        
        public ProfileEditTabType ProfileTab => TabType;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            Button.onClick.AddListener(OnButtonPressed);
        }

        private void OnDisable()
        {
            Button.onClick.RemoveListener(OnButtonPressed);
        }

        #endregion

        #region Public Functions

        public void Init(IProfileView listener, bool isSelected)
        {
            _listener = listener;
            if (isSelected) SelectButton();
            else DeselectButton();
        }

        public void SelectButton()
        {
            SetButtonVisuals(true);
            MarkUnclaimedItemsAsClaimed();
            TabButtonAnimator.SetTrigger(_animatorPress);
        }
        
        public void DeselectButton()
        {
            SetButtonVisuals(false);
            TabButtonAnimator.SetTrigger(_animatorRelease);
        }

        #endregion

        #region Private Functions

        private void SetButtonVisuals(bool isSelected)
        {
            var targetSprite = isSelected ? SelectedTopSprite : UnselectedTopSprite;
            var targetColor = isSelected ? SelectedBaseColor : UnselectedBaseColor;
            
            ButtonTopImage.sprite = targetSprite;
            ButtonBaseImage.color = targetColor;
            
            var hasNotification = !isSelected && _listener.HasNewItems(TabType);
            NotificationIcon.SetActive(hasNotification);
        }

        private void MarkUnclaimedItemsAsClaimed()
        {
            _listener?.MarkUnclaimedItemsAsClaimed(TabType);
        }

        #endregion
        
        #region Button Callbacks

        private void OnButtonPressed()
        {
            SoundSystem.PlayButtonClickSound();
            _listener?.SelectTab(this);
        }
        
        #endregion
    }

    public enum ProfileEditTabType
    {
        None,
        Avatars,
        Frames,
    }
}