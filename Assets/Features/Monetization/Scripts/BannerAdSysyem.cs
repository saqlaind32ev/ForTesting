using UnityEngine;

using Mindstorm.Variables;
using UM.Ads;

namespace Monetization
{
    [CreateAssetMenu(fileName = "BannerAdSysyem", menuName = "Ads/BannerAdSysyem")]
    public class BannerAdSysyem : ScriptableObject
    {
        [Header("Objects")] 
        [SerializeField] private AdsControlPanel AdsConfig;
        [SerializeField] private BannerAd BannerAd;

        [Header("Variables")] 
        [SerializeField] private DBBool RemoveAds;
        [SerializeField] private DBInt Level;

        #region Private Methods

        private bool HasRemoveAds()
        {
            if (RemoveAds != null && RemoveAds.GetValue())
            {
                return true;
            }

            return false;
        }

        private bool CanShowAd()
        {
            if (HasRemoveAds())
            {
                return false;
            }

            var config = AdsConfig.Config;
            if (!config.BannerAdEnabled)
            {
                return false;
            }

            if (Level < config.MinimumLevelForBanner)
            {
                return false;
            }

            return true;
        }

        #endregion

        #region Public Methods

        public void Show(string placement)
        {
            if (!CanShowAd())
            {
                return;
            }

            BannerAd.Show(placement);
        }

        public void Hide()
        {
            BannerAd.Hide();
        }
        #endregion
    }
}