using UnityEngine;

using Mindstorm.SdksInitialization;
using UM.Ads;

namespace Monetization
{
    public class AdsInitOnPostMaxInit : MonoBehaviour
    {
        [SerializeField] private InterstitialSystem InterstitialSystem;
        [SerializeField] private InterstitialAd InterstitialAd;
        [SerializeField] private AppOpenInterAd AppOpenInterAd;
        [SerializeField] private RewardedAd RewardedAd;
        [SerializeField] private BannerAd BannerAd;

        private void Awake()
        {
            DontDestroyOnLoad(this);
            SdksInit.OnPostMaxInit += OnPostMaxInit;
        }

        private void OnPostMaxInit()
        {
            RegisterAdEventCallbacks();
            LoadAds();
        }

        private void RegisterAdEventCallbacks()
        {
            ////Interstitial Callbacks
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += InterstitialAd.OnDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += InterstitialAd.OnFailedToDisplay;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += InterstitialAd.OnAdLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += InterstitialAd.OnHidden;
            ////Rewarded Callbacks
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += RewardedAd.OnDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += RewardedAd.OnFailedToDisplay;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += RewardedAd.OnAdLoadFailed;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += RewardedAd.OnHidden;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += RewardedAd.OnReceivedReward;

            //// AppOpenAd Callbacks
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += AppOpenInterAd.OnDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += AppOpenInterAd.OnFailedToDisplay;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += AppOpenInterAd.OnAdLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += AppOpenInterAd.OnHidden;
        }

        private void LoadAds()
        {
            InterstitialAd.Load();
            AppOpenInterAd.Load();
            RewardedAd.Load();
            BannerAd.CreateBanner();
        }
    }
}
