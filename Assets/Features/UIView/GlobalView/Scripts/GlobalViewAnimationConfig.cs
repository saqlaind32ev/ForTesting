using UnityEngine;

namespace UI
{
    // [CreateAssetMenu(fileName = "GlobalViewAnimationConfig", menuName = "GlobalView/GlobalViewAnimationConfig")]
    public class GlobalViewAnimationConfig : ScriptableObject
    {
        public Vector3 ContainerInPos;
        public Vector3 ContainerOutPos;
        public float ContainerMoveDuration;
        public float ContainerFadeDuration;
    }
}