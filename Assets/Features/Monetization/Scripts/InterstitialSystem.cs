using System;
using System.Collections;
using ApplicationFlow;
using UnityEngine;
using Mindstorm.Variables;
using UM.Ads;
using String = Mindstorm.Variables.String;

namespace Monetization
{
    [CreateAssetMenu(fileName = "InterstitialSystem", menuName = "Ads/InterstitialSystem")]
    public class InterstitialSystem : ScriptableObject, IFullScreenAd
    {
        #region Placments

        public static readonly string P_APPOPEN_GAME = "app_open_game";
        public static readonly string P_APPOPEN_MAINMENU = "app_open_mainmenu";

        #endregion
        
        [Header("Objects")]
        [SerializeField] private ApplicationUserState ApplicationUserState;
        [SerializeField] private InterstitialAd InterstitialAd;
        [SerializeField] private AppOpenInterAd AppOpenAd;
        [SerializeField] public AdsControlPanel AdsConfig;

        [Header("Variables")] [SerializeField] private DBBool RemoveAds;
        [SerializeField] public String AdPlacement;
        [SerializeField] private DBInt Level;
        [SerializeField] private Int LastAdShowTime;

        [NonSerialized] private bool _adVisible = false;
        public bool IsAdVisible => _adVisible;

        #region Public Methods/Properties

        public bool HasRemoveAds()
        {
            if (RemoveAds != null && RemoveAds.GetValue())
            {
                return true;
            }

            return false;
        }

        public bool HasTimePassed()
        {
            int timeNow = (int)DateTimeOffset.Now.ToUnixTimeSeconds();

            var lastAdShowTime = LastAdShowTime.GetValue();
            var interDelay = AdsConfig.Config.InterAdMinDelay;

            int timeSinceLastAd = timeNow - lastAdShowTime;
            if (timeSinceLastAd < interDelay)
            {
                return false;
            }

            return true;
        }

        public bool CanShowAppOpenAd(string placement)
        {
            if (HasRemoveAds())
            {
                return false;
            }

            var config = AdsConfig.Config;
            if (ApplicationUserState.DaysSinceInstallAbsolute < config.NoAdsDaysSinceInstall)
            {
                return false;
            }
            
            if (!config.AppOpenAdEnabled)
            {
                return false;
            }

            var minLevel = MinLevelForAd(placement);
            if (Level < minLevel)
            {
                return false;
            }

            if (!HasTimePassed())
            {
                return false;
            }

            return true;
        }

        public IEnumerator Show(string placement, Action<bool> callback = null)
        {
            AdPlacement.SetValue(placement);
            if (!CanShowAds())
            {
                callback?.Invoke(false);
                yield break;
            }

            var adUnit = InterstitialAd;
            if (placement.Equals(P_APPOPEN_GAME, StringComparison.OrdinalIgnoreCase) ||
                placement.Equals(P_APPOPEN_MAINMENU, StringComparison.OrdinalIgnoreCase))
            {
                adUnit = AppOpenAd;
            }

            yield return Show(placement, adUnit,callback);
        }

        public IEnumerator ShowInterRV(string placement, Action<bool> callback)
        {
            if (_adVisible)
            {
                callback?.Invoke(false);
                yield break;
            }

            _adVisible = InterstitialAd.Show(placement, this);
            bool adShown = _adVisible;
            yield return new WaitUntil(() => !_adVisible);
            callback?.Invoke(adShown);
        }

        public IEnumerator Show(string placement, FullScreenAd fullScreenAd, Action<bool> callback = null)
        {
            if (_adVisible)
            {
                callback?.Invoke(false);
                yield break;
            }

            var minLevel = MinLevelForAd(placement);
            if (Level < minLevel)
            {
                callback?.Invoke(false);
                yield break;
            }

            if (HasRemoveAds())
            {
                callback?.Invoke(false);
                yield break;
            }

            if (!HasTimePassed())
            {
                callback?.Invoke(false);
                yield break;
            }

            _adVisible = fullScreenAd.Show(placement, this);
            var adShown = _adVisible;
            yield return new WaitUntil(() => !_adVisible);
            callback?.Invoke(adShown);
        }

        public int MinLevelForAd(string placement)
        {
            try
            {
                var config = AdsConfig.Config;
                var minLevel = config.InterAdMinLevel;
                if (placement.Equals(P_APPOPEN_GAME, StringComparison.OrdinalIgnoreCase) ||
                    placement.Equals(P_APPOPEN_MAINMENU, StringComparison.OrdinalIgnoreCase))
                {
                    minLevel = config.AppOpenAdMinLevel;
                }

                return minLevel;
            }
            catch (Exception ex)
            {
                return 5;
            }
        }

        #endregion

        #region Private Methods/Properties

        private bool CanShowAds()
        {
            if (HasRemoveAds())
            {
                return false;
            }
            
            var config = AdsConfig.Config;
            if (ApplicationUserState.DaysSinceInstallAbsolute < config.NoAdsDaysSinceInstall)
            {
                return false;
            }

            return true;
        }

        #endregion

        #region IFullScreenAd

        void IFullScreenAd.AdShown(FullScreenAd sender, bool result, string placement)
        {
            _adVisible = result;
        }

        void IFullScreenAd.AdHidden(FullScreenAd sender, bool result, string placement)
        {
            _adVisible = false;
        }

        void IFullScreenAd.OnAdLoaded(FullScreenAd sender, bool result)
        {

        }

        #endregion
    }
}