using System;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;
using UnityEngine;

namespace MainMenu
{
    // [CreateAssetMenu(fileName = "MainMenuConfig", menuName = "Remote Config/MainMenuConfig")]
    public class MainMenuConfig : FirebaseJsonRemoteConfig<MainMenuInfo>
    {
        [Header("Variables")] 
        [SerializeField] private DBInt Level;
        
        #region Properties
        
        public bool IsMainMenuUnlocked => Level >= Config.MainMenuUnlockLevel;

        private MainMenuInfo Config
        {
            get
            {
                if (Data == null)
                    Init();
                
                return Data;
            }
        }

        #endregion
    }

    [Serializable]
    public class MainMenuInfo : FirebaseJsonData
    {
        public int MainMenuUnlockLevel;
    }
}