using System;
using System.Collections.Generic;

using UnityEngine;

using Mindstorm.CustomExtensions;
using Mindstorm.Variables;

namespace ApplicationFlow
{
    [CreateAssetMenu(fileName = "ApplicationUserState", menuName = "ApplicationBase/UserState/ApplicationUserState")]
    public class ApplicationUserState : ScriptableObject
    {
        #region Events

        public delegate void Handler();
        public static event Handler NewDayStarted;
        public static event Handler NewSessionStarted;

        #endregion
        
        [Header("Variables")]
        [SerializeField] private DBString ApplicationUserStateDataJson;
        [SerializeField] private DBString ApplicationUserEventsJson;
        [SerializeField] private DBFloat TotalAdRevenue;
        [SerializeField] private DBFloat TotalIAPRevenue;
        [SerializeField] private Int Level;
        
        [NonSerialized] private DateTime SessionPauseTime;
        [NonSerialized] public AppEventList AppEvents = null;
        [NonSerialized] private ApplicationUserStateData _applicationUserStateData;

        #region Public Properties/ Methods
        public int SessionCount => ApplicationUserStateData.SessionCount;
        public int DaysSinceInstallAbsolute => ApplicationUserStateData.DaysSinceInstallAbsolute;
        public int LevelsCompletedInSession => ApplicationUserStateData.LevelsCompletedInSession;
        public int LastSessionPauseTime => ApplicationUserStateData.LastSessionPauseTime;
        
        public void AppLaunch()
        {
            try
            {
                SessionStarted();
                LoadEvents();
            }
            catch (Exception e)
            {

            }
        }
        
        public void SessionPaused(bool hasfocus)
        {
            try
            {
                if (hasfocus)
                {
                    var delta = DateTime.Now - SessionPauseTime;
                    if (delta.TotalMinutes > 30)
                    {
                        SessionStarted();
                    }
                }
                else
                {
                    SessionPauseTime = DateTime.Now;
                    ApplicationUserStateData.LastSessionPauseTime = SessionPauseTime.ToUnixTimeSeconds();
                    SaveUserData();
                    SaveEvents();
                }
            }
            catch (Exception e)
            {

            }
        }

        public void LevelCompleted()
        {
            try
            {
                AddEvent(AppEventType.LevelCompleted, Level-1);
                ApplicationUserStateData.LevelsCompletedInSession++;
                SaveUserData();
            }
            catch (Exception e)
            {

            }
        }
        
        public void LevelFailed()
        {
            try
            {
                AddEvent(AppEventType.LevelFailed, Level);
            }
            catch (Exception e)
            {

            }
        }
        
        public void ItemPurchased(IAPPurchaseData data)
        {
            try
            {
                ApplicationUserStateData.LastPurchaseSku = data.SKU;
                ApplicationUserStateData.LastPurchaseTime = (int)DateTimeOffset.Now.ToUnixTimeSeconds();
                ApplicationUserStateData.LastPurchaseValue = data.Price;
                SaveUserData();
            }
            catch (Exception e)
            {
               
            }
        }
        
        public void UpdateUserState(DBCollection collection)
        {
            if (collection == DBCollection.UserState)
            {
                LoadUserState();
            }
        }

        #endregion

        #region Private Methods

         private void LoadEvents()
        {
            try
            {
                AppEvents = JsonUtility.FromJson<AppEventList>(ApplicationUserEventsJson.GetValue());
                if (AppEvents == null)
                {
                    AppEvents = new AppEventList();
                    AppEvents.Events = new List<AppEventData>();
                    SaveEvents();
                }
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to load application events: " + e.Message);
            }
        }

        private void LoadUserState()
        {
            _applicationUserStateData = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(ApplicationUserStateDataJson.GetValue())
                    && ApplicationUserStateDataJson.GetValue() != "{}")
                {
                    _applicationUserStateData = JsonUtility.FromJson<ApplicationUserStateData>(ApplicationUserStateDataJson.GetValue());
                }
            }
            catch (Exception e)
            {

            }
            finally
            {
                if (_applicationUserStateData == null)
                {
                    _applicationUserStateData = new ApplicationUserStateData
                    {
                        SessionCount = 0,
                        LevelsCompletedInSession = 0,
                        SessionStartTime = (int)DateTimeOffset.Now.ToUnixTimeSeconds(),
                        LastSessionStartTime = (int)DateTimeOffset.Now.ToUnixTimeSeconds()
                    };

                    var installDate = DateTime.Now;

                    _applicationUserStateData.InstallTime = (int)(installDate - DateTime.UnixEpoch).TotalSeconds;
                    _applicationUserStateData.DaysSinceInstallAbsolute = (int)(DateTime.Now - installDate).TotalDays;
                    _applicationUserStateData.DaysSinceInstallRelative = _applicationUserStateData.DaysSinceInstallAbsolute;

                    _applicationUserStateData.FavoriteIntent = "";
                    _applicationUserStateData.IAPRevenue = TotalIAPRevenue;
                    _applicationUserStateData.AdRevenue = TotalAdRevenue;

                    SaveUserData();
                }
            }
        }
        
        private ApplicationUserStateData ApplicationUserStateData
        {
            get
            {
                if (_applicationUserStateData == null)
                {
                    LoadUserState();
                }
                
                return _applicationUserStateData;
            }
        }
        
        private void AddEvent(AppEventType type, int level)
        {
            AppEvents.AddEvent(type, level);
        }

        private void SaveEvents()
        {
            ApplicationUserEventsJson.SetValue(JsonUtility.ToJson(AppEvents));
        }
        private void SaveUserData()
        {
            ApplicationUserStateDataJson.SetValue(JsonUtility.ToJson(_applicationUserStateData));
        }

        private void SessionStarted()
        {
            SessionPauseTime = DateTime.Now;
            
            ApplicationUserStateData.LastSessionStartTime = ApplicationUserStateData.SessionStartTime;
            ApplicationUserStateData.SessionStartTime = (int)DateTimeOffset.Now.ToUnixTimeSeconds();

            var lastSessionStartTime = DateTime.UnixEpoch.AddSeconds(ApplicationUserStateData.LastSessionStartTime);
            if (lastSessionStartTime.Day != DateTime.Now.Day)
            {
                ApplicationUserStateData.SessionCount = 0;
                ApplicationUserStateData.DaysSinceInstallRelative++;
                ApplicationUserStateData.DaysSinceInstallAbsolute = (int)(DateTime.Now - DateTime.UnixEpoch.AddSeconds(ApplicationUserStateData.InstallTime)).TotalDays;
                NewDayStarted?.Invoke();
            }
            else
            {
                NewSessionStarted?.Invoke();
            }

            ApplicationUserStateData.SessionCount++;
            
            ApplicationUserStateData.LevelsCompletedInSession = 0;

            ApplicationUserStateData.IAPRevenue = TotalIAPRevenue;
            ApplicationUserStateData.AdRevenue = TotalAdRevenue;

            SaveUserData();
        }
        
        #endregion
    }
}