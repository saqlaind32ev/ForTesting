using System;
using System.Collections.Generic;
using Mindstorm.RemoteConfig;

namespace PoolParty
{
    [Serializable]
    public class PoolPartyRemoteData : FirebaseJsonData
    {
        public int EventDuration;
        public int CoolDownDuration;
        public int RewardCoinsAmount;
        public bool CanAutoOpenViews;
        public List<DayOfWeek> ActiveDaysOfWeek;
        public List<PoolPartyStep> PoolPartySteps;
    }
}