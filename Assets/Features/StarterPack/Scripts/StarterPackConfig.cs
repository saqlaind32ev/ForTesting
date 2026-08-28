using System;
using Features.ServerTime;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;
using UnityEngine;

namespace StarterPack
{
    [CreateAssetMenu(fileName = "StarterPackConfig", menuName = "StarterPack/StarterPackConfig")]
    public class StarterPackConfig : FirebaseJsonRemoteConfig<StarterPackInfo>
    {
        [Header("Variables")]
        [SerializeField] private DBInt StarterPackStartTimeEpoch;
        [SerializeField] private DBInt Level;
        
        #region Properties
        
        public bool IsEnabled => Config.IsEnabled && Level.GetValue() >= Config.MinLevel;
        public int RemainingTime => EndTime - CurrentTime;
        public int CurrentTime => GlobalTime.NowEpoch;
        private int StartTime => StarterPackStartTimeEpoch.GetValue();
        private int Duration => Config.MaxOfferDuration * 24 * 60 * 60;
        private int EndTime => StartTime + Duration;
        public int MinCompletedLevels => Config.LevelsRequiredForMainMenuFSP;

        private StarterPackInfo Config
        {
            get
            {
                if (Data == null) Init();
                return Data;
            }
        }

        #endregion

        #region Public Functions

        public void Add1DayToDuration()
        {
            Config.MaxOfferDuration += 1;
        }

        public void Remove1DayFromDuration()
        {
            if (Config.MaxOfferDuration <= 0) return;
            Config.MaxOfferDuration -= 1;
        }

        #endregion
    }

    [Serializable]
    public class StarterPackInfo : FirebaseJsonData
    {
        public int MaxOfferDuration;
        public int LevelsRequiredForMainMenuFSP;
    }
}