using DG.Tweening;
using Sounds;
using UnityEngine;

using TMPro;
using UnityEngine.UI;

namespace UI
{
    public class MainMenuLevelBucket : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private TextMeshProUGUI LevelText;
        [SerializeField] private Animator BucketAnimator;
        [SerializeField] private CanvasGroup CanvasGroup;
        [SerializeField] private Image MainImage;
        [SerializeField] private Sprite HardLevelSprite;
        [SerializeField] private Sprite SuperHardLevelSprite;

        [Header("Button State Refs")] 
        [SerializeField] private GameObject CurrentLevelState;
        [SerializeField] private GameObject LockedLevelState;
        
        [Header("Objects")]
        [SerializeField] private SoundSystem SoundSystem;

        #region Private Variables
        
        private Sequence _fadeSequence;

        private const float CurrentLevelTextYPosition = 64.7f;
        private const float CurrentLevelTextScale = 1.2f;

        #endregion

        #region Monocalls

        private void OnDisable()
        {
            _fadeSequence?.Kill();
        }

        #endregion
        
        #region Public Functions

        public void Init(int level, int actualCurrentLevel, bool isCurrentLevel, bool isHardLevel, bool isSuperLevel)
        {
            SetupUI(level, actualCurrentLevel, isCurrentLevel, isHardLevel, isSuperLevel);
        }

        public void AnimateUnlock(float popSoundDelay)
        {
            BucketAnimator.enabled = true;
            BucketAnimator.Play("LevelUnlocking");
            DOVirtual.DelayedCall(popSoundDelay, () =>
            {
                SoundSystem.PlayPopSound();
            });
        }

        public void AnimateDisappear()
        {
            SoundSystem.PlayBucketDisappearSound();
            BucketAnimator.enabled = true;
            BucketAnimator.Play("BucketDisappear");
        }

        public void AnimateFadeOut(float duration)
        {
            _fadeSequence?.Kill();
            _fadeSequence = DOTween.Sequence();
            
            _fadeSequence.Append(CanvasGroup.DOFade(0, duration));

            _fadeSequence.Play();
        }
        
        #endregion

        #region Private Functions

        private void SetupUI(int level, int actualCurrentLevel, bool isCurrentLevel, bool isHardLevel, bool isSuperLevel)
        {
            LevelText.text = level.ToString();
            CurrentLevelState.SetActive(isCurrentLevel);
            LockedLevelState.SetActive(!isCurrentLevel);
            if (level == actualCurrentLevel)
            {
                if (isHardLevel)
                    MainImage.sprite = HardLevelSprite;
                else if (isSuperLevel)
                    MainImage.sprite = SuperHardLevelSprite;
            }
            
            if (isCurrentLevel) SetCurrentLevelText();
        }

        private void SetCurrentLevelText()
        {
            var textTransform = LevelText.transform;
            textTransform.localPosition = new Vector3(textTransform.localPosition.x, CurrentLevelTextYPosition, textTransform.localPosition.z);
            textTransform.localScale = Vector3.one * CurrentLevelTextScale;
        }

        #endregion
    }
}