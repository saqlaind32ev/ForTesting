using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Mindstorm.Store;
using UnityEngine;
using UnityEngine.UI;
using Sirenix.OdinInspector;

namespace Economy
{
    public class EconomyAnimationView : MonoBehaviour
    {
        public Canvas Canvas;
        
        [Header("Coins RectTransform refs")]
        [SerializeField] private RectTransform CoinSpawnPoint;
        [SerializeField] private RectTransform CoinEndTransform;

        [Header("IAP Booster RectTransform References")]
        [SerializeField] private RectTransform BoosterSpawnPoint;
        [SerializeField] private RectTransform BoosterEndTransform;
        [SerializeField] private RectTransform ParticleSpawnPoint;
        [SerializeField] private RectTransform InfiniteLivesEndTransform;

        [Header("Booster Unlock RectTransform References")]
        [SerializeField] private RectTransform BoosterUnlockEndPoint;
        [SerializeField] private RectTransform OutOfScreenEndPoint;
        
        [Header("Other refs")]
        [SerializeField] private Image CanvasOverlay;
        [SerializeField] private float OverlayFadeDuration = 0.3f;
        [SerializeField] GameObject SpawnParticles;
        [SerializeField] GameObject CollectionParticles;
        
        [Header("Script refs")] 
        [SerializeField] private EconomyRewardProduction EconomyRewardProduction;

        private static EconomyAnimationView _loadedPrefab;

        private List<GameObject> _spawnParticle = new List<GameObject>();

        private Sequence _coinProduction;
        private Sequence _boosterProduction;
        private Sequence _infiniteLivesProduction;

        private List<Sequence> _boostersSequences;
        
        private bool _hasInfiniteLives = false;
        private Sprite _spriteInfiniteLives;

        private readonly Vector3 CoinMainMenuPosition = new Vector3(-244f,1029f,0f);

        private bool IsCoin(string name)
        {
            return name.ToLowerInvariant().Contains("coins");
        }

        private bool IsRemoveAds(string name)
        {
            return name.ToLowerInvariant().Contains("removeads");
        }
        
        #region Static Methods

        private static EconomyAnimationView Create()
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Resources.Load<EconomyAnimationView>("EconomyAnimationView");
            }

            var animationView = Instantiate(_loadedPrefab);
            return animationView;
        }

        public static EconomyAnimationView PlayCoinAnimation(int count, bool hide = true, Action callBack = null, bool isLevelComplete = false)
        {
            var animationView = Create();
            animationView.StartCoroutine(animationView.SpawnCoins(count, hide, callBack, isLevelComplete));
            return animationView;
        }
        
        public static EconomyAnimationView PlayBoosterAnimation(Sprite icon, int count, 
            bool isBoosterUnlock = true, Action callBack = null)
        {
            var animationView = Create();
            animationView.StartCoroutine(animationView.SpawnBooster(icon, count, isBoosterUnlock, callBack));
            return animationView;
        }

        public static EconomyAnimationView PlayIAPAnimation(List<IAPReward> rewards, int coinCount = 8, Action callback = null)
        {
            var animationView = Create();
            animationView.StartCoroutine(animationView.PlayIAPItemAnim(rewards, coinCount, callback));
            return animationView;
        }
        
        public static EconomyAnimationView PlayLevelCompleteAnimation(int coinCount, Action callBack = null)
        {
            var animationView = Create();
            animationView.StartCoroutine(animationView.PlayLevelCompleteAnim(coinCount, callBack));
            return animationView;
        }
        
        #endregion
        
        #region Mono Methods

        private void Awake()
        {
            CanvasOverlay.DOFade(0.75f, OverlayFadeDuration);
            _boostersSequences = new List<Sequence>();
        }

        private void OnDestroy()
        {
            _coinProduction?.Kill();
            _boosterProduction?.Kill();
        }
        
        #endregion
        
        #region Animation Methods
        
        private IEnumerator PlayLevelCompleteAnim(int coinCount , Action callBack = null)
        {
            for (int i = 0; i < coinCount; i++)
            {
                _coinProduction = EconomyRewardProduction.CreateCoin(CoinSpawnPoint, CoinEndTransform, i, callBack);
            }

            if(_coinProduction != null)
                yield return _coinProduction.WaitForCompletion();

            Hide();
        }

        private IEnumerator PlayIAPItemAnim(List<IAPReward> iapRewards, int coinCount = 8, Action callBack = null)
        {
            var hasCoinReward = iapRewards.Count(x => x.RewardType.Name.ToLower().Contains("coin")) > 0;
            
            if (hasCoinReward)
            {
                StartCoroutine(SpawnCoins(coinCount, false));
                if(_coinProduction != null)
                    yield return new WaitForSeconds(_coinProduction.Duration(false) * 0.9f);
            }

            SpawnRewards(iapRewards);

            if (_boosterProduction != null)
                GetSpawnParticles(ParticleSpawnPoint);

            for (int i = _boostersSequences.Count - 1; i >= 0; i--)
            {
                _boostersSequences[i]?.Play();
                yield return new WaitForSeconds(.2f);
            }

            if (_boostersSequences.Count > 0)
            {
                DOVirtual.DelayedCall(0.8f, () =>
                {
                    var particle = Instantiate(CollectionParticles, BoosterEndTransform);
                    particle.transform.localScale = Vector3.one * 60;
                    particle.transform.localPosition = particle.transform.localPosition + (Vector3.up * 200);
                });
            }

            if (_hasInfiniteLives || _boostersSequences.Count > 0)
            {
                yield return new WaitForSeconds(0.8f);

                var infiniteLives =
                    iapRewards.FirstOrDefault(x => x.RewardType.IsLives);
                SpawnInfiniteLife(infiniteLives);
            }

            if(_infiniteLivesProduction != null)
            {
                yield return new WaitForSeconds(_infiniteLivesProduction.Duration(false) * 0.8f);
            }

            for (int i = _boostersSequences.Count - 1; i >= 0; i--)
            {
                _boostersSequences[i]?.Kill();
            }
            
            callBack?.Invoke();
            Hide();
        }

        private void SpawnInfiniteLife(IAPReward reward)
        {
            if (!_hasInfiniteLives)
                return;

            var amount = reward == null ? 0 : reward.RewardAmount;
            _infiniteLivesProduction = EconomyRewardProduction.CreateBooster(_spriteInfiniteLives, amount,
                BoosterSpawnPoint, InfiniteLivesEndTransform, 0, 1, true, isTimeBased: true, isLifeReward: true);

            DOVirtual.DelayedCall(0.8f, () =>
            {
                var particle = Instantiate(CollectionParticles, InfiniteLivesEndTransform);
                particle.transform.localScale = Vector3.one * 60;
                EconomyAnimationEvents.PlayLivesCounterJumpAnimation();
                CanvasOverlay.DOFade(0, OverlayFadeDuration).OnComplete(() => CanvasOverlay.enabled = false);
            });

            GetSpawnParticles(ParticleSpawnPoint);
        }

        private IEnumerator SpawnBooster(Sprite boosterIcon, int amount,bool IsboosterUnlock, Action callBack = null)
        {
            if (IsboosterUnlock) _boosterProduction = EconomyRewardProduction.CreateBooster(boosterIcon, amount, BoosterSpawnPoint, BoosterUnlockEndPoint, 0, 1, true, null);
            else _boosterProduction = EconomyRewardProduction.CreateBooster(boosterIcon, amount, BoosterSpawnPoint, OutOfScreenEndPoint, 0, 1, true, null);
            GetSpawnParticles(ParticleSpawnPoint);

            DOVirtual.DelayedCall(0.8f, () =>
            {
                CanvasOverlay.DOFade(0, OverlayFadeDuration).OnComplete(() => CanvasOverlay.enabled = false);
            });

            DOVirtual.DelayedCall(1f, () =>
            {
                EconomyAnimationEvents.PlayButtonPunchAnimation();
            });

            if (_boosterProduction != null)
            {
                yield return _boosterProduction.WaitForCompletion();
            }

            callBack?.Invoke();
            Hide();
        }
        
        private IEnumerator SpawnCoins(int coinCount, bool hide = true,Action callBack = null, bool levelComplete = false)
        {
            coinCount = Mathf.Clamp(coinCount, 8, 12);
            //CoinEndTransform.localPosition += (Vector3.up * CoinEndYPosWithBanner);
            for (int i = 0; i < coinCount; i++)
            {
                RectTransform spawnPoint = levelComplete ? CoinSpawnPoint : BoosterSpawnPoint;
                _coinProduction = EconomyRewardProduction.CreateCoin(spawnPoint, CoinEndTransform, i, EconomyAnimationEvents.PlayCoinCounterJumpAnimation);
            }
        
            DOVirtual.DelayedCall(0.5f, () =>
            {
                EconomyAnimationEvents.PlayCoinTextAnimation();
                EconomyAnimationEvents.PlayCoinCounterTextAnimation();
        
                DOVirtual.DelayedCall(0.2f, () =>
                {
                    Feedbacks.Instance.EconomyCoinCollect.PlayFeedbacks();
                });
            });

            if(_coinProduction != null)
            {
                yield return _coinProduction.WaitForCompletion();
            }

            yield return new WaitForSeconds(0.4f);

            if (hide)
            { 
                callBack?.Invoke();
                Hide();
            }
            
        }

        private void SpawnRewards(List<IAPReward> iapRewards)
        {
            var boosterRewardsCount = iapRewards.Count(x => !IsCoin(x.RewardType.Name) &&
                                                                 !IsRemoveAds(x.RewardType.Name) &&
                                                                 !x.RewardType.Name.Contains("InfiniteLives"));
            int boosterRewardsIndex = 0;

            for (int i = 0; i < iapRewards.Count; i++)
            {
                bool isCoinReward = IsCoin(iapRewards[i].RewardType.Name);
                bool isRemoveAdsReward = IsRemoveAds(iapRewards[i].RewardType.Name);
                bool isInfiniteLivesReward = iapRewards[i].RewardType.Name.Contains("InfiniteLives");
                
                if (isCoinReward || isRemoveAdsReward)
                {
                    continue;
                }
                if (isInfiniteLivesReward)
                {
                    _hasInfiniteLives = true;
                    _spriteInfiniteLives = iapRewards[i].RewardType.GetIcon;
                    continue;
                }
                
                var boosterReward = iapRewards[i];

                if (boosterReward.RewardAmount <= 0)
                    continue;
                
                _boostersSequences.Add(EconomyRewardProduction.CreateBooster(boosterReward.RewardType.GetIcon, boosterReward.RewardAmount, 
                    BoosterSpawnPoint, BoosterEndTransform, boosterRewardsIndex++, boosterRewardsCount, false, null));
                
            }

            if (_boosterProduction == null)
                return;
        }

        private void Hide()
        {
            if (CanvasOverlay == null || gameObject == null)
                return;

            CanvasOverlay.DOFade(0, OverlayFadeDuration).OnComplete(() =>
            {
                CanvasOverlay.enabled = false;
                Destroy(gameObject);
            });
        }

        private GameObject GetSpawnParticles(RectTransform parent)
        {
            GameObject particle = Instantiate(SpawnParticles, parent);
            particle.transform.localPosition = Vector3.zero;
            return particle;
        }

        #endregion

        #region Debug Methods

        [Button]
        private void DebugIAPAnimation(IAPItem item)
        {
            PlayIAPAnimation(item.Rewards);
        }

        #endregion
    }

}
