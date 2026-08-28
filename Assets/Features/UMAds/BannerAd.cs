using System;
using UnityEngine;

using Mindstorm.Variables;
using Monetization;

namespace UM.Ads
{
    [CreateAssetMenu(fileName = "BannerAd", menuName = "Ads/Banner Ad")]
    public class BannerAd : ScriptableObject
    {
        [Header("Config")]
        [SerializeField] private MaxAdsConfig MaxAdsConfig;

        [Header("Variables")]
        [SerializeField] private Bool SkipAds;

        [NonSerialized] private bool _canCreateBanner = true;
        [NonSerialized] public bool IsVisible;

        #region Public Methods/Properties

        private string AdUnitId => MaxAdsConfig.BannerAdId;
        public bool CanShowBanner => !SkipAds;

        public void CreateBanner()
        {
            CreateMaxBanner();
        }

        public void Show(string placement)
        {
            if (!CanShowBanner)
            {
                Hide();
                return;
            }

            MaxSdk.SetBannerPlacement(AdUnitId, placement);
            if (_canCreateBanner)
            {
                CreateMaxBanner();
            }

            IsVisible = true;
            MaxSdk.ShowBanner(AdUnitId);

        }

        public void Hide()
        {
            if (!IsVisible) return;

            IsVisible = false;
            MaxSdk.HideBanner(AdUnitId);
        }

        #endregion

        #region Private Methods/Properties

        private void CreateMaxBanner()
        {
            _canCreateBanner = false;
            Debug.Log("===============Max Banner Created======");
            MaxSdk.CreateBanner(AdUnitId, MaxSdkBase.BannerPosition.BottomCenter);
            MaxSdk.SetBannerExtraParameter(AdUnitId, "adaptive_banner", "true");
            MaxSdk.SetBannerBackgroundColor(AdUnitId, Color.clear);
        }

        #endregion

    }
}