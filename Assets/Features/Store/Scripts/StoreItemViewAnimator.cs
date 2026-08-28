using System;

using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;

using Core.Utils;

namespace Monetization
{
    public class StoreItemViewAnimator : MonoBehaviour
    {
        [SerializeField] private RectTransform ContainerRect;
        [SerializeField] private StoreAnimationConfig AnimationConfig;

        private Tween _slideOutTween;

        #region Mono Methods

        private void OnDisable()
        {
            KillTweens();
        }
        
        #endregion
        
        #region Public Methods

        [Button]
        public void SlideOut(Action onComplete)
        {
            KillTweens();

            var outPos = -CustomUtilities.GetOffScreenOffset() - ContainerRect.sizeDelta.x;
            _slideOutTween = ContainerRect.DOAnchorPosX(outPos, AnimationConfig.SlideOutDuration)
                .SetEase(AnimationConfig.SlideOutEase).OnComplete(() => onComplete?.Invoke());
        }
        
        #endregion

        #region Private Methods

        private void KillTweens()
        {
            _slideOutTween?.Kill();
        }

        #endregion
    }
}