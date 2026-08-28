using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Profile
{
    public class MainMenuProfileRewardItem : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Image RewardImage;
        [SerializeField] private GameObject MergeParticles;
        
        [Header("Objects")]
        [SerializeField] private ProfileAnimationConfig AnimationConfig;

        #region Private Variables

        private Vector3 _targetPosition;
        private Sequence _rewardSequence;

        #endregion

        #region Monocalls

        private void OnDisable()
        {
            _rewardSequence?.Kill();
        }

        #endregion

        #region Public Functions

        public void Init(Sprite rewardSprite, Transform targetPosition)
        {
            _targetPosition = targetPosition.localPosition;
            RewardImage.sprite = rewardSprite;
        }

        public void PlayMergeParticlesAndDeactivate()
        {
            RewardImage.gameObject.SetActive(false);
            MergeParticles.SetActive(true);
            DOVirtual.DelayedCall(1f, Hide);
        }

        #endregion

        #region Private Functions

        private void Hide()
        {
            Destroy(gameObject);
        }

        #endregion
    }
}