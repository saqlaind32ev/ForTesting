using System;
using Mindstorm.RemoteConfig;
using UnityEngine;

namespace Monetization
{
    [CreateAssetMenu(fileName = "AdsControlPanel", menuName = "Ads/AdsControlPanel")]
    public class AdsControlPanel : FirebaseJsonRemoteConfig<AdsConfigData>
    {
        public AdsConfigData Config
        {
            get
            {
                if (Data == null)
                {
                    Init();
                }

                if (Data == null)
                {
                    return new AdsConfigData();
                }

                return Data;
            }
        }
    }

    [Serializable]
    public class AdsConfigData : FirebaseJsonData
    {
        public int NoAdsDaysSinceInstall = 0;
        public int AdDelayOnIAPPurchase = 60;

        [Header("Banner")] 
        public bool BannerAdEnabled = true;
        public int MinimumLevelForBanner = 6;

        [Header("AppOpnen")] 
        public bool AppOpenAdEnabled = true;
        public int AppOpenAdMinDelay = 30;
        public int AppOpenAdMinLevel = 6;

        [Header("Inter")] public bool InterAdEnabled = true;
        public int InterAdMinDelay = 60;
        public int InterAdMinLevel = 6;
    }
}