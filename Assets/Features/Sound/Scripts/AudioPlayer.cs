using Sirenix.OdinInspector;
using UnityEngine;

namespace Sounds
{
    [Required]
    public abstract class AudioPlayer : ScriptableObject
    {
        protected IAudioDriver _audioDriver;
        protected virtual IAudioDriver AudioDriver
        {
            get
            {
                _audioDriver = AudioFactory.GetAudioDriver();
                return _audioDriver;
            }
        }

        protected virtual void PlaySound(string id)
        {
            AudioDriver.PlaySoundWithPitch(id, 1f);
        }

        protected virtual void PlaySound(string id, float volume, bool isLooping, float loopOffset,
            float fadeInDuration, float fadeOutDuration)
        {
            AudioDriver.PlaySound(id,volume, isLooping, loopOffset, fadeInDuration, fadeOutDuration);
        }
        
        protected virtual void PlaySound(string id, float volume, bool isLooping, float loopOffset,
            float fadeInDuration, float fadeOutDuration,float startWait)
        {
            AudioDriver.PlaySound(id,volume, isLooping, loopOffset, fadeInDuration, fadeOutDuration,startWait);
        }

        protected virtual void PlaySound(string id, float volume)
        {
            AudioDriver.PlaySound(id, volume);
        }

        protected virtual void PlaySound(string id, float volume, float pitch)
        {
            AudioDriver.PlaySound(id, volume, pitch);
        }

        protected virtual void PlaySound(string id, string parameterName, string parameterValue)
        {
            AudioDriver.PlaySound(id, parameterName, parameterValue);
        }
        
        protected virtual void PlaySound(string id, float volume, string parameterName, string parameterValue)
        {
            AudioDriver.PlaySound(id, volume, parameterName, parameterValue);
        }
        
        protected virtual void PlaySound(string id, float volume, string parameterName, int parameterValue)
        {
            AudioDriver.PlaySound(id, volume, parameterName, parameterValue);
        }
        
        protected virtual void PlaySound(string id, string parameterName, int parameterValue)
        {
            AudioDriver.PlaySound(id, parameterName, parameterValue);
        }

        protected virtual void PlaySoundWithPitch(string id, float pitch)
        {
            AudioDriver.PlaySoundWithPitch(id, pitch);
        }

        protected void ChangeSound(string id, string previousSoundId)
        {
            AudioDriver.ChangeSound(id, previousSoundId);
        }

        protected void ChangePitch(string id, float pitch)
        {
            AudioDriver.ChangePitch(id, pitch);
        }

        protected void ChangeVolume(string id, float volume)
        {
            AudioDriver.ChangeVolume(id, volume);
        }

        public void StopSound(string id)
        {
            var audioDriver = AudioFactory.GetAudioDriverFromID(id);
            
            if (audioDriver != null)
            {
                audioDriver.StopSound(id);
            }
        }

        public void StopSound(string id, bool forceStop)
        {
            var audioDriver = AudioFactory.GetAudioDriverFromID(id);

            if (audioDriver != null)
            {
                audioDriver.StopSound(id, forceStop);
            }
        }

        protected virtual void PauseSound(string id)
        {
            var audioDriver = AudioFactory.GetAudioDriverFromID(id);
            if (audioDriver != null)
            {
                audioDriver.Pause(id);
            }
        }

        protected virtual void ResumeSound(string id)
        {
            var audioDriver = AudioFactory.GetAudioDriverFromID(id);
            if (audioDriver != null)
            {
                audioDriver.Resume(id);
            }
        }
    }
}