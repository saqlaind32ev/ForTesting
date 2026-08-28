using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AssetKits.ParticleImage;
using LiveOps;

namespace PoolParty
{
    public class PoolPartyMainMenuButton : GameEventButtonBase, IPoolPartyMMButton
    {
        [Header("Images")]
        [SerializeField] private Image ProgressFillBar;
        [SerializeField] private Image AlertIcon;

        [Header("TextFields")]
        [SerializeField] private TextMeshProUGUI StateTimerText;

        [Header("GameObjects")]
        [SerializeField] private GameObject OpenStateGo;
        [SerializeField] private GameObject JoinStateGo;

        [Header("Particles")]
        [SerializeField] private ParticleImage LockedClickParticles;
        
        [Header("Objects")]
        [SerializeField] private PoolPartySystem PoolPartySystem;
        [SerializeField] private PoolPartySounds PoolPartySounds;

        private Coroutine _buttonPressRoutine;
        private Coroutine _timerRoutine;
        private bool _isButtonEnabled;
        private bool _openStateLastStatus;
        private bool _joinStateLastStatus;
        private float _lastFillAmount;
        private float _currentFillAmount;

        #region Mono Methods

        private void Awake()
        {
            _unlockLevel = PoolPartySystem.UnlockLevel;
        }

        protected override void HandleEnable()
        {
            _isButtonEnabled = true;
            PoolPartySystem.InitButtonListener(this, this);
            base.HandleEnable();
        }

        protected override void HandleDisable()
        {
            _isButtonEnabled = false;
            PoolPartySystem.InitButtonListener(null, null);
            StopCoroutines();
            base.HandleDisable();
        }

        #endregion

        #region Public Methods

        public void OnPoolPartyButtonPressed()
        {
            if (!_canClick)
            {
                return;
            }
            
            string uiName = _isLocked ? "pool_party_locked_mm_icon" : "pool_party_mm_icon";
            /*Analytics.AnalyticsButtonClickLogger.LogButtonClickEvent(
                uiName,
                UI.UIView.UIViewAction.button_press.ToString(),
                "main_menu",
                "button");*/

            Haptics.HapticsSystem.PlaySelectionHaptic();

            if (_isLocked)
            {
                OnLockedItemClick();
            }
            else
            {
                PoolPartySounds.PlayButtonClickSound();
                StartButtonPressRoutine();
            }
        }

        #endregion

        #region Protected Methods

        protected override void SetupButton()
        {
            base.SetupButton();
            if (PoolPartySystem.CanShowAsLocked)
            {
                SetupLockedState(true);
            }
            else if (PoolPartySystem.CanShowUnlockAnimation)
            {
                SetupLockedState(false);
            }
            else
            {
                SetButtonState(PoolPartySystem.CanShowMainMenuIcon());
                StartTimerRoutine();
            }
        }

        protected override void SetupLockedState(bool canClick)
        {
            base.SetupLockedState(canClick);

            SetButtonState(true);
            UpdateLockedText();
            LockedClickParticles.gameObject.SetActive(true);
        }

        protected override void OnLockedItemClick()
        {
            base.OnLockedItemClick();
            LockedClickParticles.Stop();
            LockedClickParticles.Play();
        }

        #endregion

        #region Private Methods

        private void UpdateLockedText()
        {
            if (_isLocked)
            {
                StateTimerText.fontStyle = FontStyles.Normal;
                StateTimerText.text = $"Lv {PoolPartySystem.UnlockLevel}";
            }
        }

        private void SetButtonState(bool state)
        {
            gameObject.SetActive(state);
        }

        private void UpdateProgressBar()
        {
            _currentFillAmount = (float)PoolPartySystem.CompletedLevels / PoolPartySystem.MaxLevelsToComplete;

            if (_lastFillAmount != _currentFillAmount)
            {
                ProgressFillBar.fillAmount = _currentFillAmount;
                _lastFillAmount = _currentFillAmount;
            }
        }

        private void UpdateButtonBar()
        {
            bool canShowOpenState = CanShowOpenButtonBarState();
            bool canShowJoinState = CanShowJoinButtonBarState();

            if (canShowOpenState == _openStateLastStatus && canShowJoinState == _joinStateLastStatus) return;
            
            OpenStateGo.SetActive(canShowOpenState);
            JoinStateGo.SetActive(canShowJoinState);

            _openStateLastStatus = canShowOpenState;
            _joinStateLastStatus = canShowJoinState;
        }

        private bool CanShowOpenButtonBarState()
        {
            return PoolPartySystem.CurrentEventMacroState == PoolPartyMacroState.Complete
                   && PoolPartySystem.HasPendingRewards;
        }

        private bool CanShowJoinButtonBarState()
        {
            return PoolPartySystem.CurrentEventMacroState == PoolPartyMacroState.InvitePending;
        }
        
        private void StopCoroutines()
        {
            StopButtonPressRoutine();
            StopTimerRoutine();
        }

        private void StartButtonPressRoutine()
        {
            if (_buttonPressRoutine != null) return;

            _buttonPressRoutine = StartCoroutine(ButtonPressRoutine());
        }

        private void StopButtonPressRoutine()
        {
            if (_buttonPressRoutine == null) return;

            StopCoroutine(_buttonPressRoutine);
            _buttonPressRoutine = null;
        }

        private void StartTimerRoutine()
        {
            if (!_isButtonEnabled || _timerRoutine != null || _isLocked) return;

            _timerRoutine = StartCoroutine(Timer());
        }

        private void StopTimerRoutine()
        {
            if (_timerRoutine == null) return;
            
            StopCoroutine(Timer());
            _timerRoutine = null;
        }

        private void RefreshNotificationUI()
        {
            bool canShowAlertIcon;
            switch (PoolPartySystem.CurrentEventMacroState)
            {
                case PoolPartyMacroState.Inactive:
                    canShowAlertIcon = false;
                    break;
                case PoolPartyMacroState.InvitePending:
                    canShowAlertIcon = true;
                    break;
                case PoolPartyMacroState.Complete:
                    canShowAlertIcon = PoolPartySystem.HasPendingRewards;
                    break;
                default:
                    canShowAlertIcon = PoolPartySystem.MainMenuButtonTimeExpire();
                    break;
            }

            AlertIcon.gameObject.SetActive(canShowAlertIcon);
        }

        #endregion

        #region IEnumerators

        private IEnumerator ButtonPressRoutine()
        {
            yield return PoolPartySystem.MainMenuEventBtn();

            _buttonPressRoutine = null;
        }

        private IEnumerator Timer()
        {
            var secondsToWait = new WaitForSeconds(1);
            
            while (true)
            {
                UpdateProgressBar();
                UpdateButtonBar();

                if (PoolPartySystem.MainMenuButtonTimeExpire() &&
                    PoolPartySystem.CurrentEventState.StateId == (int)PoolPartyMacroState.Inactive)
                {
                    SetButtonState(false);
                    break;
                }

                StateTimerText.text = PoolPartySystem.CurrentEventState.GetRemainingTime();
                RefreshNotificationUI();
                
                yield return secondsToWait;
            }
            
            _timerRoutine = null;
        }

        #endregion

        #region IPoolPartyMMButton

        void IPoolPartyMMButton.RefreshUI()
        {
            if (this == null)
            {
                return;
            }
            
            RefreshNotificationUI();
        }

        #endregion
    }
}