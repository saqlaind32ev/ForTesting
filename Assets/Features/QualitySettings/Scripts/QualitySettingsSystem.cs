using System;
using UnityEngine;

using Sirenix.Utilities;
using Mindstorm.Variables;

namespace QualitySettings
{

    // [CreateAssetMenu(fileName = "HexaQualitySettings", menuName = "QualitySettings/HexaQualitySettings")]
    public class QualitySettingsSystem : ScriptableObject
    {
       [NonSerialized] private QualitySettingsObject _qualitySettings;
       
       [SerializeField] private QualitySetiingsConfig HexaQualitySetiingsConfig;
       [SerializeField] private DBBool PerformanceModeEnabled;
       [SerializeField] private DBString SaveString;
       [SerializeField] private Bool CanShowEventLogs;

       private readonly int ANDROID_HIGH_AVERAGE_CPU_VRAM_MEMORY = 7000;
       private readonly int ANDROID_MEDIUM_AVERAGE_CPU_VRAM_MEMORY = 6000;
       
       private readonly int IOS_HIGH_AVERAGE_CPU_VRAM_MEMORY = 3000;
       private readonly int IOS_MEDIUM_AVERAGE_CPU_VRAM_MEMORY = 2200;

           
       #region Public Methods/Properties
       
       public int DeviceQualityTierAfterSegmentation
       {
           get => HexaSortQualitySettings.DeviceTierAfterSegmentation;
           set => HexaSortQualitySettings.DeviceTierAfterSegmentation = value;
       }
       public int CurrentDeviceQualityTier
       {
           get => HexaSortQualitySettings.CurrentDeviceQualityTier;
           set => HexaSortQualitySettings.CurrentDeviceQualityTier = value;
       }
       
       public void SetQualitySettings(QualitySettingsType qualitySetting)
       {
          SetQualityVariables(qualitySetting);
       }
       
       public void ApplyMainMenuQualitySettings()
       {
           if (!CanApplyQualitySettings || !HexaQualitySetiingsConfig.EnableMainMenuQualitySettings)
           {
               ApplyQualitySettings(GameQualitySettingsType.MainMenuHigh);
               return;
           }
           
           ApplyQualitySettings((GameQualitySettingsType)MainMenuQualitySettings);
       }
       
       public void ApplyInGameQualitySettings()
       {
           if (!CanApplyQualitySettings || !HexaQualitySetiingsConfig.EnableInGameQualitySettings)
           {
               ApplyQualitySettings(GameQualitySettingsType.InGameHigh);
               return;
           }
           
           ApplyQualitySettings((GameQualitySettingsType)InGameQualitySettings);
       }

       public void ApplySegmentation()
       {
           try
           {
               if (SystemInfo.deviceType != DeviceType.Handheld)
               {
                   return;
               }

               int cpuCores = SystemInfo.processorCount;
               int gpuMem = SystemInfo.graphicsMemorySize;
               int sysMem = SystemInfo.systemMemorySize;

               QualitySettingsType qualityTier = AssignMobileQualityTier(cpuCores, gpuMem, sysMem);
               SetQualityVariables(qualityTier);
               DeviceQualityTierAfterSegmentation = (int)qualityTier;
               Save();
           }
           catch (Exception e)
           {
               SetQualityVariables(QualitySettingsType.High);
           }
       }

       public void ApplyGameBoost(bool toggleButtonsEnabled)
       {
           if (toggleButtonsEnabled)
           {
               int currentTier = CurrentDeviceQualityTier;
               if (currentTier == (int)QualitySettingsType.Low)
               {
                   CurrentDeviceQualityTier = (int)QualitySettingsType.VeryLow;
               }
               else
               {
                   currentTier--;
                   currentTier = Math.Clamp(currentTier, (int)QualitySettingsType.Low, (int)QualitySettingsType.High);
                   CurrentDeviceQualityTier = currentTier;
               }
              
               SetQualitySettings((QualitySettingsType)CurrentDeviceQualityTier);
           }
           else
           {
               SetQualitySettings((QualitySettingsType)DeviceQualityTierAfterSegmentation);
           }

           ApplyMainMenuQualitySettings();
       }
       #endregion

       #region Private Methods/Properties
       
       private bool IsEnabled
       {
           get
           {
               if (PerformanceModeEnabled.GetValue()) return true;

               return HexaQualitySetiingsConfig.IsEnabled;
           }
       }
       
       private bool CanApplyQualitySettings
       {
           get
           {
               if(!IsEnabled) return false;
#if UNITY_IOS
           if (HexaQualitySetiingsConfig.EnableOnIOS)
           {
               return true;
           }
#endif
#if UNITY_ANDROID
               if (HexaQualitySetiingsConfig.EnableOnAndroid)
               {
                   return true;
               }
#endif

               return false;
           }
       }
       
        private QualitySettingsType AssignMobileQualityTier(int cpuCores, int gpuMem, int sysMem)
       {
#if UNITY_IOS
            return IOSTiering(cpuCores, gpuMem, sysMem);
#endif
#if UNITY_ANDROID
           return AndriodTiering(cpuCores, gpuMem, sysMem); 
#endif
           return QualitySettingsType.High;
       }

       private QualitySettingsType IOSTiering(int cpuCores, int gpuMem, int sysMem)
       {
           var tier =GetIOSAverageTier(gpuMem + sysMem);
           if (CanShowEventLogs.GetValue())
           {
               Debug.Log($"[INFO][HQS] Device Quality Tier: {tier} | CPU Cores: {cpuCores}, GPU Memory: {gpuMem}MB, System Memory: {sysMem}MB");
           }

           return tier;
       }
       private QualitySettingsType AndriodTiering(int cpuCores, int gpuMem, int sysMem)
       {
           var tier = GetAndriodAverageTier(gpuMem + sysMem);
           if (CanShowEventLogs.GetValue())
           {
                Debug.Log($"[INFO][HQS] Device Quality Tier: {tier} | CPU Cores: {cpuCores}, GPU Memory: {gpuMem}MB, System Memory: {sysMem}MB");
           }
           return tier;
       }

       private QualitySettingsType GetAndriodAverageTier(float memories)
       {
           float avg = memories / 2;
           if (avg >= ANDROID_HIGH_AVERAGE_CPU_VRAM_MEMORY)
           {
               return QualitySettingsType.High;
           }
           else if (avg >= ANDROID_MEDIUM_AVERAGE_CPU_VRAM_MEMORY)
           {
               return QualitySettingsType.Medium;
           }
           else
           {
               return QualitySettingsType.Low;
           }
       }
       
       private QualitySettingsType GetIOSAverageTier(float memories)
       {
           float avg = memories / 2;
           if (avg >= IOS_HIGH_AVERAGE_CPU_VRAM_MEMORY)
           {
               return QualitySettingsType.High;
           }
           else if (avg >= IOS_MEDIUM_AVERAGE_CPU_VRAM_MEMORY)
           {
               return QualitySettingsType.Medium;
           }
           else
           {
               return QualitySettingsType.Low;
           }
       }
       private void SetQualityVariables(QualitySettingsType qualitySetting)
       {
           switch (qualitySetting)
           {
               case QualitySettingsType.High:
                   CurrentDeviceQualityTier = (int)QualitySettingsType.High;
                   InGameQualitySettings = (int)GameQualitySettingsType.InGameHigh;
                   MainMenuQualitySettings = (int)GameQualitySettingsType.MainMenuHigh;
                   break;
               case QualitySettingsType.Medium:
                   CurrentDeviceQualityTier = (int)QualitySettingsType.Medium;
                   InGameQualitySettings = (int)GameQualitySettingsType.InGameMedium;
                   MainMenuQualitySettings = (int)GameQualitySettingsType.MainMenuMedium;
                   break;
               case QualitySettingsType.Low:
                   CurrentDeviceQualityTier = (int)QualitySettingsType.Low;
                   InGameQualitySettings = (int)GameQualitySettingsType.InGameLow;
                   MainMenuQualitySettings = (int)GameQualitySettingsType.MainMenuLow;
                   break;
               case QualitySettingsType.VeryLow:
                     CurrentDeviceQualityTier = (int)QualitySettingsType.VeryLow;
                     InGameQualitySettings = (int)GameQualitySettingsType.InGameVeryLow;
                     MainMenuQualitySettings = (int)GameQualitySettingsType.MainMenuVeryLow;
                     break;
               default:
                   CurrentDeviceQualityTier = (int)QualitySettingsType.High;
                   InGameQualitySettings = (int)GameQualitySettingsType.InGameHigh;
                   MainMenuQualitySettings = (int)GameQualitySettingsType.MainMenuHigh;
                   break;
           }
           Save();
       }
      
       private void ApplyQualitySettings(GameQualitySettingsType qualitysettings)
       {
           int index = GetQualityIndexByName(qualitysettings.ToString());
           if (index == UnityEngine.QualitySettings.GetQualityLevel())
           {
               return;
           }
           UnityEngine.QualitySettings.SetQualityLevel(index);
       }
       
       private int InGameQualitySettings
       {
           get => HexaSortQualitySettings.InGameSetting;
           set => HexaSortQualitySettings.InGameSetting = value;
       }

       private int MainMenuQualitySettings
       {
           get => HexaSortQualitySettings.MainMenuSetting;
           set => HexaSortQualitySettings.MainMenuSetting = value;
       }
       
       private QualitySettingsObject HexaSortQualitySettings
       {
           get
           {
               if (_qualitySettings == null)
               {
                   Load();
                   if (HexaQualitySetiingsConfig.ShowGameBoostButton 
                       && PerformanceModeEnabled && DeviceQualityTierAfterSegmentation == CurrentDeviceQualityTier)
                   {
                      ApplyGameBoost(PerformanceModeEnabled);
                   }
               }
               
               return _qualitySettings;
           }
       }

       private void Load()
       {
           if (!SaveString.GetValue().IsNullOrWhitespace())
               _qualitySettings = JsonUtility.FromJson<QualitySettingsObject>(SaveString);

           if (_qualitySettings == null)
           {
               _qualitySettings = new QualitySettingsObject();
                ApplySegmentation();
           }

           if (_qualitySettings.DeviceTierAfterSegmentation == -1)
           {
               ApplySegmentation();
           }
       }

       private void Save()
       {
           var json = JsonUtility.ToJson(_qualitySettings);
           if(json == SaveString.GetValue())
           {
               return;
           }
           
           SaveString.SetValue(json);
       }

       private int GetQualityIndexByName(string qualityName)
       {
           string[] qualityNames = UnityEngine.QualitySettings.names;
           for (int i = 0; i < qualityNames.Length; i++)
           {
               if (qualityNames[i].Equals(qualityName, System.StringComparison.OrdinalIgnoreCase))
               {
                   return i;
               }
           }
           
           return UnityEngine.QualitySettings.GetQualityLevel();
       }
       
       #endregion
      
       
       [Serializable]
       private class QualitySettingsObject
       {
           public int InGameSetting = 0;
           public int MainMenuSetting = 3;
           public string DeviceQualityTier = "High";
           public int CurrentDeviceQualityTier = -1;
           public int DeviceTierAfterSegmentation = -1;
       }
    }

    public enum GameQualitySettingsType
    {
        InGameHigh = 0,
        InGameLow = 1,
        InGameMedium = 2,
        InGameVeryLow = 6,
        MainMenuHigh = 3,
        MainMenuMedium =4,
        MainMenuLow = 5,
        MainMenuVeryLow = 7,
    }

    public enum QualitySettingsType
    {
        VeryLow = 3,
        Low = 0,
        Medium = 1,
        High = 2
    }
}
