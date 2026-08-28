using DG.Tweening;
using UnityEngine;

namespace UI
{
    // [CreateAssetMenu(fileName = "LevelCompleteAnimationConfig", menuName = "Gameplay/LevelCompleteAnimationConfig")]
    public class LevelCompleteAnimationConfig : ScriptableObject
    {
        [Header("Mechanic Progress Bar")] 
        public float BarPopupDelay;
        public float BarPopupDuration = 0.7f;
        public Ease BarPopupEase = Ease.OutBack;
        public float BarFillDuration = 0.8f;
        
        [Header("Mechanic Unlock Background Fade In/Out")]
        public float BarFadeOutDuration = 0.3f;
        public float NewBackgroundFadeInDuration;
        
        [Header("New Mechanic Image Move")]
        public Vector3 ImageMovePosition;
        public float ImageMoveDuration = 0.5f;
        public float ImageScale = 1.2f;
        
        [Header("New Mechanic Jump")]
        public float ImageJumpY = 10;
        public Ease ImageJumpDownEase = Ease.OutBack;
        public float ImageJumpDuration = 0.3f;

        [Header("Main Menu Bucket Disappear")] 
        public float InitialDelay = 0.5f;
        
        [Header("Main Menu Bucket Activate")]
        public float BackgroundMoveDistance = 290f;
        public Ease BackgroundMoveEase = Ease.OutSine;
        public float BackgroundMoveDuration = 0.8f;
        public float CactusPopSoundDelay = 0.6f;
    }
}
