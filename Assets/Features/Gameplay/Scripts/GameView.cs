using System;
using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

using ApplicationFlow;
using Catalog;
using Gameplay;
using Mindstorm.CustomExtensions;
using Mindstorm.Variables;


namespace UI
{
    public class GameView : UIView, IGameView
    {
        [Header("Objects")]
        [SerializeField] private GameState GameState;
        [SerializeField] private Int Level;
        [SerializeField] private LevelStartAnimationConfig AnimationConfig;
        
        [Header("UI Refs")] 
        [SerializeField] private TextMeshProUGUI LevelNameText;
        [SerializeField] private Button SettingsButton;
        [SerializeField] private GameObject HardLevelBg;
        [SerializeField] private GameObject SuperHardLevelBg;
        [SerializeField] private Image NormalLevelBg;
        [SerializeField] private CanvasGroup CanvasGroup;

        [Header("Animation Refs")] 
        [SerializeField] private Transform HeaderTransform;
      
        private Sequence _hudAnimationSequence;

        [NonSerialized] private LevelConfig _levelConfig;
        
        #region Mono

        private void OnEnable()
        {
            SettingsButton.onClick.AddListener(OnSettingsButtonPress);
        }

        private void OnDisable()
        {
            SettingsButton.onClick.RemoveListener(OnSettingsButtonPress);
            
            _hudAnimationSequence?.Kill();
        }

        #endregion
        
        #region Public Methods

        public void Init(IGameLoop gameLoop, LevelConfig levelConfig)
        {
            _listener = gameLoop;
            _levelConfig = levelConfig;
            SetupHUD();
        }

        public void HudAnimation(bool isEntering)
        {
            _hudAnimationSequence?.Kill();
            _hudAnimationSequence = DOTween.Sequence();

            var initialHeaderPosition =
                isEntering ? AnimationConfig.HeaderInitialPosition : AnimationConfig.HeaderTargetPosition;
            var targetHeaderPosition = isEntering ? AnimationConfig.HeaderTargetPosition : AnimationConfig.HeaderInitialPosition;
            var moveEase = isEntering ? AnimationConfig.MoveInEase : AnimationConfig.MoveOutEase;

            HeaderTransform.localPosition = initialHeaderPosition;
            
            _hudAnimationSequence.Append(HeaderTransform.DOLocalMove(targetHeaderPosition, AnimationConfig.MoveDuration)
                .SetEase(moveEase));
            
            _hudAnimationSequence.Play();
        }
        
        
        #endregion

        #region Private Functions

        private void SetupHUD()
        {
            var isHardLevel = _levelConfig.DifficultyLevel == DifficultyLevel.Hard;
            var isSuperHardLevel = _levelConfig.DifficultyLevel == DifficultyLevel.SuperHard;

            var isTagActive = isHardLevel || isSuperHardLevel;
            LevelNameText.text = $"Level {Level.GetValue()}";
            LevelNameText.rectTransform.SetAnchoredPositionY(isTagActive ? -18 : 0);
            
            HardLevelBg.SetActive(isHardLevel);
            SuperHardLevelBg.SetActive(isSuperHardLevel);
            NormalLevelBg.enabled = !isTagActive;
            
            HudAnimation(true);
            
        }

        #endregion

        #region Callbacks
        
        private void OnSettingsButtonPress()
        {
            _listener.OpenInGameSettingsView();
        }

        #endregion
        
        #region IGameView

        void IGameView.Show()
        {
            CanvasGroup.interactable = true;
            CanvasGroup.DOFade(1, 0.3f);
        }

        void IGameView.Hide()
        {
            CanvasGroup.interactable = false;
            CanvasGroup.DOFade(0, 0.3f);
        }
        
        #endregion
    }
}