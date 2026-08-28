using System;
using Mindstorm.CustomExtensions;
using Mindstorm.ServerTime;

namespace Features.ServerTime
{
    public static class GlobalTime
    {
        private static ServerTimeSystem _serverTimeSystem;
        
        public static void Init(ServerTimeSystem serverTimeSystem)
        {
            _serverTimeSystem = serverTimeSystem;
        }

        #region Public Properties

        public static bool IsAvailable => _serverTimeSystem != null && _serverTimeSystem.IsAvailable;
        public static bool IsValidSessionTime => _serverTimeSystem != null && _serverTimeSystem.IsValidSessionTime;
        public static DateTime Now => _serverTimeSystem != null ?  _serverTimeSystem.GetCurrenTime() : DateTime.Now;
        
        public static int NowEpoch => Now.ToEpoch();
        
        #endregion
    }
}