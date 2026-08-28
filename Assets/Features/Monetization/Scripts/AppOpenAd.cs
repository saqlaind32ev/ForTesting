using System;
using System.Collections;
using UnityEngine;

using Mindstorm.Variables;
using UM.Ads;

namespace Monetization
{
    public class AppOpenAd : MonoBehaviour
    {
        public delegate void AppOpenHandler();
        public static event AppOpenHandler AppOpenAdShowing;

        [Header("Variables")]
        [SerializeField] private DBInt GameLevel;
        [SerializeField] private RewardedAd RewardedAd;
        [SerializeField] private InterstitialAd InterstitialAd;
        [SerializeField] private AppOpenInterAd AppOpenInterAd;
        [SerializeField] private InterstitialSystem InterstitialSystem;
        [SerializeField] private AdsControlPanel AdsConfig;
        [SerializeField] private DBInt LastSessionPlayTime;
        
        private DateTime _lastPauseTime;
        private bool _canShowAppOpenInter = false;
        private Coroutine _appOpenInterRoutine;

        #region Mono

        void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void OnApplicationFocus(bool focus)
        {
            if (focus)
            {
                AppResumed();
            }
            else
            {
                AppPaused();
            }
        }

        private void OnApplicationPause(bool pause)
        {
            if (!pause)
            {
                AppResumed();
            }
            else
            {
                AppPaused();
            }
        }

        #endregion

        #region Private Methods/Properties

        private void AppPaused()
        {
            if (RewardedAd.AdShowing ||
                InterstitialSystem.IsAdVisible ||
                AppOpenInterAd.AdShowing)
            {
                _canShowAppOpenInter = false;
            }
            else
            {
                _canShowAppOpenInter = true;
                _lastPauseTime = DateTime.Now;
                LastSessionPlayTime.SetValue((int) DateTimeOffset.Now.ToUnixTimeSeconds());
            }
        }

        private string GetCurrentPlacement()
        {
            var gameplay = GameObject.FindObjectOfType<Gameplay.GameLoop>();
            return (gameplay == null) ? InterstitialSystem.P_APPOPEN_MAINMENU : InterstitialSystem.P_APPOPEN_GAME;
        }

        private void AppResumed()
        {
            if (_canShowAppOpenInter && _appOpenInterRoutine == null)
            {
                var placement = GetCurrentPlacement();
                _canShowAppOpenInter = false;
                if (CheckForEligibility(placement))
                {
                    _appOpenInterRoutine = StartCoroutine(ShowAppOpenAd(placement));
                    if (AppOpenAdShowing != null)
                        AppOpenAdShowing?.Invoke();
                }
            }
        }
        
        private IEnumerator ShowAppOpenAd(string placement)
        {
            if (InterstitialSystem.HasRemoveAds())
            {
                yield break;
            }

            yield return InterstitialSystem.Show(placement);
            AdCompleted();
            _appOpenInterRoutine = null;
        }
        
        private void AdCompleted()
        {
           // give reward
        }
        
        private bool CheckForEligibility(string placement)
        {
            if (!InterstitialSystem.CanShowAppOpenAd(placement))
            {
                return false;
            }

            var deltaTime = DateTime.Now - _lastPauseTime;
            if (deltaTime.TotalSeconds < AdsConfig.Config.AppOpenAdMinDelay)
            {
                return false;
            }

            if (!AppOpenInterAd.IsAdLoaded())
            {
                return false;
            }

            return true;
        }

        #endregion
    }
}