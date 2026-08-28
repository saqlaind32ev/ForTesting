using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

using Core.Utils;
using System.Collections;
using Economy;

namespace Rewards
{
    public class CollectiveRewardsViewAnimation : MonoBehaviour
    {
        [SerializeField] private CollectiveRewardsView CollectiveRewardsView;
        [SerializeField] private Image BackgroundImg;
        [SerializeField] private Image HeaderArtImg;
        [SerializeField] private CanvasGroup HeaderContainerCanvasGroup;
        [SerializeField] private Button FullScreenBtn;
        [SerializeField] private RectTransform BtnTxtRect;
        [SerializeField] private RectTransform DescTxtRect;
        [SerializeField] private RectTransform TitleTextRect;
        [SerializeField] private RectTransform OutOfScreenPoint;
        [SerializeField] private CenteredGridLayout CenteredGridLayout;
        
        [Header("Objects")]
        [SerializeField] private CollectiveRewardsAnimationConfig AnimationConfig;

        private Coroutine _animationRoutine;

        #region Mono Methods

        public void Start()
        {
            PlayInAnimation();
        }

        public void OnDisable()
        {
            StopAnimation();
        }

        #endregion

        #region Private Methods

        private void PlayInAnimation()
        {
            if (_animationRoutine == null)
            {
                _animationRoutine = StartCoroutine(InAnimationRoutine());
            }
        }

        private void StopAnimation()
        {
            if (_animationRoutine != null)
            {
                StopCoroutine(_animationRoutine);
                _animationRoutine = null;
            }
        }

        private void PlayOutAnimation()
        {
            if (_animationRoutine == null)
            {
                _animationRoutine = StartCoroutine(OutAnimationRoutine());
            }
        }

        private void AnimateScale(Transform rect, float endVal, float dur, Ease ease)
        {
            rect.DOScale(endVal, dur).SetEase(ease);
        }

        #endregion

        #region Buttons Callbacks

        public void OnClick()
        {
            Haptics.HapticsSystem.PlayLightHaptic();
            PlayOutAnimation();
        }

        #endregion

        #region IEnumerator

        private IEnumerator InAnimationRoutine()
        {
            var rewardItems = CollectiveRewardsView.GetRewardItems();
            if (rewardItems == null)
            {
                _animationRoutine = null;
                yield break;
            }

            FullScreenBtn.interactable = false;
            BtnTxtRect.localScale = Vector3.zero;
            DescTxtRect.localScale = Vector3.zero;

            if (!CollectiveRewardsView.HasHeaderArt)
            {
                TitleTextRect.localScale = Vector3.zero;
                AnimateScale(TitleTextRect, 1f, AnimationConfig.TextScaleDuration, AnimationConfig.TextScaleEase);

                yield return new WaitForSeconds(AnimationConfig.TextScaleDelay);
            }

            AnimateScale(DescTxtRect, 1f, AnimationConfig.TextScaleDuration, AnimationConfig.TextScaleEase);

            yield return new WaitForSeconds(AnimationConfig.TextScaleDelay);

            foreach (var item in rewardItems)
            {
                AnimateScale(item.transform, 1f, AnimationConfig.RewardItemScaleDuration, AnimationConfig.RewardItemScaleEase);

                yield return new WaitForSeconds(AnimationConfig.RewardItemsScaleDelay);
            }

            AnimateScale(BtnTxtRect, 1f, AnimationConfig.TextScaleDuration, AnimationConfig.TextScaleEase);

            yield return new WaitForSeconds(AnimationConfig.TextScaleDuration);

            FullScreenBtn.interactable = true;
            _animationRoutine = null;
        }

        private IEnumerator OutAnimationRoutine()
        {
            FullScreenBtn.interactable = false;
            CenteredGridLayout.enabled = false;
            BtnTxtRect.localScale = Vector3.zero;
            DescTxtRect.localScale = Vector3.zero;
            TitleTextRect.localScale = Vector3.zero;
            HeaderArtImg.DOFade(0f, AnimationConfig.HeaderArtFadeDuration);
            HeaderContainerCanvasGroup.DOFade(0f, AnimationConfig.HeaderArtFadeDuration);

            var rewardItems = CollectiveRewardsView.GetRewardItems();

            BackgroundImg.DOFade(0f, AnimationConfig.BackgroundImgFadeDuration).SetDelay(0.2f);

            foreach (var item in rewardItems)
            {
                item.transform.DOMove(OutOfScreenPoint.position, AnimationConfig.RewardItemMoveDuration)
                    .SetEase(AnimationConfig.RewardItemMoveEase);
                    //.OnComplete(() => Feedbacks.Instance.BoosterClaim.PlayFeedbacks());

                yield return new WaitForSeconds(AnimationConfig.RewardItemMoveDelay);
            }

            var delay = AnimationConfig.RewardItemMoveDuration - AnimationConfig.RewardItemMoveDelay;

            EconomyAnimationEvents.PlayCoinCounterTextAnimation();

            yield return new WaitForSeconds(delay + 0.2f);

            CollectiveRewardsView.OnClick();
            _animationRoutine = null;
            yield break;
        }

        #endregion
    }
}