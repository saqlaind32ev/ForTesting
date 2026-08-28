using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using MainMenu;
using UnityEngine;

namespace Profile
{
    public class ProfileItemsRewardView : MonoBehaviour
    {
        [Header("UI References")] 
        [SerializeField] private Transform TargetTransform;
        
        [Header("Prefabs")]
        [SerializeField] private MainMenuProfileRewardItem ProfileRewardItemPrefab;
        
        [Header("Objects")]
        [SerializeField] private UserProfileAvatars UserProfileAvatars;
        [SerializeField] private UserProfile UserProfile;
        [SerializeField] private ProfileAnimationConfig AnimationConfig;

        #region Private Variables

        private Sequence _rewardSequence;

        #endregion

        #region Public Coroutines

        public IEnumerator ShowNewProfileItems(IMainMenuView listener)
        {
            yield return listener.CanOpenView();

            var newProfileItems = UserProfile.GetUnseenProfileItems();
            
            if (newProfileItems.Count == 0) yield break;
            
            var rewardItems = new List<MainMenuProfileRewardItem>();

            for (int i = 0; i < newProfileItems.Count; i++)
            {
                var rewardItem = Instantiate(ProfileRewardItemPrefab, transform);
                rewardItem.Init(newProfileItems[i].ItemSprite, TargetTransform);
                rewardItems.Add(rewardItem);
            }
            
            AnimateRewardSequence(rewardItems, listener);
            UserProfile.MarkProfileItemAsSeen(newProfileItems);
        }

        #endregion

        #region Private Functions

        private void AnimateRewardSequence(List<MainMenuProfileRewardItem> rewardItems, IMainMenuView listener)
        {
            _rewardSequence?.Kill();
            _rewardSequence = DOTween.Sequence();
            
            Vector3 targetPos = TargetTransform.localPosition;
            int count = rewardItems.Count;

            for (int i = 0; i < count; i++)
            {
                _rewardSequence.Join(rewardItems[i].transform
                    .DOScale(AnimationConfig.ScaleUpTarget, AnimationConfig.ScaleUpDuration)
                    .SetEase(Ease.OutBack));
            }
            
            float totalScalePhaseTime = (count - 1) * AnimationConfig.ItemMoveInterval;
            _rewardSequence.AppendInterval(totalScalePhaseTime);
            
            for (int i = 0; i < count; i++)
            {
                var item = rewardItems[i];
                var rewardTransform = item.transform;
                Vector3 startPos = rewardTransform.localPosition;
                
                Vector3 midPoint = (startPos + targetPos) / 2f;
                
                float curveForce = Random.Range(AnimationConfig.MinCurve, AnimationConfig.MaxCurve);
                
                Vector3 controlPoint = midPoint + new Vector3(curveForce, 0, 0);
                Vector3[] path = new Vector3[] { controlPoint, targetPos };
                
                _rewardSequence.Join(rewardTransform.DOLocalPath(path, AnimationConfig.MoveDuration, PathType.CatmullRom)
                    .SetEase(AnimationConfig.MoveEase)
                    .SetDelay(AnimationConfig.ItemMoveInterval)
                    .OnComplete(() =>
                    {
                        Feedbacks.Instance.BoostersClaim.PlayFeedbacks();
                        listener?.PlayProfileButtonImpact();
                        item.PlayMergeParticlesAndDeactivate();
                    }));
        
                _rewardSequence.Join(rewardTransform.DOScale(AnimationConfig.ScaleUpTarget, AnimationConfig.ScaleUpDuration)
                    .SetEase(Ease.OutBack)
                    .SetDelay(AnimationConfig.ItemMoveInterval));
            }
            
            _rewardSequence.Play();
        }

        #endregion
    }
}