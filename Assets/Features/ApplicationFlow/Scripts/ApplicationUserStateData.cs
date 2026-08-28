using System;
using System.Collections.Generic;

namespace ApplicationFlow
{
    [Serializable]
    public class ApplicationUserStateData
    {
        public int InstallTime;
        public int DaysSinceInstallAbsolute;
        public int DaysSinceInstallRelative;
        public int SessionCount;
        public int LevelsCompletedInSession;
        public int SessionStartTime;
        public int LastSessionStartTime;
        public int LastSessionPauseTime;
        public int LastPurchaseTime;
        public string LastPurchaseSku;
        public float LastPurchaseValue;
        public string FavoriteSku;
        public string FavoriteIntent;
        public float IAPRevenue;
        public float AdRevenue;
    }

    [Serializable]
    public class AppEventList
    {
        public List<AppEventData> Events = new List<AppEventData>();
        public void AddEvent(AppEventType type, int levelId)
        {
            var eventData = new AppEventData
            {
                Type = type,
                Level = levelId,
                Time = (int)DateTimeOffset.Now.ToUnixTimeSeconds()
            };
            Events.Add(eventData);
        }
    }

    [Serializable]
    public class AppEventData
    {
        public AppEventType Type;
        public int Level;
        public int Time;
    }

    public enum AppEventType
    {
        LevelCompleted = 1,
        LevelFailed = 2,
    }
}
