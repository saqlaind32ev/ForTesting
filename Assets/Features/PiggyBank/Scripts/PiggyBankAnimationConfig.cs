using UnityEngine;

using DG.Tweening;

namespace PiggyBank
{
    // [CreateAssetMenu(fileName = "PiggyBankAnimationConfig", menuName = "PiggyBank/PiggyBankAnimationConfig")]
    public class PiggyBankAnimationConfig : ScriptableObject
    {
        [Header("Scale Up")]
        public float ScaleUpDuration;
        public float ScaleUpTarget;
        public Ease ScaleUpEase;
        
        [Header("Scale Down")]
        public float ScaleDownDuration;
        public Ease ScaleDownEase;
        
        [Header("Floater")]
        public float FloaterDuration;
        public float FloaterVerticalMovement;
        public Ease FloaterEase;
        public float FloaterDelay;
        public float FloaterDisappearDuration;
    }
}