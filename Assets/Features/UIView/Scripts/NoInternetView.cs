using System;

using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public class NoInternetView : UIView
    {
        [Header("Buttons")]
        [SerializeField] private Button CloseButton;
        [SerializeField] private Button FullScreenCloseButton;
        
        private Action _viewCloseCallback;

        #region Mono

        private void OnEnable()
        {
            CloseButton.onClick.AddListener(CloseButtonPressed);
            FullScreenCloseButton.onClick.AddListener(CloseButtonPressed);
        }

        private void OnDisable()
        {
            CloseButton.onClick.RemoveListener(CloseButtonPressed);
            FullScreenCloseButton.onClick.RemoveListener(CloseButtonPressed);
        }

        #endregion

        #region Callbacks

        private void CloseButtonPressed()
        {
            _viewCloseCallback?.Invoke();
            Hide();
        }

        #endregion
       
     
    }
}