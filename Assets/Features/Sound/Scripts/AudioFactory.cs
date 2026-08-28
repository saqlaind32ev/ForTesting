using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Sounds
{
    public static class AudioFactory
    {
        private static IAudioDriver _audioDriver;
        private static IAudioDriver _bgAudioDriver;
        private static List<IAudioDriver> _pool;
        private static GameObject _audioSourcesParent;
        private static readonly string _parentName = "AudioContainer";
        private static Dictionary<string, IAudioDriver> _activeAudioDrivers;

        public static IAudioDriver GetAudioDriver()
        {
            if (_pool == null)
            {
                _pool = new List<IAudioDriver>();
            }

            CheckForParent();
            
            if (_pool.Count == 0)
            {
                var audioPlayer = MonoBehaviour.Instantiate(Resources.Load("AudioPlayer"), _audioSourcesParent.transform);
                _audioDriver = audioPlayer.GetComponent<IAudioDriver>();
            }
            else
            {
                _audioDriver = _pool[0];
                _pool.RemoveAt(0);
            }

            return _audioDriver;
        }

        public static IAudioDriver GetBgAudioDriver()
        {
            CheckForParent();
            
            if (_bgAudioDriver == null)
            {
                var audioPlayer = MonoBehaviour.Instantiate(Resources.Load<AudioSource>("AudioPlayer"), _audioSourcesParent.transform);
                audioPlayer.loop = true;
                _bgAudioDriver = audioPlayer.GetComponent<IAudioDriver>();
            }

            return _bgAudioDriver;
        }

        public static IAudioDriver GetAudioDriverFromID(string id)
        {
            if (_activeAudioDrivers != null && _activeAudioDrivers.ContainsKey(id))
            {
                return _activeAudioDrivers[id];
            }
            
            return null;
        }

        public static bool AddToActivePool(string id, IAudioDriver audioDriver)
        {
            if (_activeAudioDrivers == null)
            {
                _activeAudioDrivers = new Dictionary<string, IAudioDriver>();
            }

            if (!_activeAudioDrivers.ContainsKey(id))
            {
                _activeAudioDrivers.Add(id, audioDriver);

                return true;
            }

            return false;
        }
        
        public static void AddToPool(string id, IAudioDriver audioDriver)
        {
            audioDriver.ResetSettings();
            if (_activeAudioDrivers.ContainsKey(id))
                _activeAudioDrivers.Remove(id);

            if (!_pool.Contains(audioDriver))
                _pool.Add(audioDriver);
        }

        private static void CheckForParent()
        {
            if (_audioSourcesParent == null)
            {
                _audioSourcesParent = new GameObject(_parentName);
                MonoBehaviour.DontDestroyOnLoad(_audioSourcesParent);
            }
        }
    }
}