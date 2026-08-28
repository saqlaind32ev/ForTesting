using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

using Mindstorm.Store;
using Sirenix.OdinInspector;

namespace BattlePass
{
    public class BattlePassAnimation: MonoBehaviour
    {
        [SerializeField] private BattlePassAnimationConfig AnimationConfig;
        [SerializeField] private RectTransform ViewportRectTransform;
        [SerializeField] private RectTransform ContentContainer;
        [SerializeField] private ScrollRect ScrollRect;
        [SerializeField] private RectTransform FillBarTransform;
        [SerializeField] private GameObject FillBarStarParticles;
        [SerializeField] private CanvasGroup FillBarCanvasGroup;
        [SerializeField] private RectTransform ButtonBar;

        private readonly float _cardHeight = 350f;
        private readonly float ButtonHideBarHeight = 40f;
        private readonly float ButtonHideViewportHeight= 1730f;
        private readonly float FillBarLastCheckpointPosY = -12141.29f;

        private static List<BattlePassViewRewardAnimation> _rewardAnimationPool;

        #region Public Methods
        
        public static void PlayRewardCollectAnimation(RectTransform rectTransform, RectTransform viewportRect, List<IAPReward> rewards)
        {
            if (_rewardAnimationPool == null)
            {
                _rewardAnimationPool = new List<BattlePassViewRewardAnimation>();
            }

            BattlePassViewRewardAnimation animationObject;
            
            if (_rewardAnimationPool.Count == 0 || _rewardAnimationPool[0] == null)
            {
                _rewardAnimationPool.Clear();
                var _loadedPrefab = Resources.Load<BattlePassViewRewardAnimation>("BattlePassViewRewardAnimation");
                animationObject = Instantiate(_loadedPrefab,viewportRect);
            }
            else
            {
                animationObject = _rewardAnimationPool[0];
                _rewardAnimationPool.RemoveAt(0);
            }
            animationObject.PlayRewardAnimation(rectTransform, viewportRect, rewards);
        }

        public static void AddToPool(BattlePassViewRewardAnimation animation)
        {
            _rewardAnimationPool.Add(animation);
        }

        public void ScrollAnimation()
        {
            ScrollRect.verticalNormalizedPosition = AnimationConfig.NormalizedScrollStartPosition;
            ScrollRect.DOVerticalNormalizedPos(1, AnimationConfig.ScrollDuration);
        }
        
        public float ScrollAnimation(int cardIndex, int cardsCount, float duration)
        {
            float offsetConstant = Mathf.Max(0, 1f - Mathf.Floor(4f * cardIndex / cardsCount) * 0.15f);
            
            float percentageMove = 1 - ((float)(cardIndex - offsetConstant) / cardsCount);
            float speed = (ScrollRect.verticalNormalizedPosition - percentageMove) / AnimationConfig.ScrollTime;
            ScrollRect.DOVerticalNormalizedPos(percentageMove, speed);

            return speed;
        }

        public void SetScrollPosition(int cardIndex,int cardsCount)
        {
            float targetPos = 1-((float)(cardIndex) / cardsCount);
            ScrollRect.verticalNormalizedPosition = targetPos;
        }

        public void SetScrollPosition(int value)
        {
            ScrollRect.verticalNormalizedPosition = value;
        }

        public IEnumerator FillBarHideAnimation()
        {
            yield return new WaitForSeconds(0.5f);
            FillBarCanvasGroup.DOFade(0, 0.5f);
        }

        public IEnumerator ButtonBarShrinkAnimation()
        {
            ButtonBar.DOSizeDelta(new Vector2(ButtonBar.sizeDelta.x, ButtonHideBarHeight), 0.2f);
            ViewportRectTransform.DOSizeDelta(new Vector2(ViewportRectTransform.sizeDelta.x, ButtonHideViewportHeight),
                0.2f);
            yield return new WaitForSeconds(0.2f);
        }

        public void ShrinkButtonBar()
        {
            ButtonBar.sizeDelta = new Vector2(ButtonBar.sizeDelta.x, ButtonHideBarHeight);
            ViewportRectTransform.sizeDelta = new Vector2(ViewportRectTransform.sizeDelta.x, ButtonHideViewportHeight);
        }
        
        #endregion

        #region Debug Functions

        [Button]
        private void PlayScrollAnimation()
        {
            DOVirtual.DelayedCall(0.5f, ScrollAnimation);
        }

        #endregion
    }
}