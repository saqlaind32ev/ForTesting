using CustomerSupport;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class SettingsView : UIView
    {
        [Header("UI Refs")]
        [SerializeField] private Button PrivacyPolicyButton;
        [SerializeField] private Button CloseButton;
        [SerializeField] private Button SupportButton;
        [SerializeField] private TextMeshProUGUI VersionText;
        
        [Header("Objects")]
        [SerializeField] private HelioCustomerSupport HelioCustomerSupport;
        
        private static SettingsView _loadedPrefab;

        #region Mono

        private void OnEnable()
        {
            PrivacyPolicyButton.onClick.AddListener(OnPrivacyPolicyButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
            SupportButton.onClick.AddListener(OnSupportButtonPressed);
        }

        private void OnDisable()
        {
            PrivacyPolicyButton.onClick.RemoveListener(OnPrivacyPolicyButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            SupportButton.onClick.RemoveListener(OnSupportButtonPressed);
        }

        #endregion

        #region Public Methods

        public static SettingsView Create()
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<SettingsView>("SettingsView");
            }
            
            var inGameSettings = Instantiate(_loadedPrefab);
            inGameSettings.Initialize();

            return inGameSettings;
        }

        #endregion

        #region Private Methods

        private void Initialize()
        {
            base.Init();
            VersionText.text = $"v{Application.version}";
        }
        
        #endregion

        #region Callbacks

        private void OnCloseButtonPressed()
        {
            Hide();
        }

        private void OnPrivacyPolicyButtonPressed()
        {
            var cmpService = MaxSdk.CmpService;
            cmpService.ShowCmpForExistingUser(error =>
            {
                if (null == error)
                {
                    // The CMP alert was shown successfully.
                }
                else
                {
                    Application.OpenURL("https://mindstormstudios.com/privacypolicy/");
                }
            });
        }

        private void OnSupportButtonPressed()
        {
            HelioCustomerSupport.ShowSupportCenter();
        }

        #endregion
    }
}