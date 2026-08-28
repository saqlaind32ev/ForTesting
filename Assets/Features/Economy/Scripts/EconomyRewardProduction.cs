using System;
using System.Collections.Generic;

using UnityEngine;
using Random = UnityEngine.Random;
using DG.Tweening;

using Core.Utils;

namespace Economy
{
    public class EconomyRewardProduction : MonoBehaviour
    {
        [Header("Prefabs Refs")]
        [SerializeField] RectTransform CoinRewardRectTransform;
        [SerializeField] BoosterRewardObject BoosterRewardPrefab;
        [SerializeField] GameObject CollectionParticles;

        [Header("Animation Config Refs")]
        [SerializeField] CoinsAnimationConfig CoinsAnimConfig;

        private RectTransform _endPosTransform;
        private Action _callback;

        private Sequence _sequenceCoin;
        private Sequence _sequenceBooster;

        private List<RectTransform> _coinPool = new List<RectTransform>();
        private List<BoosterRewardObject> _boosterPool = new List<BoosterRewardObject>();
        private List<GameObject> _collectionParticlesPool = new List<GameObject>();

        private Vector3 _endPosition;
        private int _index;
        private RectTransform _coin;
        private BoosterRewardObject _boosterRewardObject;

        public Sequence CreateCoin(RectTransform coinSpawnPoint, RectTransform endPos, int index, Action callBack)
        {

            RectTransform coin;
            if (_coinPool.Count == 0)
            {
                coin = Instantiate(CoinRewardRectTransform, coinSpawnPoint);
                coin.gameObject.SetActive(false);
            }
            else
            {
                coin = _coinPool[0];
                _coinPool.RemoveAt(0);
            }

            return CreateAnimation(coin, endPos, index, callBack);
        }

        public Sequence CreateAnimation(RectTransform coin, RectTransform endPosTransform, int index, Action callBack)
        {
            this._endPosTransform = endPosTransform;
            this._callback = callBack;
            _index = index;

            return AnimateEconomyCoin(coin, callBack);
        }

        private Sequence CreateCoinSpawnAnimation(RectTransform coin, Action callBack = null)
        {
            if (coin == null) return null;
            if (CoinsAnimConfig == null) return null;

            float randomX = Random.Range(CoinsAnimConfig.randomXMin, CoinsAnimConfig.randomXMax);
            float randomY = Random.Range(CoinsAnimConfig.randomYMin, CoinsAnimConfig.randomYMax);
            coin.localScale = Vector3.zero;

            coin.gameObject.SetActive(true);
            coin.localPosition = Vector3.zero;

            Vector3 startPos = coin.localPosition;
            _endPosition = new Vector3(startPos.x + randomX, startPos.y + randomY, 0);

            var inControlPoint = new Vector3(_endPosition.x + CoinsAnimConfig.inControlXOffsetInitial, _endPosition.y + CoinsAnimConfig.inControlYOffsetInitial, _endPosition.z);
            var outControlPoint = new Vector3(startPos.x + CoinsAnimConfig.outControlXOffsetInitial, startPos.y + CoinsAnimConfig.outControlYOffsetInitial, startPos.z);
            Vector3[] path = { _endPosition, outControlPoint, inControlPoint, };
            coin.transform.localScale = Vector3.one * 2f;

            _sequenceCoin = DOTween.Sequence();
            _sequenceCoin.Append(coin.DOScale(Vector3.one * CoinsAnimConfig.CoinInitialScale, 0));
            _sequenceCoin.AppendInterval(_index * CoinsAnimConfig.coinInitialDelay);
            _sequenceCoin.Append(coin.DOLocalPath(path, CoinsAnimConfig.CoinMoveDuration, PathType.CubicBezier).SetEase(Ease.Linear).SetDelay(0));

            return _sequenceCoin;
        }

        public Sequence AnimateEconomyCoin(RectTransform coin, Action callBack)
        {
            if (coin == null) return null;
            if (CoinsAnimConfig == null) return null;
            if (_endPosTransform == null) return null;

            _sequenceCoin = CreateCoinSpawnAnimation(coin);

            if (_sequenceCoin == null) return null;
            
            Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, _endPosTransform.position);
            RectTransform coinParent = coin.parent as RectTransform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(coinParent, screenPoint, null, out Vector2 localPos);

            Vector3 startPosFinal = _endPosition;
            var inControlPointFinal = new Vector3(_endPosTransform.localPosition.x + CoinsAnimConfig.inControlXOffsetFinal,
                _endPosTransform.localPosition.y + CoinsAnimConfig.inControlYOffsetFinal, _endPosTransform.localPosition.z);
            var outControlPointFinal = new Vector3(startPosFinal.x + CoinsAnimConfig.outControlXOffsetFinal,
                startPosFinal.y + CoinsAnimConfig.outControlYOffsetFinal, startPosFinal.z);
            Vector3[] pathFinal = { localPos, outControlPointFinal, inControlPointFinal, };
            _sequenceCoin.Append(coin.DOLocalPath(pathFinal, .5f, PathType.CubicBezier).SetEase(Ease.InSine)
                .SetDelay(CoinsAnimConfig.coinFinalDelay)
                .OnComplete(() =>
                {
                    HideCoin(coin, callBack);
                }));
            _sequenceCoin.Join(coin.DOScale(Vector3.one * CoinsAnimConfig.CoinFinalScale, .5f).SetEase(Ease.Linear));

            return _sequenceCoin;
        }

        public Sequence CreateBooster(Sprite icon, int amount, RectTransform boosterParent, RectTransform endPos,
            int index, int boostersCount, bool unlocked = false, Action callBack = null, bool isTimeBased = false, bool isLifeReward = false)
        {
            if (_boosterPool.Count == 0)
            {
                _boosterRewardObject = Instantiate(BoosterRewardPrefab, boosterParent);
                _boosterRewardObject.gameObject.SetActive(false);
            }
            else
            {
                _boosterRewardObject = _boosterPool[0];
                _boosterPool.RemoveAt(0);
            }

            _boosterRewardObject.BoosterImage.sprite = icon;
            _boosterRewardObject.BoosterAmount.text =
                isTimeBased ? CustomUtilities.TimeFromSecondsSingleLetter(amount) : $"x{amount}";

            if (amount == 0)
                _boosterRewardObject.BoosterAmount.gameObject.SetActive(false);

            if (unlocked)
            {
                this._callback = callBack;
                return AnimateBoosterUnlocked(endPos, isLifeReward);
            }

            return AnimateBooster(boostersCount, index, endPos, isLifeReward);
        }
        
        public Sequence AnimateBooster(int boostersCount, int index, RectTransform endPos, bool isLifeReward)
        {
            _boosterRewardObject.RectTransform.localPosition = Vector3.zero;
            _boosterRewardObject.RectTransform.localScale = Vector3.zero;
            _boosterRewardObject.gameObject.SetActive(true);

            var startingAngle = -(CoinsAnimConfig.AngleDelta/2f) - ((CoinsAnimConfig.AngleDelta/2f) * boostersCount);
            float currentAngleDelta = CoinsAnimConfig.AngleDelta * index;
            
            var targetPos = CustomUtilities.GetPointOnCircle(Vector3.zero, CoinsAnimConfig.Radius,
                CoinsAnimConfig.AngleDelta + (startingAngle + currentAngleDelta));

            _sequenceBooster = DOTween.Sequence();
            _sequenceBooster.Append(_boosterRewardObject.RectTransform.DOAnchorPos(targetPos, CoinsAnimConfig.InitialPosDuration).SetEase(Ease.OutBack).SetDelay(CoinsAnimConfig.BoosterInitialDelay));
            _sequenceBooster.Join(_boosterRewardObject.RectTransform.DOScale(Vector3.one * 1.3f, CoinsAnimConfig.InitialPosDuration * 0.2f).SetEase(Ease.Linear)
                .OnStart(() =>
                {
                        Feedbacks.Instance.LivesReward.PlayFeedbacks();
                }));
            _sequenceBooster.AppendInterval(CoinsAnimConfig.DelayBeforeDisappear);
            _sequenceBooster.Append(_boosterRewardObject.RectTransform.DOAnchorPos(endPos.localPosition, CoinsAnimConfig.FinalOutDuration).SetEase(Ease.InBack)
                .OnStart(() =>
                {
                    DOVirtual.DelayedCall(0.18f, () =>
                    {
                        if (isLifeReward)
                            Feedbacks.Instance.LivesReward.PlayFeedbacks();
                        else
                            Feedbacks.Instance.BoostersClaim.PlayFeedbacks();
                    });
                }));
            _sequenceBooster.AppendInterval(CoinsAnimConfig.WaitAfterFinishing);
            _sequenceBooster.OnComplete(() => HideBooster());
            _sequenceBooster.Pause();

            return _sequenceBooster;
        }
        public Sequence AnimateBoosterUnlocked(RectTransform endPos, bool isLifeReward)
        {
            if (_boosterRewardObject == null || endPos == null) return null;
            if (CoinsAnimConfig == null) return null;

            _boosterRewardObject.RectTransform.localPosition = Vector3.zero;
            _boosterRewardObject.RectTransform.localScale = Vector3.zero;
            _boosterRewardObject.gameObject.SetActive(true);


            _sequenceBooster = DOTween.Sequence();

            if (_sequenceBooster == null) return null;

            _sequenceBooster.Append(_boosterRewardObject.RectTransform.DOScale(Vector3.one * 1.4f, CoinsAnimConfig.InitialPosDuration).SetEase(Ease.OutBack)
                .OnStart(() =>
                {
                    //play sound for heartbeat?
                }));
            _sequenceBooster.AppendInterval(CoinsAnimConfig.DelayBeforeDisappear);
            _sequenceBooster.Append(_boosterRewardObject.RectTransform.DOLocalMove(endPos.localPosition, CoinsAnimConfig.FinalOutDuration).SetEase(Ease.InBack)
                .OnStart(() =>
                {
                    DOVirtual.DelayedCall(0.2f, () =>
                    {
                        if (isLifeReward)
                            Feedbacks.Instance.LivesReward.PlayFeedbacks();
                        else 
                            Feedbacks.Instance.BoostersClaim.PlayFeedbacks();
                    });
                }));
            _sequenceBooster.Join(_boosterRewardObject.RectTransform.DOScale(Vector3.zero, CoinsAnimConfig.FinalOutDuration * 1.5f ).SetEase(Ease.OutBack).SetDelay(CoinsAnimConfig.FinalOutDuration * 0.75f));
            _sequenceBooster.AppendInterval(CoinsAnimConfig.WaitAfterFinishing);
            _sequenceBooster.OnComplete(() =>
            {
                _callback?.Invoke();
                HideBooster();
            });

            return _sequenceBooster;
        }
        
        private GameObject GetCollectionParticles(RectTransform parent)
        {
            GameObject _particle;

            if (_collectionParticlesPool.Count == 0)
            {
                _particle = Instantiate(CollectionParticles, parent);
                if (!_particle.activeSelf) _particle.SetActive(true);
            }
            else
            {
                _particle = _collectionParticlesPool[0];
                _collectionParticlesPool.RemoveAt(0);
            }

            _particle.transform.localPosition = Vector3.zero;



            return _particle;
        }


        void HideCoin(RectTransform coin, Action callBack)
        {
            callBack?.Invoke();

            if (coin == null) return;
            GetCollectionParticles(this._endPosTransform);
            coin.gameObject.SetActive(false);
            _coinPool.Add(coin);
            _sequenceCoin = null;
        }

        void HideBooster()
        {
            if (_boosterRewardObject == null || _boosterPool == null) return;

            _boosterRewardObject.gameObject.SetActive(false);
            _boosterPool.Add(_boosterRewardObject);
        }

        private void OnDestroy()
        {
            _sequenceCoin?.Kill();
            _sequenceBooster?.Kill();
            _coinPool.Remove(this._coin);
        }
    }
}
