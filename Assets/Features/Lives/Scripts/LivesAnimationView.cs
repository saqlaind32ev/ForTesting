using System;
using UnityEngine;
using System.Collections.Generic;

using DG.Tweening;
using Economy;
using Haptics;

namespace Lives
{
    public class LivesAnimationView : MonoBehaviour
    {
        [Header("UI Refs")] 
        [SerializeField] private Transform HeartEndPos;
        [SerializeField] private List<Transform> Hearts;
        
        [Header("Objects")]
        [SerializeField] private LivesRefillAnimConfig LivesRefillAnimConfig;

        #region Private Variables

        private bool _isInGame;
        private Sequence _animationSequence;
        private static LivesAnimationView _loadedPrefab;

        #endregion
        
        #region Public Functions
        
        public static LivesAnimationView Create(int rewardedLives, bool isInGame, Action callback)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<LivesAnimationView>("LivesAnimationView");
            }
            
            var livesAnimationView = Instantiate(_loadedPrefab);
            livesAnimationView.Init(rewardedLives, isInGame, callback);

            return livesAnimationView;
        }
        
        #endregion
        
        #region Private Functions
        
        private void Init(int additionalLives, bool isInGame, Action callback)
        {
            _isInGame = isInGame;
            
            _animationSequence?.Kill();
            _animationSequence = DOTween.Sequence();

            int loopCount = Mathf.Min(additionalLives, Hearts.Count);
            
            for (int i = 0; i < loopCount; i++)
            {
                Hearts[i].gameObject.SetActive(true);
                var sequence = PlayMoveAnimation(Hearts[i]);
                _animationSequence.Join(sequence.SetDelay(LivesRefillAnimConfig.NextHeartDelay * i - LivesRefillAnimConfig.NextHeartDelayFactor));
            }

            _animationSequence.AppendInterval(0.3f);
            _animationSequence.AppendCallback(() => callback?.Invoke());
            _animationSequence.AppendInterval(0.7f);
            _animationSequence.OnComplete(() => Destroy(gameObject));
        }

        private Sequence PlayMoveAnimation(Transform heartTransform)
        {
            Vector3 endPos = HeartEndPos.localPosition;
            float xOffset = LivesRefillAnimConfig.XOffset;
            if (_isInGame)
            {
                endPos.x = 0;
            }
            
            Vector3 startPos = heartTransform.localPosition;
            var inControlPoint = new Vector3(endPos.x - xOffset,
                endPos.y - LivesRefillAnimConfig.YOffset, endPos.z);
            var outControlPoint = new Vector3(startPos.x - xOffset,
                startPos.y + LivesRefillAnimConfig.YOffset, startPos.z);
            Vector3[] path = { endPos, outControlPoint, inControlPoint };
            
            Sequence heartAnimationSequence = DOTween.Sequence();

            heartAnimationSequence.Append(heartTransform.DOScale(Vector3.one * LivesRefillAnimConfig.StartScaleVal, LivesRefillAnimConfig.ScaleDuration));

            heartAnimationSequence.Append(heartTransform
                .DOScale(LivesRefillAnimConfig.EndScaleVal, LivesRefillAnimConfig.MoveDuration)
                .SetDelay(LivesRefillAnimConfig.Delay)
                .SetEase(LivesRefillAnimConfig.EaseType));

            heartAnimationSequence.Join(heartTransform
                .DOLocalPath(path, LivesRefillAnimConfig.MoveDuration, PathType.CubicBezier)
                .SetEase(LivesRefillAnimConfig.EaseType)
                .SetDelay(LivesRefillAnimConfig.Delay));

            heartAnimationSequence.OnComplete(() =>
            {
                EconomyAnimationEvents.PlayLivesCounterJumpAnimation();
                HapticsSystem.PlayLightHaptic();
                Feedbacks.Instance.LivesReward.PlayFeedbacks();
                heartTransform.gameObject.SetActive(false);
            });

            return heartAnimationSequence;
        }
        
        #endregion
    }
}
