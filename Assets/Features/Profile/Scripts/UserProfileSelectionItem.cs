using DG.Tweening;
using Mindstorm.Variables;
using Sounds;
using UnityEngine;
using UnityEngine.UI;

namespace Profile
{
    public class UserProfileSelectionItem : MonoBehaviour
    {
        [Header("UI References")] 
        [SerializeField] private GameObject SelectedBorder;
        [SerializeField] private GameObject LockedObject;
        [SerializeField] private Image ItemImage;
        [SerializeField] private Button Button;
        [SerializeField] private GameObject NotificationIcon;
        
        [Header("Objects")]
        [SerializeField] private ProfileAnimationConfig AnimationConfig;
        [SerializeField] private UserProfileAvatars UserProfileAvatars;
        [SerializeField] private UserProfile UserProfile;
        [SerializeField] private SoundSystem SoundSystem;

        [Header("Variables")] 
        [SerializeField] private DBInt Level;

        #region Private Variables

        private ProfileInfo _itemInfo;
        private IProfileItemSelection _listener;
        private int _index;
        private Sequence _popupSequence;
        private Sequence _clickSequence;
        private bool _isNewItem;

        #endregion

        #region Properties

        public int Index => _index;
        public bool IsNewItem => _isNewItem;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            Button.onClick.AddListener(OnButtonPressed);
        }

        private void OnDisable()
        {
            Button.onClick.RemoveListener(OnButtonPressed);
            
            _popupSequence?.Kill();
            _clickSequence?.Kill();
        }

        #endregion

        #region Public Functions

        public void Init(IProfileItemSelection listener, int index, bool isSelected, ProfileInfo itemInfo)
        {
            _listener = listener;
            _itemInfo = itemInfo;
            _index = index;
            
            SetupUi();
            SetSelected(isSelected);
        }
        
        public void SetSelected(bool isSelected)
        {
            SelectedBorder.SetActive(isSelected);
        }

        public bool HasUnlocked()
        {
            switch (_itemInfo.ProfileInfoType)
            {
                case InfoType.Avatar:
                    return UserProfileAvatars.HasUnlockedAvatar(_index);
                case InfoType.Frame:
                    return UserProfileAvatars.HasUnlockedFrame(_index);
                default:
                    return false;
            }
        }

        public string GetUnlockingText()
        {
            switch (_itemInfo.UnlockingType)
            {
                case UnlockType.Level:
                    return "Unlocks at level " + _itemInfo.UnlockLevel;
                case UnlockType.SpecialUnlock:
                    return "Unlocked with " + _itemInfo.UnlockVariableName;
                default:
                    return "";
            }
        }

        public void NewItemPopupAnimation()
        {
            _popupSequence.Kill();
            _popupSequence = DOTween.Sequence();
            
            _popupSequence.Append(transform.DOScale(AnimationConfig.ItemScaleUp, AnimationConfig.ItemScaleDuration)
                .SetEase(AnimationConfig.ItemScaleUpEase));
            _popupSequence.Append(transform.DOScale(1.0f, AnimationConfig.ItemScaleDuration)
                .SetEase(AnimationConfig.ItemScaleDownEase));

            _popupSequence.OnKill(() => transform.localScale = Vector3.one);
            _popupSequence.OnComplete(() => transform.localScale = Vector3.one);
            
            _popupSequence.Play();
        }

        public void MarkItemAsSeen()
        {
            _isNewItem = false;
        }

        #endregion

        #region Private Functions

        private void SetupUi()
        {
            LockedObject.SetActive(!HasUnlocked());
            ItemImage.sprite = _itemInfo.ItemSprite;

            var isNew = false;
            switch (_itemInfo.ProfileInfoType)
            {
                case InfoType.Avatar:
                    isNew = UserProfile.IsUnclaimedAvatar(_index) || UserProfile.IsAvatarUnseen(_index);
                    break;
                case InfoType.Frame:
                    isNew = UserProfile.IsUnclaimedFrame(_index) || UserProfile.IsFrameUnseen(_index);
                    break;
            }
            NotificationIcon.SetActive(isNew);
            _isNewItem = isNew;
        }
        
        private void ButtonPressTween()
        {
            _clickSequence?.Kill();
            _clickSequence = DOTween.Sequence();
            
            var buttonTransform = Button.transform;
            
            _clickSequence.Append(buttonTransform.DOScale(Vector3.one * 0.85f, 0.15f).SetEase(Ease.OutSine));
            _clickSequence.Append(buttonTransform.DOScale(Vector3.one, 0.15f).SetEase(Ease.OutBack));
            
            _clickSequence.OnComplete(() => buttonTransform.localScale = Vector3.one);
            _clickSequence.OnKill(() => buttonTransform.localScale = Vector3.one);
            
            _clickSequence.Play();
        }

        private void PlayFeedbacks()
        {
            Haptics.HapticsSystem.PlayLightHaptic();
            SoundSystem.PlayButtonClickSound();
        }

        #endregion

        #region Button Callbacks

        private void OnButtonPressed()
        {
            if (SelectedBorder.activeSelf) return;
            
            PlayFeedbacks();
            ButtonPressTween();
            _listener?.SelectProfileItem(this);
        }

        #endregion
    }
}