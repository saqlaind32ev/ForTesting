using System;
using System.Collections;
using System.Collections.Generic;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;
using Unity.VisualScripting;
using UnityEngine;

namespace Core.ForceUpdate
{
    [CreateAssetMenu(fileName = "ForceUpdateConfig", menuName = "Gameplay/ForceUpdateConfig")]
    public class ForceUpdateConfig : FirebaseJsonRemoteConfig<ForceUpdateJsonData>
    {
        [SerializeField] private DBBool HasMinimumVersion;
        [NonSerialized] private bool _isShown = false;

        #region Properties

        private ForceUpdateJsonData Config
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
        
        private bool IsEnabled
        {
            get
            {
                if (!Config.IsEnabled) return false;

                return true;
            }
        }
        
        public bool ShowCrossButton => Config.ShowCrossButton;

        #endregion

        #region Override Methods

        public override void FetchComplete()
        {
            base.FetchComplete();
            CheckIfForceUpdateRequired();
        }

        #endregion

        #region Public Methods

        public void MainMenuStateEntered()
        {
            if(_isShown) return;
            if(!IsEnabled) return;
            if(HasMinimumVersion.GetValue()) return;
            
            _isShown = true;
            ForceUpdateView.Create();
        }

        #endregion
        

        #region Private Functions

        private void CheckIfForceUpdateRequired()
        {
            if (!IsEnabled)
            {
                HasMinimumVersion.SetValue(true);
                return;
            }

            Version minVersion  = new Version(Config.MinimumVersion);
            Version appVersion = new Version(Application.version);
            var result = appVersion.CompareTo(minVersion) >= 0;
            HasMinimumVersion.SetValue(result);
        }

        #endregion

        
    }
    
    [Serializable]
    public class ForceUpdateJsonData : FirebaseJsonData
    {
        public string MinimumVersion;
        public bool ShowCrossButton = true;
    }
}