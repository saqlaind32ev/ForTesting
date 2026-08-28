using Mindstorm.Variables;
using UnityEngine;

namespace Sounds
{
    public static class SoundSettings
    {
        public delegate void SoundToggle(bool soundStatus);
        public static event SoundToggle SoundToggled;
        
        private static DBBool _musicEnabled;
        private static DBBool _soundEnabled;
        private static BackgroundSounds _bgSounds;

        public static bool IsMusicEnabled
        {
            get
            {
                return _musicEnabled == null ? true : _musicEnabled;
            }
        }

        public static bool IsSoundEnabled
        {
            get
            {
                return _soundEnabled == null ? true : _soundEnabled;
            }
        }

        public static void Initialize(BackgroundSounds bgSounds, DBBool musicEnabled, DBBool soundEnabled)
        {
            _musicEnabled = musicEnabled;
            _soundEnabled = soundEnabled;
            _bgSounds = bgSounds;
            
            Feedbacks.Instance.SetSoundsStatus(_soundEnabled);
        }

        public static void Initialize(DBBool musicEnabled, DBBool soundEnabled)
        {
            _musicEnabled = musicEnabled;
            _soundEnabled = soundEnabled;
        }

        public static void ToggleMusic()
        {
            _musicEnabled.SetValue(!_musicEnabled);
            _bgSounds.MusicToggled();
        }

        public static void ToggleSound()
        {
            _soundEnabled.SetValue(!_soundEnabled);
            Feedbacks.Instance.SetSoundsStatus(_soundEnabled);
            
            SoundToggled?.Invoke(_soundEnabled);
        }
    }
}