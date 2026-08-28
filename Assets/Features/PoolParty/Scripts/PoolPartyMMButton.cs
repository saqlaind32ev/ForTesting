using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MainMenu;
using UI;

namespace PoolParty
{
    public class PoolPartyMMButton : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private GameObject LockedState;
        [SerializeField] private GameObject UnlockedState;
        [SerializeField] private GameObject CounterGameObject;
        [SerializeField] private RectTransform ArtContainer;
        [SerializeField] private TextMeshProUGUI ProgressText;
        [SerializeField] private TextMeshProUGUI LockedText;
        [SerializeField] private TextMeshProUGUI ButtonText;
        [SerializeField] private Button MMButton;
        [SerializeField] private Button LockedButton;
        
        [Header("Objects")]
        [SerializeField] private PoolPartySystem PoolPartySystem;
        [SerializeField] private PoolPartyThemesConfig PoolPartyThemesConfig;

        #region Private Variables

        private Animator _animator;
        private IMainMenuView _listener;
        private Coroutine _timerCoroutine;
        private GameObject _art;

        #endregion
        
        #region Properties

        private bool IsLocked => PoolPartySystem.CanShowAsLocked;
        
        #endregion
        
        #region Mono Methods

        private IEnumerator Start()
        {
            yield return new WaitForSeconds(1f);
        }

        private void OnEnable()
        {
            MMButton.onClick.AddListener(OnMMButtonPressed);
            LockedButton.onClick.AddListener(OnLockedButtonPressed);
        }

        private void OnDisable()
        {
            MMButton.onClick.RemoveListener(OnMMButtonPressed);
            LockedButton.onClick.RemoveListener(OnLockedButtonPressed);
            StopTimerCoroutine();
        }
        
        #endregion
        
        #region Public Methods

        public void Init(IMainMenuView listener)
        {
            _listener = listener;
            
            UpdateButtonState(false);
        }

        public void UpdateButtonState(bool animate)
        {
            if (!PoolPartySystem.CurrentEventState.CanShowMainMenuIcon() && !PoolPartySystem.CanShowAsLocked)
            {
                gameObject.SetActive(false);
                return;
            }
            
            gameObject.SetActive(true);
            SetupUI();
        }
        
        #endregion
        
        #region Private Methods

        private void SetupUI()
        {
            if (IsLocked)
            {
                UnlockedState.gameObject.SetActive(false);
                LockedState.gameObject.SetActive(true);
                LockedText.text = $"Level {PoolPartySystem.UnlockLevel}";
                CounterGameObject.SetActive(false);
                SetupTheme();
                return;
            }

            CounterGameObject.SetActive(PoolPartySystem.CurrentEventState.StateId == (int)PoolPartyMacroState.Active);
            ProgressText.text = $"{PoolPartySystem.CompletedLevels}/{PoolPartySystem.MaxLevelsToComplete}";
            
            StopTimerCoroutine();
            _timerCoroutine = StartCoroutine(TimerCoroutine());
            
            SetupTheme();
        }

        private void SetupTheme()
        {
            var theme = PoolPartySystem.GetTheme();
            
            if (_art == null)
            {
                _art = Instantiate(theme.ThemeData.MMButtonPrefab, ArtContainer);
            }

            if (IsLocked)
            {
                PoolPartyThemesConfig.EventStarted();
            }
        }
        
        private IEnumerator TimerCoroutine()
        {
            var wait = new WaitForSeconds(1);
            while (true)
            {
                ButtonText.text = PoolPartySystem.CurrentEventState.GetRemainingTime();
                yield return wait;
            }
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
            StartCoroutine(PoolPartySystem.MainMenuEventBtn());
        }

        private void OnLockedButtonPressed()
        {
            GenericFloaterView.Create($"Unlocks at Level {PoolPartySystem.UnlockLevel}");
        }
        
        #endregion
    }   
}
