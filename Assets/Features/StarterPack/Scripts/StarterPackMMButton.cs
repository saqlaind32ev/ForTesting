using System.Collections;
using Core.Utils;
using MainMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StarterPack
{
    public class StarterPackMMButton : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private Button MMButton;
        [SerializeField] private TextMeshProUGUI TimerText;
        
        [Header("Objects")]
        [SerializeField] private StarterPackSystem StarterPackSystem;

        #region Private Variables

        private IMainMenuView _listener;
        private Coroutine _timerCoroutine;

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

            if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
            if (gameObject.activeSelf) _timerCoroutine = StartCoroutine(TimerCoroutine());
        }

        public void UpdateButtonState()
        {
            if (StarterPackSystem.IsAvailable && gameObject.activeSelf)
            {
                if (_timerCoroutine != null) StopCoroutine(_timerCoroutine);
                StartCoroutine(TimerCoroutine());
            }
        }

        #endregion
        
        #region Button Callbacks

        private void OnMMButtonPressed()
        {
            StarterPackSystem.CreateStarterPackFSP(_listener, null);
        }
        
        #endregion

        #region Coroutines

        private IEnumerator TimerCoroutine()
        {
            WaitForSeconds secondsToWait = new WaitForSeconds(1);

            while (true)
            {
                var remainingTime = Mathf.Max(StarterPackSystem.RemainingTime, 0);
                TimerText.text = CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime);
                    
                yield return secondsToWait;
                    
                if (remainingTime <= 0)
                {
                    TimerText.text = "00H 00M";
                    _listener?.RefreshOfferButtons();
                    yield break;
                }
            }
        }

        #endregion
    }
}