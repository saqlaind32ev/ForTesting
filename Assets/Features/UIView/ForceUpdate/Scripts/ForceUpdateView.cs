using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Core.ForceUpdate
{
    public class ForceUpdateView : UIView
    {
        [Header("UI Refs")]
        [SerializeField] private Button UpdateButton;
        [SerializeField] private Button CloseButton;
        [SerializeField] private GameObject CrossButton;
        
        [Header("Objects")]
        [SerializeField] private ForceUpdateConfig ForceUpdateConfig;
        
        private static ForceUpdateView _loadedPrefab;

        #region Mono Methods

        protected override void Init()
        {
            base.Init();
            DontDestroyOnLoad(gameObject);
        }

        private void OnEnable()
        {
            UpdateButton.onClick.AddListener(OnUpdateButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }

        private void OnDisable()
        {
            UpdateButton.onClick.RemoveListener(OnUpdateButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
        }

        #endregion

        #region Public Methods

        public static ForceUpdateView Create()
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<ForceUpdateView>("ForceUpdateView");
            }

            var forceUpdateView = Instantiate(_loadedPrefab);
            forceUpdateView.SetupUI();
            return forceUpdateView;
        }

        #endregion

        #region Private Functions

        private void SetupUI()
        {
            CrossButton.SetActive(ForceUpdateConfig.ShowCrossButton);
        }

        #endregion

        #region Buttons Callbacks

        private void OnUpdateButtonPressed()
        {
#if UNITY_IOS
            Application.OpenURL("https://apps.apple.com/us/app/sand-flow-collect/id6758326067");
#else
            Application.OpenURL("https://play.google.com/store/apps/details?id=com.mindstorm.sandflow");
#endif
        }

        private void OnCloseButtonPressed()
        {
            Hide();
        }

        #endregion
    }
}
