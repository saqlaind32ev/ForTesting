using DG.Tweening;
using UnityEngine;

namespace Gameplay
{
    // [CreateAssetMenu(fileName = "LevelStartAnimationConfig", menuName = "Gameplay/LevelStartAnimationConfig")]
    public class LevelStartAnimationConfig : ScriptableObject
    {
        [Header("Positions")]
        public Vector3 HeaderInitialPosition = new (0, 1598, 0);
        public Vector3 BottomInitialPosition = new (0, -1638, 0);
        public Vector3 HeaderTargetPosition = new (0, 1230, 0);
        public Vector3 BottomTargetPosition = new (0, -1218, 0);
        public float BottomInitialY = -200;
        public float BottomTargetY = 0;
        
        [Header("Duration")]
        public float MoveDuration = 0.4f;
        public float InitialDelay = 0.2f;
        
        [Header("Move Ease")]
        public Ease MoveInEase = Ease.OutSine;
        public Ease MoveOutEase = Ease.InSine;
    }
}
