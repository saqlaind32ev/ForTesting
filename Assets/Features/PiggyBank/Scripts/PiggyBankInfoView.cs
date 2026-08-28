using UnityEngine;
using UnityEngine.UI;

namespace PiggyBank
{
    public class PiggyBankInfoView : MonoBehaviour
    {
        [Header("UI References")] 
        [SerializeField] private Button ContinueButton;

        #region Private Variables

        private static PiggyBankInfoView _loadedPrefab;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            ContinueButton.onClick.AddListener(OnContinueButtonPressed);
        }

        private void OnDisable()
        {
            ContinueButton.onClick.RemoveListener(OnContinueButtonPressed);
        }

        #endregion

        #region Public Functions

        public static PiggyBankInfoView Create()
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<PiggyBankInfoView>("PiggyBankInfoView");
            }
            
            var piggyBankInfoView = Instantiate(_loadedPrefab);
            
            return piggyBankInfoView;
        }

        #endregion

        #region Button Callbacks

        private void OnContinueButtonPressed()
        {
            Destroy(gameObject);
        }

        #endregion
    }
}