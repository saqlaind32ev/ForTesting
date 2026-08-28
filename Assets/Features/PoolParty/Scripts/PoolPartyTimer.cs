using System;
using System.Collections.Generic;
using Features.ServerTime;
using UnityEngine;
using Mindstorm.CustomExtensions;
using Mindstorm.Variables;

namespace PoolParty
{
    // [CreateAssetMenu(fileName = "PoolPartyTimer", menuName = "Live Ops/Pool Party/PoolPartyTimer")]
    public class PoolPartyTimer : ScriptableObject
    {
        [Header("Variables")]
        [SerializeField] private DBInt PoolPartyStateEndTimeEpoch;
        [SerializeField] private DBInt PoolPartyLastJoinDateEpoch;
        
        #region Public Methods/Properties

        public DateTime CurrentTime => GlobalTime.Now;

        public int CurrentTimeEpoch => CurrentTime.ToUnixTimeSeconds();

        public int StateEndTimeEpoch => PoolPartyStateEndTimeEpoch.GetValue();

        public int SecondsTillCurrentDayEnd => CurrentTime.EndOfDay().ToUnixTimeSeconds();
        
        public int NextEventStartTime(List<DayOfWeek> eventDays)
        {
            DayOfWeek currentDay = CurrentTime.DayOfWeek;

            // Sort the event days
            eventDays.Sort();

            foreach (DayOfWeek day in eventDays)
            {
                if (day > currentDay)
                {
                    int daysToAdd = (int)day - (int)currentDay;
                    return CurrentTime.Date.AddDays(daysToAdd).ToUnixTimeSeconds();
                }
            }

            // If no days are found in the future, find the next occurrence in the next week
            DayOfWeek nextEventDay = eventDays[0];
            int daysUntilNextWeek = (7 - (int)currentDay) + (int)nextEventDay;
            return CurrentTime.Date.AddDays(daysUntilNextWeek).ToUnixTimeSeconds();
        }

        public bool IsEventDay(List<DayOfWeek> activeDaysOfWeek)
        {
            if (activeDaysOfWeek == null) return false;

            return activeDaysOfWeek.Contains(CurrentTime.DayOfWeek);
        }
        
        public bool HasStateTimeExpired()
        {
            return CurrentTimeEpoch > PoolPartyStateEndTimeEpoch;
        }
        
        public void SetStateEndTime(int time)
        {
            PoolPartyStateEndTimeEpoch.SetValue(time);
        }
        
        public int GetDaysSinceLastJoin()
        {
            DateTime today = CurrentTime.Date;
            DateTime lastJoinDate = DateTimeOffset.FromUnixTimeSeconds(PoolPartyLastJoinDateEpoch.GetValue()).Date;
            
            int daysSinceLastJoin = (today - lastJoinDate).Days;

            return daysSinceLastJoin;
        }

        public void UpdateLastJoinDate()
        {
            int time = CurrentTime.Date.ToUnixTimeSeconds();
            PoolPartyLastJoinDateEpoch.SetValue(time);
        }
        
        #endregion
    }
}