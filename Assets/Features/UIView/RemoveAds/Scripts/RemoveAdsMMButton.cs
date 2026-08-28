using System.Collections;
using MainMenu;
using Mindstorm.Variables;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class RemoveAdsMMButton : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private Button MMButton;
        [SerializeField] private Animator Animator;

        [Header("Objects")]
        [SerializeField] private DBBool RemoveAds;

        #region Private Variables

        private IMainMenuView _listener;

        #endregion
        
        #region Mono Methods

        private IEnumerator Start()
        {
            Animator.enabled = false;
            yield return new WaitForSeconds(1f);
            Animator.enabled = true;
        }

        private void OnEnable()
        {
            if (RemoveAds.GetValue())
            {
                gameObject.SetActive(false);
                return;
            }
            
            MMButton.onClick.AddListener(OnMMButtonPressed);
        }

        private void OnDisable()
        {
            MMButton.onClick.RemoveListener(OnMMButtonPressed);
        }
        
        #endregion
        
        #region Public Methods

        public void Init(IMainMenuView listener)
        {
            _listener = listener;
            
            UpdateButtonState();
        }

        public void UpdateButtonState()
        {
            gameObject.SetActive(!RemoveAds.GetValue());
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnMMButtonPressed()
        {
            _listener?.OpenRemoveAdsFsp();
        }
        
        #endregion
    }
}