using DG.Tweening;
using UnityEngine;

namespace Lives
{
    //[CreateAssetMenu(fileName = "LivesRefillAnimConfig", menuName = "Life/Life Refill Animation Config")]
    public class LivesRefillAnimConfig : ScriptableObject
    {
        public Ease EaseType = Ease.InSine;
        public float MoveDuration = 0.6f;
        public float ScaleDuration = 0.3f;
        public float Delay = 0.02f;
        public float StartScaleVal = 1.5f;
        public float EndScaleVal = 0.5f;
        public float XOffset = 4;
        public float YOffset = 2;
        public float NextHeartDelay = 0.05f;
        public float NextHeartDelayFactor => NextHeartDelay / 2;
    }
}