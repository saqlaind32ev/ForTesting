using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using DG.Tweening;
using Sounds;

namespace UI
{
    public class ButtonClick : MonoBehaviour, IPointerDownHandler
    {
        [Header( "UI References" )]
        [SerializeField] private Button Button;
        [SerializeField] private Animator ButtonAnimator;
        [SerializeField] private Transform ButtonTransform;

        [Header("Objects")] 
        [SerializeField] private SoundSystem SoundSystem;
        
        [Header( "Settings" )]
        [SerializeField] private bool CanPlayCTA;
        [SerializeField] private bool CanPlaySound = true;
        [SerializeField] private bool CanPlayHaptic = true;
        [SerializeField] private bool CanPlayClickTween = false;
        
        #region Private Variables

        private bool _isInteractable = true;
        private Sequence _clickSequence;
        private const float ClickScaleDuration = 0.15f;
        private const float ButtonClickScale = 0.85f;
        
        #endregion

        #region Mono

        private void OnEnable()
        {
            if (CanPlayCTA)
            {
                ButtonAnimator.SetBool("IsCTA", true);
            }
        }

        private void OnDisable()
        {
            _clickSequence?.Kill();
        }

        #endregion

        #region Public Functions

        public void SetCanPlayCTA(bool canPlay)
        {
            ButtonAnimator.SetBool("IsCTA", canPlay);
        }

        #endregion

        #region IPointer Interface

        public void OnPointerDown(PointerEventData eventData)
        {
            if (Button != null && !Button.interactable)
                return;

            PlayFeedbacks();
        }

        public void SetInteractable(bool interactable)
        {
            _isInteractable = interactable;
        }

        #endregion

        #region Private Functions

        private void PlayFeedbacks()
        {
            PlayHaptic();
            if (!_isInteractable) return;
            PlaySounds();
            PlayAnimation();
        }
        
        private void PlayAnimation()
        {
            if (ButtonAnimator != null)
                ButtonAnimator.Play("Button-Press");
            else if (CanPlayClickTween) 
                ButtonPressTween();
        }

        private void PlaySounds()
        {
            if (CanPlaySound)
            {
                SoundSystem.PlayButtonClickSound();
            }
        }
        
        private void PlayHaptic()
        {
            if (CanPlayHaptic) Haptics.HapticsSystem.PlayLightHaptic();
        }

        private void ButtonPressTween()
        {
            _clickSequence?.Kill();
            _clickSequence = DOTween.Sequence();
            
            _clickSequence.Append(ButtonTransform.DOScale(Vector3.one * ButtonClickScale, ClickScaleDuration).SetEase(Ease.OutSine));
            _clickSequence.Append(ButtonTransform.DOScale(Vector3.one, ClickScaleDuration).SetEase(Ease.OutBack));
        }

        #endregion
    }
}
