using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UI;

namespace BattlePass
{
    public class BattlePassBonusBankView : UIView
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI CoinsAmountText;
        [SerializeField] private Button ClaimButton;
        
        [Header("Systems")]
        [SerializeField] private BattlePassSystem BattlePassSystem;
        
        #region Mono Methods

        private void OnEnable()
        {
            ClaimButton.onClick.AddListener(OnClaimButtonPressed);
        }

        private void OnDisable()
        {
            ClaimButton.onClick.RemoveListener(OnClaimButtonPressed);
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
            
            CoinsAmountText.text = $"{BattlePassSystem.BonusBankPendingReward}";
            DOVirtual.DelayedCall(1f, () => Feedbacks.Instance.BattlePassBonusBank.PlayFeedbacks());
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnClaimButtonPressed()
        {
            Hide();
        }
        
        #endregion
    }
}