using System.Collections;
using UnityEngine;

using TMPro;

using LiveOps;

namespace Monetization
{
    public class StoreItemViewTimer : StoreItemView
    {
        [Header("Timer References")]
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private GameObject TimerObj;
        
        [Header("Other Objects")]
        [SerializeField] private LiveOpsSystem LiveOpsSystem;

        #region Override Functions
        
        protected override void SetupUI()
        {
            base.SetupUI();
            SetTimer();
        }

        #endregion

        #region Private Methods

        private int GetTimerValue()
        {
            int timerValue = -1;
            switch (_iapItem.OfferType)
            {
                case IAPOfferType.StarterPack:
                    timerValue = LiveOpsSystem.GetStarterPackDuration;
                    break;
            }
            
            return timerValue;
        }
        
        private void SetTimer()
        {
            var timerValue = GetTimerValue();
            TimerObj.SetActive(timerValue >= 0);
            
            if (timerValue < 0) return;
            
            StartCoroutine(TimerCoroutine());
        }

        private string GetTimeStringInDoubleDigits(int seconds)
        {
            System.TimeSpan t = System.TimeSpan.FromSeconds(seconds);

            if (t.Days > 0)
                return string.Format("{0:D2}D {1:D2}H", t.Days, t.Hours);
    
            if (t.Hours > 0)
                return string.Format("{0:D2}H {1:D2}M", t.Hours, t.Minutes);

            return string.Format("{0:D2}M {1:D2}S", t.Minutes, t.Seconds);
        }

        #endregion

        #region Coroutines

        private IEnumerator TimerCoroutine()
        {
            WaitForSeconds secondsToWait = new WaitForSeconds(1);
            var timerValue = GetTimerValue();
            
            if (timerValue < 0) yield break;

            while (true)
            {
                timerValue = Mathf.Max(GetTimerValue(), 0);
                TimerText.text = GetTimeStringInDoubleDigits(timerValue);

                yield return secondsToWait;
                    
                if (timerValue <= 0)
                {
                    _section?.RemoveItem(this);
                    TimerText.text = "00H 00M";
                    yield break;
                }
            }
        }

        #endregion
    }
}

