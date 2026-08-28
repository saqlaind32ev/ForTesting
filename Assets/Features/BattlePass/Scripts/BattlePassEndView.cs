using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UI;

namespace BattlePass
{
    public class BattlePassEndView : UIView
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI HeaderTitle;
        [SerializeField] private TextMeshProUGUI DescriptionText;
        [SerializeField] private Image ArtImage;
        [SerializeField] private Button ContinueButton;

        [Header("Systems")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private BattlePassThemesConfig BattlePassThemesConfig;

        #region Mono Methods

        private void OnEnable()
        {
            ContinueButton.onClick.AddListener(OnContinueButtonPressed);
        }

        private void OnDisable()
        {
            ContinueButton.onClick.RemoveListener(OnContinueButtonPressed);
        }

        #endregion
        
        #region Public Methods

        public void Initialize()
        {
            Init();
        }
        
        #endregion
        
        #region Protected Methods
        
        protected override void Init()
        {
            base.Init();
            SetupUI();
        }
        
        #endregion
        
        #region Private Methods

        private void SetupUI()
        {
            var theme = BattlePassThemesConfig.GetTheme();
            
            HeaderTitle.text = theme.Name;
            DescriptionText.text = $"{theme.Name} has ended! New Battle Pass will start soon!";
            ArtImage.sprite = theme.ThemeData.EndViewArt;
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnContinueButtonPressed()
        {
            Hide();
        }
        
        #endregion
    }
}