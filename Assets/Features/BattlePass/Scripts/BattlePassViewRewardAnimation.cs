using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

using Core.Utils;
using Mindstorm.CustomExtensions;
using Mindstorm.Store;

namespace BattlePass
{
    public class BattlePassViewRewardAnimation : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Transform AnimationIconsParent;
        [SerializeField] private List<Image> AnimationIcons;
        [SerializeField] private List<TextMeshProUGUI> AnimationAmountText;
        [SerializeField] private List<CanvasGroup> AnimationCanvasGroups;
        
        [Header("Objects")]
        [SerializeField] private BattlePassAnimationConfig AnimationConfig;

        #region Public Methods
        
        public void PlayRewardAnimation(RectTransform rectTransform,RectTransform viewportRectTransform,List<IAPReward> rewards)
        {
            StartCoroutine(RewardCollectAnimation(rectTransform, viewportRectTransform, rewards));
        }
        
        #endregion
        
        #region Private Methods
        
        private IEnumerator RewardCollectAnimation(RectTransform rectTransform,RectTransform viewportRectTransform,List<IAPReward> rewards)
        {
            AnimationIconsParent.transform.localPosition =viewportRectTransform.InverseTransformPoint(rectTransform.position);
            SetRewardBeforeAnimation(rewards);
            for (int i = 0; i < rewards.Count; i++)
            {
                var icon = AnimationIcons[i];
                icon.transform.DOScale(Vector3.one,AnimationConfig.ScaleDuration);
                yield return new WaitForSeconds(0.2f);
                icon.transform.DOLocalMoveY(AnimationConfig.Move_Y_Offset,AnimationConfig.MoveDuration)
                    .SetEase(AnimationConfig.RewardAnimationEase);
                AnimationCanvasGroups[i].DOFade(0f, AnimationConfig.FadeDuration)
                    .SetDelay(AnimationConfig.FadeDelay);
                yield return new WaitForSeconds(AnimationConfig.IntervalDuration);
            }

            yield return new WaitForSeconds(AnimationConfig.WaitBeforeReseting);
            foreach (var icon in AnimationIcons)
            {
                icon.gameObject.SetActive(false);
            }
            BattlePassAnimation.AddToPool(this);

        }

        private void SetRewardBeforeAnimation(List<IAPReward>rewards)
        {
            for (int i = 0; i < rewards.Count; i++)
            {
                var icon = AnimationIcons[i];
                icon.transform.localPosition = Vector3.zero;
                AnimationCanvasGroups[i].SetAlpha(1);
                icon.transform.localScale = Vector3.zero;
                icon.gameObject.SetActive(true);
                
                var reward = rewards[i];
                icon.sprite = reward.RewardType.GetIcon;
                
                AnimationAmountText[i].text = GetAmountText(reward);
                AnimationAmountText[i].gameObject.SetActive(!reward.RewardType.IsCardPack);
            }
        }

        private string  GetAmountText(IAPReward reward)
        {
            if (reward.RewardType.IsTimeBasedReward)
                return CustomUtilities.TimeFromSecondsSingleLetter(reward.RewardAmount);
            return $"{reward.RewardAmount}";
        }
        
        #endregion
    }
}