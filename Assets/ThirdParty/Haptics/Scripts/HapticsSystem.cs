using Lofelt.NiceVibrations;
using Mindstorm.Variables;
using PresetType = Lofelt.NiceVibrations.HapticPatterns.PresetType;

namespace Haptics
{
    public static class HapticsSystem
    {
        private static DBBool HapticsEnabled;

        public static bool IsHapticEnabled => HapticsEnabled == null ? false : HapticsEnabled;

        public static void Initialize(DBBool hapticsEnabled)
        {
            HapticsEnabled = hapticsEnabled;
            HapticController.hapticsEnabled = HapticsEnabled;
        }

        public static void ToggleHaptics()
        {
            HapticsEnabled.SetValue(!HapticsEnabled);
            HapticController.hapticsEnabled = HapticsEnabled;
        }

        public static void PlayLightHaptic()
        {
            PlayHapticPattern(PresetType.LightImpact);
        }
    
        public static void PlayMediumHaptic()
        {
            PlayHapticPattern(PresetType.MediumImpact);
        }
    
        public static void PlayHeavyHaptic()
        {
            PlayHapticPattern(PresetType.HeavyImpact);
        }
    
        public static void PlaySoftHaptic()
        {
            PlayHapticPattern(PresetType.SoftImpact);
        }
    
        public static void PlaySelectionHaptic()
        {
            PlayHapticPattern(PresetType.Selection);
        }
    
        public static void PlayFailHaptic()
        {
            PlayHapticPattern(PresetType.Failure);
        }


        private static void PlayHapticPattern(PresetType presetType)
        {
            if(HapticsEnabled == null) return;
            
            if(HapticsEnabled)
                HapticPatterns.PlayPreset(presetType);
        }
    }
}