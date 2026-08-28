using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UI;

namespace BattlePass
{
    public class BattlePassInfoView : UIView
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI InfoViewTitleText;
        [SerializeField] private TextMeshProUGUI InfoViewCollectionText;
        [SerializeField] private Image InfoViewCollectionIcon;
        [SerializeField] private Button CloseButton;
        
        [Header("Objects")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        
        private static readonly string BATTLE_PASS_INFO_VIEW_PLACEMENT = "battle_pass_info_screen";

        #region Mono Methods
        
        private void OnEnable()
        {
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }

        private void OnDisable()
        {
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
        }
        
        #endregion
        
        #region Public Methods

        public void Init()
        {
            var theme = BattlePassSystem.GetTheme();
            
            InfoViewTitleText.text = theme.Name;
            InfoViewCollectionText.text = "Collect" + " " + theme.CollectibleName + "!";
            InfoViewCollectionIcon.sprite = BattlePassSystem.GetCollectionIcon();
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnCloseButtonPressed()
        {
            LogUIInteraction(BATTLE_PASS_INFO_VIEW_PLACEMENT, UIViewAction.button_press_close.ToString(), BATTLE_PASS_INFO_VIEW_PLACEMENT,
                "popup");
            
            gameObject.SetActive(false);
        }
        
        #endregion
    }   
}
