using DG.Tweening;
using MainMenu;
using Mindstorm.Variables;
using UnityEngine;
using UnityEngine.UI;

namespace Profile
{
    public class ProfileMMButton : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button Button;
        [SerializeField] private Image AvatarImage;
        [SerializeField] private Image FrameImage;
        [SerializeField] private GameObject NotificationIcon;
        
        [Header("Objects")]
        [SerializeField] private UserProfile UserProfile;
        [SerializeField] private UserProfileAvatars UserProfileAvatars;
        [SerializeField] private ProfileAnimationConfig AnimationConfig;

        [Header("Variables")] 
        [SerializeField] private DBBool HasSetInitialUsername;

        #region Private Variables

        private IMainMenuView _listener;
        private Sequence _impactSequence;

        #endregion

        #region Properties

        private bool HasUnclaimedItems => UserProfile.HasUnclaimedAvatars() || UserProfile.HasUnclaimedFrames();
        private bool HasUnseenItems => UserProfile.HasUnseenAvatars() || UserProfile.HasUnseenFrames();

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            Button.onClick.AddListener(OnButtonPressed);
        }

        private void OnDisable()
        {
            Button.onClick.RemoveListener(OnButtonPressed);
            _impactSequence?.Kill();
        }

        #endregion

        #region Public Functions

        public void Init(IMainMenuView listener)
        {
            _listener = listener;
            UpdateButton();
        }

        public void UpdateButton()
        {
            var hasNewItems = HasUnclaimedItems || HasUnseenItems;
            NotificationIcon.SetActive(hasNewItems);
            AvatarImage.sprite = UserProfileAvatars.GetAvatarSprite(UserProfile.AvatarId);
            FrameImage.sprite = UserProfileAvatars.GetFrameSprite(UserProfile.FrameId);
        }
        
        public void PlayImpactAnimation()
        {
            _impactSequence?.Kill();
            _impactSequence = DOTween.Sequence();
            
            _impactSequence.Append(transform.DOScale(AnimationConfig.ButtonScaleUp, AnimationConfig.ButtonScaleDuration));
            _impactSequence.Append(transform.DOScale(1f, AnimationConfig.ButtonScaleDuration));
            
            _impactSequence.OnComplete(() => transform.localScale = Vector3.one);
            _impactSequence.OnKill(() => transform.localScale = Vector3.one);
            
            _impactSequence.Play();
        }

        #endregion

        #region Button Callbacks

        private void OnButtonPressed()
        {
            if (HasSetInitialUsername) 
                ProfileEditView.Create(_listener);
            else
            {
                ChangeUsernameView.Create(() => ProfileEditView.Create(_listener));
            }
        }

        #endregion
    }
}