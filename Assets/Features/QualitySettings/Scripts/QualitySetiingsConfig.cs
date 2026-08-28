using System;
using UnityEngine;

namespace QualitySettings
{

    [CreateAssetMenu(fileName = "HexaQualitySetiingsConfig",menuName = "HexaQualitySetting/HexaQualitySetiingsConfig")]
    public class QualitySetiingsConfig : ScriptableObject
    {
        [SerializeField] private QuailitySettingsConfigInfo Info = new ();
        
        public bool IsEnabled => Info.IsEnabled;
        public bool EnableMainMenuQualitySettings => IsEnabled && Info.EnableMainMenuQualitySettings;
        public bool EnableInGameQualitySettings => IsEnabled && Info.EnableInGameQualitySettings;
        public bool EnableOnIOS => IsEnabled && Info.EnableOnIOS;
        public bool EnableOnAndroid => IsEnabled && Info.EnableOnAndroid;
        public bool ShowGameBoostButton
        {
            get
            {
#if UNITY_IOS
                return IsEnabled && Info.ShowGameBoostButton && Info.EnableOnIOS;
#elif UNITY_ANDROID
                return IsEnabled && Info.ShowGameBoostButton && Info.EnableOnAndroid;
#else
                return false;
#endif
            }
        }
    }

    [Serializable]
    public class QuailitySettingsConfigInfo
    {
        public bool IsEnabled = true;
        public bool EnableMainMenuQualitySettings = true;
        public bool EnableInGameQualitySettings;
        public bool EnableOnIOS;
        public bool EnableOnAndroid = true;
        public bool ShowGameBoostButton = true;
    }
}