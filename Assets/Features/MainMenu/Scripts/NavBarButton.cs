using UnityEngine;
using UnityEngine.UI;

using DG.Tweening;
using Sounds;
using TMPro;

namespace MainMenu
{
    public class NavBarButton : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private Button Button;
        [SerializeField] private Animator ButtonAnimator;
        [SerializeField] private Image ActiveTabImage;
        [SerializeField] private RectTransform ActiveIconRect;
        [SerializeField] private TextMeshProUGUI ActiveText;
        [SerializeField] private RectTransform ActiveContainerRect;
        [SerializeField] private RectTransform ComingSoonRect;
        
        [Header("Config")]
        [SerializeReference] private NavBarButtonType ButtonType;
        
        [Header("Objects")]
        [SerializeField] private SoundSystem SoundSystem;

        #region Private Variables

        private IMainMenuBar _listener;
        private Sequence _actionButtonSequence;
        private Sequence _comingSoonSequence;
        private Vector3 _defaultPosition;

        #endregion

        #region Properties

        public NavBarButtonType NavBarItem => ButtonType;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            Button.onClick.AddListener(OnButtonPressed);
        }

        private void OnDisable()
        {
            Button.onClick.RemoveListener(OnButtonPressed);
        }

        #endregion

        #region Public Functions

        public void Init(IMainMenuBar listener)
        {
            _listener = listener;
            _defaultPosition = ActiveContainerRect.localPosition;
            if (ButtonType != NavBarButtonType.Leaderboard)
                AnimateButton(ButtonType == NavBarButtonType.Home);
        }

        public void AnimateButton(bool isSelected)
        {
            if (ButtonAnimator == null)
            {
                DisplayComingSoon(true);
                return;
            }
            
            _actionButtonSequence?.Kill();
            _actionButtonSequence = DOTween.Sequence();
            
            var tabFadeTarget = isSelected ? 1 : 0;
            var scaleTarget = isSelected ? Vector3.one : Vector3.zero;
            var textFadeTarget = isSelected ? 1 : 0;
            var containerMoveTarget = isSelected ? 0 : -50;
            var moveDuration = isSelected ? 0.5f : 0.25f;
            var moveEase = isSelected ? Ease.OutBack : Ease.InBack;
            
            _actionButtonSequence.Append(ActiveContainerRect.DOLocalMoveY(_defaultPosition.y + containerMoveTarget, moveDuration)
                .SetEase(moveEase));
            _actionButtonSequence.Join(ActiveTabImage.DOFade(tabFadeTarget, 0.15f));
            _actionButtonSequence.Join(ActiveIconRect.DOScale(scaleTarget, 0.25f));
            _actionButtonSequence.Join(ActiveText.DOFade(textFadeTarget, 0.25f));
            
            _actionButtonSequence.Play();
        }

        #endregion

        #region Private Functions

        private void DisplayComingSoon(bool showPopup)
        {
            if (ComingSoonRect == null) return;
            
            _comingSoonSequence?.Kill();
            _comingSoonSequence = DOTween.Sequence();
            
            var targetScale = showPopup ? Vector3.one : Vector3.zero;

            _comingSoonSequence.Append(ComingSoonRect.transform.DOScale(targetScale, .2f)
                .SetEase(Ease.OutBack));
            if (showPopup)
            {
                _comingSoonSequence.AppendInterval(2f);
                _comingSoonSequence.AppendCallback(() => DisplayComingSoon(false));
            }
            _comingSoonSequence.Play();
            _comingSoonSequence.OnKill(() => ComingSoonRect.transform.localScale = targetScale);
        }

        #endregion

        #region Button Callbacks

        private void OnButtonPressed()
        {
            Haptics.HapticsSystem.PlayLightHaptic();
            SoundSystem.PlayButtonClickSound();
            if (ButtonType == NavBarButtonType.Leaderboard)
            {
                DisplayComingSoon(true);
                return;
            }
            _listener?.SelectNavBarButton(this);
        }

        #endregion
    }

    public enum NavBarButtonType
    {
        Home,
        Shop,
        Leaderboard,
    }
}