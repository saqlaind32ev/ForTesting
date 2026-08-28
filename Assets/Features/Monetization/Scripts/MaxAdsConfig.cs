using UnityEngine;

namespace Monetization
{
    [CreateAssetMenu(fileName = "MaxAdsConfig", menuName = "Monetization/Max Ads Config")]
    public class MaxAdsConfig : ScriptableObject
    {
        [SerializeField] private string AndroidRewardedAdId = "8d8540d003d7d82c";
        [SerializeField] private string AndroidInterAdId = "444f4f1668516bf8";
        [SerializeField] private string AndroidAppOpenAdId = "444f4f1668516bf8";
        [SerializeField] private string AndroidBannerAdId = "079a89b5ccd7882d";
        
        [SerializeField] private string IOSRewardedAdId = "ac3f33d083453abb";
        [SerializeField] private string IOSInterAdId = "eb45ede69d000f46";
        [SerializeField] private string IOSAppOpenAdId = "eb45ede69d000f46";
        [SerializeField] private string IOSBannerAdId = "fa754f46500e5202";

        public string RewardedAdId
        {
            get
            {
                #if UNITY_IOS
                return IOSRewardedAdId;
                #endif
                return AndroidRewardedAdId;
            }
        }

        public string InterAdId
        {
            get
            {
                #if UNITY_IOS
                return IOSInterAdId;
                #endif
                return AndroidInterAdId;
            }
        }

        public string AppOpenAdId
        {
            get
            {
                #if UNITY_IOS
                return IOSAppOpenAdId;
                #endif
                return AndroidAppOpenAdId;
            }
        }

        public string BannerAdId
        {
            get
            {
                #if UNITY_IOS
                return IOSBannerAdId;
                #endif
                return AndroidBannerAdId;
            }
        }
    }
}
