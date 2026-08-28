using System.Collections;
using UnityEngine;
using TMPro;
using Sirenix.OdinInspector;
using UI;

namespace PoolParty
{
    public class PoolPartyPopup : UIView
    {
        [SerializeField] protected bool HasDescription;
        [ShowIf("@HasDescription"), SerializeField] protected TextMeshProUGUI DescriptionText;

        [SerializeField] protected bool HasTimer;
        [ShowIf("@HasTimer"), SerializeField] protected TextMeshProUGUI StateTimerText;
        [ShowIf("@HasTimer"), SerializeField] protected Animator TimerAnimator;

        [SerializeField] protected bool CanShowRewardAmount;
        [ShowIf("@CanShowRewardAmount"), SerializeField] protected TextMeshProUGUI RewardAmountText;

        [Header("Objects")]
        [SerializeField] protected PoolPartySystem PoolPartySystem;
        [SerializeField] protected PoolPartySounds PoolPartySounds;
        [SerializeField] protected PoolPartyAnimationConfig PoolPartyAnimationConfig;

        private bool _isPopupEnabled;
        private Coroutine _timerRoutine;
        private int _currentEventStateID;
        
        #region Mono Methods

        private void OnEnable()
        {
            PopupOnEnable();
        }

        private void OnDisable()
        {
            PopupOnDisable();
        }

        private void Start()
        {
            SetupView();
        }

        #endregion

        #region Public Methods/Properties

        public virtual void OnCloseButtonPressed()
        {
            PoolPartySounds.PlayButtonClickSound();
            PoolPartySystem.ButtonListener?.RefreshUI();
            Hide();
        }

        #endregion

        #region Protected Methods/Properties

        protected virtual void PopupOnEnable()
        {
            _isPopupEnabled = true;
            _currentEventStateID = PoolPartySystem.CurrentEventState.StateId;
            
            if (HasTimer)
                StartTimerRoutine();
        }

        protected virtual void PopupOnDisable()
        {
            _isPopupEnabled = false;
            StopCoroutines();
        }

        protected virtual void SetupView()
        {
            UpdateDescription();
            UpdateRewardAmountText();
        }

        protected virtual void StopCoroutines()
        {
            StopTimerRoutine();
        }

        protected virtual void UpdateDescription()
        {
            if (!HasDescription || DescriptionText == null) return;

            DescriptionText.text = PoolPartySystem.GetDescriptionText;
        }

        protected virtual void UpdateRewardAmountText()
        {
            if (!CanShowRewardAmount || RewardAmountText.text == null) return;

            RewardAmountText.text = $"{PoolPartySystem.TotalRewardAmount}";
        }

        #endregion

        #region Private Methods/Properties

        private void StartTimerRoutine()
        {
            if (!_isPopupEnabled || _timerRoutine != null) return;

            _timerRoutine = StartCoroutine(Timer());
        }

        private void StopTimerRoutine()
        {
            if (_timerRoutine == null) return;
            
            StopCoroutine(Timer());
            _timerRoutine = null;
        }

        #endregion
        
        #region IEnumerator

        private IEnumerator Timer()
        {
            var secondsToWait = new WaitForSeconds(1);
            
            while (true)
            {
                if (_currentEventStateID != PoolPartySystem.CurrentEventState.StateId)
                {
                    if (PoolPartySystem.CurrentEventState.StateId == (int)PoolPartyMacroState.Inactive
                        && _currentEventStateID != (int)PoolPartyMacroState.Inactive)
                    {
                        OnCloseButtonPressed();
                        break;
                    }

                    if (HasTimer && TimerAnimator != null)
                        TimerAnimator.enabled = false;

                    break;
                }
                
                StateTimerText.text = PoolPartySystem.CurrentEventState.GetRemainingTime();

                yield return secondsToWait;
            }
            
            _timerRoutine = null;
        }

        #endregion
    }
}