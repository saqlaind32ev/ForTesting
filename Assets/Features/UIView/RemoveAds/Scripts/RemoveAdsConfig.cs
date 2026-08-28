using System;
using System.Collections;
using System.Collections.Generic;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;
using UnityEngine;

namespace RemoveAds
{
    // [CreateAssetMenu(fileName = "RemoveAdsConfig", menuName = "RemoveAds/RemoveAdsConfig")]
    public class RemoveAdsConfig : FirebaseJsonRemoteConfig<RemoveAdsInfo>
    {
        [Header("Objects")]
        [SerializeField] private DBInt Level;
        
        #region Properties
        
        public bool IsEnabled => Config.IsEnabled && Config.MinLevel >= Level;
        public int Cooldown => Config.Cooldown;
        public int PerSessionCount => Config.PerSessionCount;
        public int MinimumCompletedLevelsRequired => Config.MinimumCompletedLevelsRequired;

        private RemoveAdsInfo Config
        {
            get
            {
                if (Data == null)
                {
                    Init();
                }
            
                return Data;
            }
        }

        #endregion
    }
    
    [Serializable]
    public class RemoveAdsInfo : FirebaseJsonData
    {
        public int Cooldown;
        public int PerSessionCount;
        public int MinimumCompletedLevelsRequired;
    }
}
