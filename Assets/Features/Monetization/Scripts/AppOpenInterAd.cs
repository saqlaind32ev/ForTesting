using Monetization;
using UnityEngine;

namespace UM.Ads
{
    [CreateAssetMenu(fileName = "AppOpenInterAd", menuName = "Ads/App Open Inter Ad")]
    public class AppOpenInterAd : InterstitialAd
    {
        protected override string AdUnitId()
        {
            return MaxAdsConfig.AppOpenAdId;
        }
    }
}