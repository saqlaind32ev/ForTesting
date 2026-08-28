using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Utils;
using MainMenu;

namespace DailyReward
{
    public class DailyRewardMMButton : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private Button MMButton;
        [SerializeField] private GameObject NotificationIcon;
        [SerializeField] private TextMeshProUGUI ButtonText;
        [SerializeField] private TextMeshProUGUI NotificationText;
        
        [Header("Objects")]
        [SerializeField] private DailyRewardSystem DailyRewardSystem;

        #region Private Variables

        private IMainMenuView _listener;
        private Coroutine _timerCoroutine;

        #endregion
        
        #region Mono Methods

        private IEnumerator Start()
        {
            //Animator.enabled = false;
            yield return new WaitForSeconds(1f);
            //Animator.enabled = true;
        }

        private void OnEnable()
        {
            if (!DailyRewardSystem.IsUnlocked)
            {
                gameObject.SetActive(false);
                return;
            }
            
            MMButton.onClick.AddListener(OnMMButtonPressed);
        }

        private void OnDisable()
        {
            MMButton.onClick.RemoveListener(OnMMButtonPressed);
            StopTimerCoroutine();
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
            if (!DailyRewardSystem.IsUnlocked)
            {
                gameObject.SetActive(false);
                return;
            }

            var remainingRewardsCount = DailyRewardSystem.RemainingRewardsCount;
            if (remainingRewardsCount <= 0)
            {
                NotificationIcon.SetActive(false);
                StopTimerCoroutine();
                _timerCoroutine = StartCoroutine(TimerCoroutine());
            }
            else
            {
                NotificationIcon.SetActive(true);
                ButtonText.text = "FREE";
                NotificationText.text = remainingRewardsCount.ToString();
            }
            
            gameObject.SetActive(true);
        }
        
        #endregion
        
        #region Private Methods

        private IEnumerator TimerCoroutine()
        {
            var wait = new WaitForSeconds(1);
            var remainingTime = Mathf.Min(DailyRewardSystem.FreeRewardRemainingTime, DailyRewardSystem.RVRewardRemainingTime);
            while (remainingTime > 0)
            {
                ButtonText.text = $"{CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime)}";
                yield return wait;
                remainingTime = Mathf.Min(DailyRewardSystem.FreeRewardRemainingTime, DailyRewardSystem.RVRewardRemainingTime);
            }
            UpdateButtonState();
        }
        
        private void StopTimerCoroutine()
        {
            if (_timerCoroutine != null)
            {
                StopCoroutine(_timerCoroutine);
                _timerCoroutine = null;
            }
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnMMButtonPressed()
        {
            DailyRewardView.Create(_listener);
        }
        
        #endregion
    }
}