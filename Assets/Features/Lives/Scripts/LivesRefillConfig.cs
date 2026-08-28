using System;
using Mindstorm.RemoteConfig;
using UnityEngine;

namespace Lives
{
    // [CreateAssetMenu(fileName = "LiveRefillConfig", menuName = "Life/LiveRefillConfig")]
    public class LivesRefillConfig : FirebaseJsonRemoteConfig<LivesRefillInfo>
    {
        #region Properties
        
        public int MinimumRvLevel => Config.MinimumRvLevel;
        public int RefillLivesPrice => Config.RefillLivesPrice;
        public int TimeForOneLife => Config.TimeForOneLife;
        public int RVRefillAmount => Config.RVRefillAmount;
        public bool CanGiveFirstFreeRefill => Config.CanGiveFirstFreeRefill;

        private LivesRefillInfo Config
        {
            get
            {
                if (Data == null) Init();
                return Data;
            }
        }

        #endregion
    }

    [Serializable]
    public class LivesRefillInfo : FirebaseJsonData
    {
        public int MinimumRvLevel = 5;
        public int RefillLivesPrice = 500;
        public int TimeForOneLife = 1800;
        public int RVRefillAmount = 1;
        public bool CanGiveFirstFreeRefill;
    }
}