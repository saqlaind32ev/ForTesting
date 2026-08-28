using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Utils;
using UI;

namespace BattlePass
{
    public class BattlePassInviteView : UIView
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI HeaderTitle;
        [SerializeField] private TextMeshProUGUI DescriptionText;
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private Image ArtImage;
        [SerializeField] private Button JoinButton;
        
        [Header("Objects")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private BattlePassThemesConfig BattlePassThemesConfig;

        #region Mono Methods

        private void OnEnable()
        {
            JoinButton.onClick.AddListener(OnJoinButtonPressed);
        }

        private void OnDisable()
        {
            JoinButton.onClick.RemoveListener(OnJoinButtonPressed);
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
            DescriptionText.text = $"{theme.Name} has started! Collect {theme.CollectibleName} to unlock special rewards!";
            ArtImage.sprite = theme.ThemeData.InviteViewArt;
            
            UpdateTime();
        }
        
        private void UpdateTime()
        {
            if (TimerText == null) return;

            var remainingTime = BattlePassSystem.GetRemainingTime();
            TimerText.text = remainingTime > 0 ? $"{CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime)}" : "FINISHED";
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnJoinButtonPressed()
        {
            Hide();
        }
        
        #endregion
    }
}