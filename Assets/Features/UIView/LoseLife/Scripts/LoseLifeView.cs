using System.Collections;
using UnityEngine;
using UnityEngine.UI;

using UI;
using Analytics;
using Gameplay;
using Lives;
using TMPro;

namespace Lives
{
    public class LoseLifeView : UIView
    {
        [Header("UI Refs")]
        [SerializeField] private Button HomeButton;
        [SerializeField] private Button RestartButton;
        [SerializeField] private Button ResumeButton;
        [SerializeField] private RectTransform OuterBgRect;
        [SerializeField] private TextMeshProUGUI ViewTitle;
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private GameObject InfiniteLivesObject;
        [SerializeField] private GameObject LimitedLivesObject;
        
        [Header("Objects")]
        [SerializeField] private LifeSystem LifeSystem;

        #region Private Variables

        private static LoseLifeView _loadedPrefab;

        private readonly float INFINITE_LIVES_VIEW_SIZE = 1260;
        private readonly float LIMITED_LIVES_VIEW_SIZE = 1210;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            HomeButton.onClick.AddListener(OnHomeButtonPressed);
            RestartButton.onClick.AddListener(OnRestartButtonPressed);
            ResumeButton.onClick.AddListener(OnResumeButtonPressed);
        }

        private void OnDisable()
        {
            HomeButton.onClick.RemoveListener(OnHomeButtonPressed);
            RestartButton.onClick.RemoveListener(OnRestartButtonPressed);
            ResumeButton.onClick.RemoveListener(OnResumeButtonPressed);
        }

        #endregion
        
        #region Public Functions

        public static LoseLifeView Create(IGameLoop listener, bool isRestart)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<LoseLifeView>("LoseLifeView");
            }
            var loseLifeView = Instantiate(_loadedPrefab);
            loseLifeView.Initialize(listener, isRestart);
            
            return loseLifeView;
        }
        
        #endregion

        #region Private Functions

        private void Initialize(IGameLoop listener, bool isRestart)
        {
            base.Init(listener);
            
            RestartButton.gameObject.SetActive(isRestart);
            HomeButton.gameObject.SetActive(!isRestart);
            ViewTitle.text = isRestart ? "Restart" : "Quit Game";
            
            LimitedLivesObject.SetActive(!LifeSystem.IsInfiniteLivesBoosterActive);
            InfiniteLivesObject.SetActive(LifeSystem.IsInfiniteLivesBoosterActive);
            SetViewSize(LifeSystem.IsInfiniteLivesBoosterActive);
            
            if (LifeSystem.IsInfiniteLivesBoosterActive) StartCoroutine(UpdateTimerCoroutine(LifeSystem.GetRemainingTime()));
            
            GlobalView.UpdateGlobalView(GlobalViewState.LivesOnly, GlobalViewAnimationType.SlideIn);
        }

        private void SetViewSize(bool isInfiniteLives)
        {
            var size = isInfiniteLives ? INFINITE_LIVES_VIEW_SIZE : LIMITED_LIVES_VIEW_SIZE;
            OuterBgRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size);
        }

        #endregion
        
        #region Coroutines
        
        public IEnumerator UpdateTimerCoroutine(int secondsRemaining)
        {
            while (secondsRemaining >= 0)
            {
                int minutes = secondsRemaining / 60;
                int seconds = secondsRemaining % 60;
                string timeString = $"{minutes}M {seconds:D2}s";

                TimerText.text = timeString;

                yield return new WaitForSeconds(1f);
                secondsRemaining--;
            }
            TimerText.text = "00M 00s";
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnHomeButtonPressed()
        {
            if (LifeSystem.HasLife) LifeSystem.SpendLife();
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            _listener?.GoToMainMenu(true);
            Hide();
        }

        private void OnRestartButtonPressed()
        {
            if (LifeSystem.HasLife)
            {
                LifeSystem.SpendLife();
                GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
                _listener?.LevelRestart();
                Hide();
            }
            else
            {
                _listener?.OpenRefillLivesView();
                Hide(false);
            }
        }
        
        private void OnResumeButtonPressed()
        {
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            Hide();
        }
        
        #endregion
    }
}
