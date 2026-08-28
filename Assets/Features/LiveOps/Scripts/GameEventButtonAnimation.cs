using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using DG.Tweening;
using Sirenix.OdinInspector;

namespace LiveOps
{
    public class GameEventButtonAnimation : MonoBehaviour
    {
        /*[Header("Collection Items")] 
        [SerializeField] private List<LiveOpsMainMenuFloaterJumpAnim> AnimatingItems;
        [SerializeField] private TextMeshProUGUI RewardAmountText;
        [SerializeField] private RectTransform RewardAmountRectTransform;
        [SerializeField] private ParticleSystem CollectionParticle;
        [SerializeField] private RectTransform DonutCrazeButtonIcon;

        [Header("Objects")]
        [SerializeField] private GameEventButtonAnimationConfig AnimationConfig;
        [SerializeField] private LiveOpsMainMenuFloaterJumpAnim DonutCrazeFloaterPrefab;
        
        private Sequence _jumpAnimationSequence;
        private bool _isParticlePlaying;
        private bool _wasParticleInterrupted;
        private int _currentAnimatingFloaters;
        private GameEventType _gameEventType;

        #region Mono Methods

        private void OnDisable()
        {
            _jumpAnimationSequence?.Kill();
        }

        #endregion

        #region Public Methods

        public IEnumerator PlayRewardAnimation(GameEventType type, int count = 1)
        {
            if (count <= 0) yield break;
            
            _gameEventType = type;
            PopulateAnimatingItems(count);

            PlayFloaterTextAnimation(count);
            PlayFloaterJumpAnimation(count);

            yield return new WaitForSeconds(AnimationConfig.FloaterTotalDuration);
        }

        #endregion

        #region Private Methods

        [Button]
        private void DebugPlayRewardAnimation(int count = 1)
        {
            PopulateAnimatingItems(count);
            PlayFloaterTextAnimation(count);
            PlayFloaterJumpAnimation(count);
        }

        private void PopulateAnimatingItems(int count)
        {
            foreach (var item in AnimatingItems)
            {
                Destroy(item.gameObject);
            }
            AnimatingItems.Clear();
            for (var i = 0; i < count; i++)
            {
                var newItem = Instantiate(DonutCrazeFloaterPrefab, transform);
                newItem.transform.SetAsFirstSibling();
                AnimatingItems.Add(newItem);
            }
        }

        private void PlayFloaterTextAnimation(int count)
        {
            RewardAmountText.text = $"+{count.ToString()}";
            RewardAmountRectTransform.localScale = Vector3.zero;
            RewardAmountRectTransform.anchoredPosition = AnimationConfig.FloaterTextRectStartAnchorPos;
            RewardAmountRectTransform.gameObject.SetActive(true);

            _jumpAnimationSequence?.Kill();
            _jumpAnimationSequence = DOTween.Sequence();
            _jumpAnimationSequence.AppendInterval(AnimationConfig.FloaterInitialDelay);
            _jumpAnimationSequence.Append(RewardAmountRectTransform.DOScale(1, AnimationConfig.TextFadeDuration));
            _jumpAnimationSequence.Join(RewardAmountText.DOFade(1, AnimationConfig.TextFadeDuration));
            _jumpAnimationSequence.AppendInterval(AnimationConfig.DelayBeforeTextFadeOut * count);
            _jumpAnimationSequence.Append(RewardAmountRectTransform.DOAnchorPosY(50, AnimationConfig.TextMoveDuration));
            _jumpAnimationSequence.Join(RewardAmountText.DOFade(0, AnimationConfig.TextFadeDuration));
            _jumpAnimationSequence.OnComplete(() => RewardAmountRectTransform.gameObject.SetActive(false));
            _jumpAnimationSequence.Play();
        }

        private void PlayFloaterJumpAnimation(int count)
        {
            for (var i = 0; i < count; i++)
            {
                Vector2 randomSpawnDelta = new Vector2(Random.Range(-20, 20), Random.Range(-20, 20));

                AnimatingItems[i].Init(i, AnimationConfig.FloaterSpawnPosition - randomSpawnDelta,
                    AnimationConfig.FloaterDestinationPosition, _gameEventType, OnAnimationComplete);

                _currentAnimatingFloaters += 1;
            }
        }

        private void OnAnimationComplete(LiveOpsMainMenuFloaterJumpAnim item)
        {
            _currentAnimatingFloaters -= 1;
            if (_isParticlePlaying)
            {
                _wasParticleInterrupted = true;
                RestartCollectionParticle();
            }
            else
            {
                PlayCollectionParticle();
            }

            DonutCrazeButtonIcon.DOPunchScale(Vector3.one * AnimationConfig.EventButtonPunchValue, AnimationConfig.EventButtonPunchScaleDuration, 10, 1)
                .OnComplete(() =>
                {
                    DonutCrazeButtonIcon.localScale = Vector3.one;
                });
        }

        private void PlayCollectionParticle()
        {
            _isParticlePlaying = true;
            _wasParticleInterrupted = false;
            CollectionParticle.gameObject.SetActive(true);
            DOTween.Sequence()
                .AppendInterval(CollectionParticle.main.duration)
                .OnComplete(() =>
                {
                    if (!_wasParticleInterrupted)
                    {
                        CollectionParticle.gameObject.SetActive(false);
                        _isParticlePlaying = false;
                    }
                });
        }

        private void RestartCollectionParticle()
        {
            CollectionParticle.gameObject.SetActive(false);
            CollectionParticle.gameObject.SetActive(true);
        }
        
        #endregion*/
    }
}
