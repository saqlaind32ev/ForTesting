using System;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.Utilities;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;

namespace Core.Utils
{
    //[CreateAssetMenu(fileName = "DebuggerValidUsers", menuName = "Debugging/DebuggerValidUsers")]
    public class DebuggerValidUsersConfig : FirebaseJsonRemoteConfig<ValidUsersData>
    {
        [Header("Variables")]
        [SerializeField] private DBString UserId;
        
        private ValidUsersData Config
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
        
        public bool IsValid
        {
            get
            {
                if (!Config.IsEnabled) return true;

                if (Config.IsGlobalAllowed) return true;

                var userId = UserId.GetValue();

                if (string.IsNullOrWhiteSpace(userId)) return false;

                if (Config.UsersList == null || Config.UsersList.Count == 0) return false;

                return Config.UsersList.Contains(userId);
            }
        }
    }
    
    [Serializable]
    public class ValidUsersData : FirebaseJsonData
    {
        public bool IsGlobalAllowed;
        public List<string> UsersList;
    }
}