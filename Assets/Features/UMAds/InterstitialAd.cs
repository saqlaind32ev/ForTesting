using Monetization;
using UnityEngine;

namespace UM.Ads
{
    [CreateAssetMenu(fileName = "InterstitialAd", menuName = "Ads/Interstitial Ad")]
    public class InterstitialAd : FullScreenAd
    {
        protected override string AdUnitId()
        {
            return MaxAdsConfig.InterAdId;
        }
        
        #region Public Methods/Properties

        public override bool Show(string placement, IFullScreenAd listener)
        {
            _listener = listener;

            if (CanSkipAds)
            {
                SkipShowAd(placement);
                return true;
            }

            if (IsAdLoaded())
            {
                MaxSdk.ShowInterstitial(AdUnitId(), placement);
                return true;
            }
            else
            {
                _listener = null;
                Load();
                return false;
            }
        }

        public override void Load()
        {
            if (!MaxSdk.IsInterstitialReady(AdUnitId()))
            {
                MaxSdk.LoadInterstitial(AdUnitId());
            }
        }

        public override bool IsAdLoaded()
        {
            if (MaxSdk.IsInterstitialReady(AdUnitId()))
            {
                return true;
            }

            Load();
            return MaxSdk.IsInterstitialReady(AdUnitId());
        }

        public override bool IsAdReady()
        {
            return MaxSdk.IsInterstitialReady(AdUnitId());
        }

        public override void OnHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (_listener == null) return;

            base.OnHidden(adUnitId, adInfo);
            _listener?.AdHidden(this, true, adInfo.Placement);
            _listener = null;
        }

        public override void OnReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            if (_listener == null) return;

            base.OnReceivedReward(adUnitId, reward, adInfo);
            _listener = null;
        }

        #endregion
    }
}