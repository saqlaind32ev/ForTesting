using UnityEngine;

namespace LiveOps
{
    public class GameEventButtonAnimationConfig : ScriptableObject
    {
        [Header("Floater Jump Animation Data")] 
        public float FloaterTotalDuration = 2f;
        public Vector2 FloaterSpawnPosition;
        public Vector2 FloaterDestinationPosition;
        public Vector2 FloaterTextRectStartAnchorPos;
        public float FloaterInitialDelay = 0.2f;
        public float DelayBeforeTextFadeOut = 0.4f;
        public float TextFadeDuration = 0.2f;
        public float TextMoveDuration = 0.1f;
        public float EventButtonPunchScaleDuration = 0.2f;
        public float EventButtonPunchValue = -0.1f;
        
        [Header("Final Reward View Settings")]
        public float OverlayFadeDuration = 0.2f;
        public float TitleScaleDuration = 0.7f;
        public float MainBodyScaleDuration = 0.35f;
        public float DonutScaleUpDuration = 0.3f;
        public float DonutScaleDownDuration = 0.3f;
        public float DonutCountDecrementDuration = 0.7f;
        public float RewardScaleUpDuration = 0.5f;
        public float RewardMoveDuration = 0.7f;
        public float RewardScaleDownDuration = 0.1f;
        public float CloseButtonFadeDuration = 0.3f;
        public float FinalFadeOutDuration = 0.3f;
    }
}