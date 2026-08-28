using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Mindstorm.CustomExtensions;
using Mindstorm.SdksInitialization;

namespace UI
{
    public class SettingsAdjustID : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI AdjustIDText;
        [SerializeField] private Button CopyButton;

        private string _adjustID;

        #region Mono Methods
        
        private void OnEnable()
        {
            CopyButton.onClick.AddListener(OnCopyButtonPressed);
            
            Init();
        }

        private void OnDisable()
        {
            CopyButton.onClick.RemoveListener(OnCopyButtonPressed);
        }
        
        #endregion
        
        #region Private Methods

        private void Init()
        {
            _adjustID = AdjustAdId.AdId;
            if (string.IsNullOrWhiteSpace(_adjustID))
            {
                gameObject.SetActive(false);
                return;
            }

            AdjustIDText.text = _adjustID;
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnCopyButtonPressed()
        {
            if (string.IsNullOrWhiteSpace(_adjustID)) return;
            
            _adjustID.CopyToClipboard();
        }
        
        #endregion
    }
}