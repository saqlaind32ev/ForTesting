using Sirenix.OdinInspector;
using UnityEngine;

namespace Sounds
{
    [CreateAssetMenu(fileName = "BackgroundSounds", menuName = "Sounds/Background Sounds")]
    public class BackgroundSounds : AudioPlayer
    {
        [Header("Sounds")]
        [SerializeField] private SoundReference BackgroundMusic;

        [SerializeField] private SoundReference MenuMusic;

        private string _currentlyPlayingMusic;

        #region Public Methods

        public void Init(bool isMainMenu)
        {
            if (isMainMenu)
                _currentlyPlayingMusic = MenuMusic;
            else
                _currentlyPlayingMusic = BackgroundMusic;
        }
        
        public void MusicToggled()
        {
            ChangeVolume(BackgroundMusic, GetVolume());
            ChangeVolume(MenuMusic, GetVolume());
        }

        public void PlayMenuMusic()
        {
            _currentlyPlayingMusic = MenuMusic;
            PlaySound(MenuMusic, 1f, true, 0, 0, 0);
        }

        public void StopMenuMusic()
        {
            StopSound(MenuMusic);
        }

        public void PlayBackgroundMusic()
        {
            _currentlyPlayingMusic = BackgroundMusic;
            PlaySound(BackgroundMusic, 1f, true, 0, 0, 0);
        }

        public void StopBackgroundMusic()
        {
            StopSound(BackgroundMusic);
        }

        public void PlayCurrentlyPlayingMusic()
        {
            PlaySound(_currentlyPlayingMusic, 1f, true, 0, 0, 0);
        }

        public void StopCurrentlyPlayingMusic()
        {
            StopSound(_currentlyPlayingMusic);
        }

        #endregion

        #region Private Methods

        [Button]
        private float GetVolume()
        {
            return SoundSettings.IsMusicEnabled ? .6f : 0;
        }

        #endregion

    }
}