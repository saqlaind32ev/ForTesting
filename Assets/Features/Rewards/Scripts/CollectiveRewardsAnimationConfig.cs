using DG.Tweening;
using UnityEngine;

namespace Rewards
{
    // [CreateAssetMenu(fileName = "CollectiveRewardsAnimationConfig", menuName = "Rewards/Collective Rewards Animation Config")]
    public class CollectiveRewardsAnimationConfig : ScriptableObject
    {
        public float TextScaleDuration;
        public Ease TextScaleEase;
        public float TextScaleDelay;
        public float RewardItemScaleDuration;
        public Ease RewardItemScaleEase;
        public float RewardItemsScaleDelay;
        public float RewardItemMoveDuration;
        public Ease RewardItemMoveEase;
        public float RewardItemMoveDelay;
        public float BackgroundImgFadeDuration;
        public float HeaderArtFadeDuration;
    }
}