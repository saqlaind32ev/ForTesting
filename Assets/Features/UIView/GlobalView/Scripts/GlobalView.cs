using UnityEngine;
using DG.Tweening;
using Economy;
using Lives;
using Sirenix.OdinInspector;

namespace UI
{
    public class GlobalView : MonoBehaviour
    {
        public static IGlobalView GlobalViewListener;
        
        [Header("UI Refs")]
        [SerializeField] private RectTransform ContainerRect;
        [SerializeField] private CanvasGroup ContainerCanvasGroup;
        [SerializeField] private CoinCounter CoinCounter;
        [SerializeField] private LivesCounter LivesCounter;
        
        [Header("Objects")]
        [SerializeField] private GlobalViewAnimationConfig AnimationConfig;

        #region Private Variables

        private static GlobalView _globalView;

        private GlobalViewState _prevState;
        private GlobalViewState _currState;
        private bool _isVisible;

        #endregion
        
        #region Properties

        public static bool IsMainMenu => GlobalViewListener != null;
        public static Transform GlobalViewTransform => _globalView?.transform;
        
        #endregion
        
        #region Mono Methods
        
        private void Awake()
        {
            _globalView = this;
            DontDestroyOnLoad(_globalView.gameObject);

            _currState = GlobalViewState.None;
            UpdateGlobalViewState(_currState, GlobalViewAnimationType.None, false);
        }

        #endregion

        #region Public Methods
        
        public static void UpdateGlobalView(GlobalViewState state, GlobalViewAnimationType animationType, bool isInStore = false, float delay = 0f)
        {
            DOVirtual.DelayedCall(delay, () =>
            {
                _globalView?.UpdateGlobalViewState(state, animationType, isInStore);
            });
        }

        public static void SetButtonStatus(bool isInteractable, bool isInStore = false)
        {
            _globalView?.UpdateButtonsState(isInteractable, isInStore);
        }
        
        #endregion
    
        #region Private Methods
        
        [Button]
        private void UpdateGlobalViewState(GlobalViewState state, GlobalViewAnimationType animationType, bool isInStore)
        {
            if (state == GlobalViewState.Previous)
            {
                UpdateState(_prevState);
                Animate(animationType);
                return;
            }

            _prevState = _currState;
            UpdateState(state);
            Animate(animationType);
            UpdateCounterBackgrounds(isInStore);
        }

        private void UpdateState(GlobalViewState state)
        {
            switch (state)
            {
                case GlobalViewState.None:
                {
                    CoinCounter.SetState(false);
                    LivesCounter.SetState(false);
                    break;
                }
                case GlobalViewState.CoinsAndLives:
                {
                    CoinCounter.SetState(true);
                    LivesCounter.SetState(true);
                    break;
                }
                case GlobalViewState.CoinsOnly:
                {
                    CoinCounter.SetState(true, true);
                    LivesCounter.SetState(false);
                    break;
                }
                case GlobalViewState.LivesOnly:
                {
                    CoinCounter.SetState(false);
                    LivesCounter.SetState(true, true);
                    break;
                }
            }
            _currState = state;
        }

        private void Animate(GlobalViewAnimationType animationType)
        {
            ContainerRect.DOKill();
            ContainerCanvasGroup.DOKill();
            
            switch (animationType)
            {
                case GlobalViewAnimationType.None:
                {
                    ContainerRect.anchoredPosition = AnimationConfig.ContainerInPos;
                    ContainerCanvasGroup.alpha = 1;
                    break;
                }
                case GlobalViewAnimationType.SlideIn:
                {
                    ContainerRect.anchoredPosition = AnimationConfig.ContainerOutPos;
                    ContainerCanvasGroup.alpha = 1;
                    
                    ContainerRect.DOAnchorPos(AnimationConfig.ContainerInPos, AnimationConfig.ContainerMoveDuration);
                    break;
                }
                case GlobalViewAnimationType.SlideOut:
                {
                    ContainerRect.anchoredPosition = AnimationConfig.ContainerInPos;
                    ContainerCanvasGroup.alpha = 1;
                    
                    ContainerRect.DOAnchorPos(AnimationConfig.ContainerOutPos, AnimationConfig.ContainerMoveDuration);
                    break;
                }
                case GlobalViewAnimationType.FadeIn:
                {
                    ContainerRect.anchoredPosition = AnimationConfig.ContainerInPos;
                    ContainerCanvasGroup.alpha = 0;
                    
                    ContainerCanvasGroup.DOFade(1, AnimationConfig.ContainerFadeDuration);
                    break;
                }
                case GlobalViewAnimationType.FadeOut:
                {
                    ContainerRect.anchoredPosition = AnimationConfig.ContainerInPos;
                    ContainerCanvasGroup.alpha = 1;
                    
                    ContainerCanvasGroup.DOFade(0, AnimationConfig.ContainerFadeDuration);
                    break;
                }
            }
        }

        private void UpdateButtonsState(bool isInteractable, bool isInStore)
        {
            ContainerCanvasGroup.interactable = isInteractable;
            LivesCounter.SetUIState(isInteractable, isInStore);
            CoinCounter.SetUIState(isInteractable, isInStore);
        }

        private void UpdateCounterBackgrounds(bool isInStore)
        {
            CoinCounter.UpdateBackground(isInStore);
            LivesCounter.UpdateBackground(isInStore);
        }
        
        #endregion
    }
    
    public enum GlobalViewState
    {
        None,
        CoinsAndLives,
        CoinsOnly,
        LivesOnly,
        Previous,
    }

    public enum GlobalViewAnimationType
    {
        None,
        SlideIn,
        SlideOut,
        FadeIn,
        FadeOut,
    }
}