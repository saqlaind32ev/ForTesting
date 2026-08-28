using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;

namespace Monetization
{
    // [CreateAssetMenu(fileName = "StoreAnimationConfig", menuName = "Store/Store Animation Config")]
    public class StoreAnimationConfig : ScriptableObject
    {
        [Title("Store Cards")]
        public float SlideOutDuration = 0.6f;
        public Ease SlideOutEase = Ease.InBack;
    }
}