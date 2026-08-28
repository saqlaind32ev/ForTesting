using Haptics;
using Sounds;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace UI
{
    public class ToggleButton : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private OptionType Type;
        [SerializeField] private Button Button;
        [SerializeField] private Transform TogglePill;
        [SerializeField] private GameObject OnBackground;
        [SerializeField] private GameObject OffBackground;
        
        [Header("Objects")]
        [SerializeField] private BackgroundSounds BackgroundSounds;
        [SerializeField] private SoundSystem SoundSystem;
        
        private bool _isEnabled;
        private Sequence _feedbackSequence;

        private const float PositionX = 60f;
        private const float ToggleDuration = 0.05f;
        private const float OriginalScale = 0.8f;
        private const float ClickScaleDuration = 0.15f;
        private const float ButtonClickScale = 0.85f;

        #region Mono

        private void OnEnable()
        {
            Button.onClick.AddListener(OnButtonPressed);
            
            SetState();
            SetUi();
        }

        private void OnDisable()
        {
            Button.onClick.RemoveListener(OnButtonPressed);
        }

        #endregion

        #region Private Methods

        private void Toggle()
        {
            switch (Type)
            {
                case OptionType.Music: SoundSettings.ToggleMusic(); break;
                case OptionType.Sound: SoundSettings.ToggleSound(); break;
                case OptionType.Vibration: HapticsSystem.ToggleHaptics(); break;
            }
            SoundSystem.PlayButtonClickSound();

            UpdateToggle();
        }

        private void UpdateToggle()
        {
            SetState();
            
            OffBackground.SetActive(!_isEnabled);

            if (TogglePill != null)
            {
                PillToggleAnimation();
                OnBackground.SetActive(_isEnabled);
            }
            else
                ButtonToggleAnimation();
        }

        private void SetState()
        {
            switch (Type)
            {
                case OptionType.Music:
                {
                    _isEnabled = SoundSettings.IsMusicEnabled;
                    if (_isEnabled)
                        BackgroundSounds.PlayCurrentlyPlayingMusic();
                    else
                        BackgroundSounds.StopCurrentlyPlayingMusic();
                    break;
                }
                case OptionType.Sound:
                {
                    _isEnabled = SoundSettings.IsSoundEnabled;
                    break;
                }
                case OptionType.Vibration: _isEnabled = HapticsSystem.IsHapticEnabled; break;
            }
        }

        private void SetUi()
        {
            OffBackground.SetActive(!_isEnabled);
            if (OnBackground != null) OnBackground.SetActive(_isEnabled);
            
            if (TogglePill != null) TogglePill.localPosition = new Vector3(PositionX * (_isEnabled ? 1 : -1), TogglePill.localPosition.y, TogglePill.localPosition.z);
        }
        
        private void PillToggleAnimation()
        {
            _feedbackSequence?.Kill();
            _feedbackSequence = DOTween.Sequence();

            if (!_isEnabled) _feedbackSequence.Append(TogglePill.DOLocalMoveX(PositionX * -1, ToggleDuration));
            else _feedbackSequence.Append(TogglePill.DOLocalMoveX(PositionX, ToggleDuration));
        }

        private void ButtonToggleAnimation()
        {
            _feedbackSequence?.Kill();
            _feedbackSequence = DOTween.Sequence();

            _feedbackSequence.Append(transform.DOScale(OriginalScale * ButtonClickScale, ClickScaleDuration)
                .SetEase(Ease.OutSine));
            _feedbackSequence.Append(transform.DOScale(OriginalScale, ClickScaleDuration)
                .SetEase(Ease.OutBack));
        }

        #endregion

        #region Callbacks

        private void OnButtonPressed()
        {
            HapticsSystem.PlayLightHaptic();
            Toggle();
        }

        #endregion
       

        private enum OptionType
        {
            Music,
            Sound,
            Vibration,
        }
    }
}