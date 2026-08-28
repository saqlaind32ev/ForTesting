using System;
using DG.Tweening;
using Mindstorm.Variables;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;
using Utilities;

namespace Profile
{
    public class ChangeUsernameView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TMP_InputField UsernameInputField;
        [SerializeField] private Button SaveButton;
        [SerializeField] private Button CloseButton;
        [SerializeField] private TextMeshProUGUI InvalidUsernameText;
        [SerializeField] private TextMeshProUGUI SaveButtonText;
        [SerializeField] private Image ButtonTopImage;
        [SerializeField] private Image ButtonBaseImage;
        [SerializeField] private CanvasGroup FloaterCanvasGroup;
        
        [Header("Objects")]
        [SerializeField] private UserProfile UserProfile;
        [SerializeField] private ProfileAnimationConfig AnimationConfig;

        [Header("Variables")] 
        [SerializeField] private DBBool HasSetInitialUsername;
        
        [Header("Button Sprites/Colors")]
        [SerializeField] private Sprite ValidTopSprite;
        [SerializeField] private Sprite InvalidTopSprite;
        [SerializeField] private Color ValidBaseColor;
        [SerializeField] private Color InvalidBaseColor;
        [SerializeField] private Material ValidTextMaterial;
        [SerializeField] private Material InvalidTextMaterial;
        
        public static readonly int MINIMUM_CHARACTERS = 3;

        #region Private Variables
        
        private Action _callback;
        private string _lastValidUsername;
        private Sequence _floaterSequence;

        private static ChangeUsernameView _loadedPrefab;

        #endregion

        #region Properties

        private bool HasValidUsernameLength => UsernameValidator.IsValidUsernameLength(UsernameInputField.text);
        private bool HasValidUsernameCharacters => UsernameValidator.IsValidUsernameCharacters(UsernameInputField.text);
        private bool HasAppropriateUsername => ProfanityCheck.IsValid(UsernameInputField.text);
        private bool HasValidUsername
        {
            get
            {
                if (!HasValidUsernameLength) return false;
                if (!HasValidUsernameCharacters) return false;
                if (!HasAppropriateUsername) return false;
                return true;
            }
        }

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            SaveButton.onClick.AddListener(OnSaveButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
            
            UsernameInputField.onValueChanged.AddListener(OnUsernameChanged);
        }

        private void OnDisable()
        {
            SaveButton.onClick.RemoveListener(OnSaveButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            
            UsernameInputField.onValueChanged.RemoveListener(OnUsernameChanged);
        }

        #endregion

        #region Public Functions

        public static ChangeUsernameView Create(Action callback)
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<ChangeUsernameView>("ChangeUsernameView");
            }

            var changeUsernameView = Instantiate(_loadedPrefab);
            changeUsernameView.Init(callback);
            
            return changeUsernameView;
        }

        #endregion

        #region Private Functions

        private void Init(Action callback)
        {
            _callback = callback;
            if (HasSetInitialUsername)
            {
                UsernameInputField.text = UserProfile.UserName;
            }
            SetButtonVisuals(HasValidUsername);
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
        }

        private void SetButtonVisuals(bool isEnabled)
        {
            ButtonTopImage.sprite = isEnabled ? ValidTopSprite : InvalidTopSprite;
            ButtonBaseImage.color = isEnabled ? ValidBaseColor : InvalidBaseColor;
            SaveButtonText.fontSharedMaterial = isEnabled ? ValidTextMaterial : InvalidTextMaterial;
        }
        
        private void Hide()
        {
            HasSetInitialUsername.SetValue(true);
            _callback?.Invoke();
            Destroy(gameObject);
        }

        private void FloaterSequence()
        {
            _floaterSequence?.Kill();
            _floaterSequence = DOTween.Sequence();
            
            FloaterCanvasGroup.gameObject.SetActive(true);
            var floaterTransform = FloaterCanvasGroup.transform;
            var originalPosition = floaterTransform.localPosition;
            
            _floaterSequence.Append(FloaterCanvasGroup.DOFade(1, AnimationConfig.InvalidUsernameFloaterDuration)
                .SetEase(AnimationConfig.InvalidUsernameFloaterEase));
            _floaterSequence.Join(floaterTransform.DOLocalMoveY(AnimationConfig.InvalidUsernameFloaterVerticalMovement, AnimationConfig.InvalidUsernameFloaterDuration)
                .SetEase(AnimationConfig.InvalidUsernameFloaterEase));

            _floaterSequence.AppendInterval(AnimationConfig.InvalidUsernameFloaterDelay);
            
            _floaterSequence.Append(FloaterCanvasGroup.DOFade(0, AnimationConfig.InvalidUsernameFloaterDisappearDuration));
            
            _floaterSequence.OnComplete(() =>
            {
                FloaterCanvasGroup.gameObject.SetActive(false);
                floaterTransform.localPosition = originalPosition;
            });

            _floaterSequence.OnKill(() =>
            {
                FloaterCanvasGroup.gameObject.SetActive(false);
                FloaterCanvasGroup.alpha = 0;
                floaterTransform.localPosition = originalPosition;
            });
            
            _floaterSequence.Play();
        }

        #endregion

        #region Callbacks

        private void OnSaveButtonPressed()
        {
            var userName = UsernameInputField.text;
            
            if (!HasValidUsernameCharacters)
            {
                InvalidUsernameText.gameObject.SetActive(true);
                InvalidUsernameText.text = "Invalid characters! Only use alphanumerics characters!";
                return;
            }
            
            if (!HasValidUsernameLength)
            {
                InvalidUsernameText.gameObject.SetActive(true);
                InvalidUsernameText.text = $"At least {MINIMUM_CHARACTERS} characters long!";
                return;
            }

            if (!HasAppropriateUsername)
            {
                InvalidUsernameText.gameObject.SetActive(true);
                InvalidUsernameText.text = "Enter a valid username!";
                return;
            }
            
            UserProfile.SetUserName(userName);
            Hide();
        }
        
        private void OnCloseButtonPressed()
        {
            Hide();
        }
        
        private void OnUsernameChanged(string username)
        {
            if (!HasValidUsernameCharacters)
            {
                UsernameInputField.text = _lastValidUsername;
                FloaterSequence();
            }
            else
            {
                _lastValidUsername = UsernameInputField.text;
            }
            
            SetButtonVisuals(HasValidUsername);
            
            if (InvalidUsernameText.gameObject.activeSelf && HasValidUsername)
                InvalidUsernameText.gameObject.SetActive(false);
        }

        #endregion
    }
}