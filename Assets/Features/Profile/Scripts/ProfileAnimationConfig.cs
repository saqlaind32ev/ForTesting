using DG.Tweening;
using UnityEngine;

namespace Profile
{
    // [CreateAssetMenu(fileName = "ProfileAnimationConfig", menuName = "Profile/ProfileAnimationConfig")]
    public class ProfileAnimationConfig : ScriptableObject
    {
        [Header("Locked Floater Animation")]
        public float FloaterDuration = 0.4f;
        public float FloaterDelay = 0.5f;
        public float FloaterVerticalMovement = 70;
        public float FloaterDisappearDuration = 0.2f;
        public Ease FloaterEase = Ease.OutCubic;
        public Vector3 FloaterInitialPosition;
        
        [Header("Items Reward Animation")]
        public float ItemMoveInterval = 0.2f;
        public float MoveDuration;
        public Ease MoveEase;
        public float MinCurve = 50f;
        public float MaxCurve = 150f;
        public float ScaleUpTarget = 1.2f;
        public float ScaleUpDuration = 0.3f;

        [Header("Profile Button Impact Animation")] 
        public float ButtonScaleUp = 1.2f;
        public float ButtonScaleDuration = 0.2f;
        
        [Header("Item Selection View Scroll Animation")]
        public float ScrollDuration = 0.5f;
        public Ease ScrollEase = Ease.OutSine;
        
        [Header("Profile Item Unlock Animation")]
        public float ItemScaleUp = 1.1f;
        public float ItemScaleDuration = 0.15f;
        public Ease ItemScaleUpEase = Ease.OutSine;
        public Ease ItemScaleDownEase = Ease.InSine;

        [Header("Username Floater Animation")] 
        public float InvalidUsernameFloaterVerticalMovement = 600f;
        public float InvalidUsernameFloaterDuration = 0.4f;
        public Ease InvalidUsernameFloaterEase = Ease.OutCubic;
        public float InvalidUsernameFloaterDelay = 0.5f;
        public float InvalidUsernameFloaterDisappearDuration = 0.2f;
    }
}