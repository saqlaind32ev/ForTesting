using UnityEngine;
using UnityEngine.UI;

using TMPro;

using MainMenu;
using Mindstorm.Variables;

namespace PiggyBank
{
    public class PiggyBankMMButton : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Button MMButton;
        [SerializeField] private Animator Animator;
        [SerializeField] private TextMeshProUGUI PiggyCoinsCollectedText;
        [SerializeField] private GameObject NotificationObject;
        
        [Header("Objects")]
        [SerializeField] private PiggyBankSystem PiggyBankSystem;
        [SerializeField] private PiggyBankConfig PiggyBankConfig;

        [Header("Variables")] 
        [SerializeField] private DBBool IsLevelComplete;

        #region Private Variables

        private IMainMenuView _listener;
        
        private static readonly int CoinInAnimation = Animator.StringToHash("PiggyMM_CoinIn");
        private static readonly int CoinFullAnimation = Animator.StringToHash("PiggyMM_Jumping");

        #endregion
        
        #region Monocalls

        private void OnEnable()
        {
            MMButton.onClick.AddListener(OnMMButtonPressed);
        }

        private void OnDisable()
        {
            MMButton.onClick.RemoveListener(OnMMButtonPressed);
        }

        #endregion

        #region Public Functions

        public void Init(IMainMenuView listener)
        {
            _listener = listener;

            if (!PiggyBankConfig.CanShowMMButton) return;
            
            NotificationObject.SetActive(PiggyBankSystem.IsPiggyBankFull);
            SetupUI();
        }

        public void UpdateButtonState()
        {
            NotificationObject.SetActive(PiggyBankSystem.IsPiggyBankFull);
            SetupUI();
            SetupButtonAnimation();
        }

        #endregion

        #region Private Functions

        private void SetupUI()
        {
            var currentCoins = PiggyBankSystem.IsPiggyBankFull ? PiggyBankConfig.MaxCoins : PiggyBankSystem.CurrentPiggyBankCoins;
            PiggyCoinsCollectedText.text = $"{currentCoins} / {PiggyBankConfig.MaxCoins}";
        }

        private void SetupButtonAnimation()
        {
            Animator.enabled = true;
           
            if (PiggyBankSystem.IsPiggyBankFull)
            {
                Animator.Play(CoinFullAnimation);
                return;
            }
            
            if (IsLevelComplete)
            {
                Animator.Play(CoinInAnimation);
            }
        }

        #endregion

        #region Button Callbacks

        private void OnMMButtonPressed()
        {
            PiggyBankSystem.CreatePiggyBankView(_listener);
        }

        #endregion
    }
}