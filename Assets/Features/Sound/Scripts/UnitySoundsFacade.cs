using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Sounds
{
    public class UnitySoundsFacade : MonoBehaviour, IAudioDriver
    {
        [SerializeField] private AudioSource AudioSource;
        [SerializeField] private float AudioFadeInDuration = .2f;
        [SerializeField] private float AudioFadeOutDuration = .2f;

        private float? _volume;
        private Tween _audioFadeTween;
        private Coroutine _soundStopCoroutine;
        private Dictionary<string, AudioClip> _loadedAudios;

        #region Private Methods

        private AudioClip GetAudioClip(string id)
        {
            if (_loadedAudios == null)
            {
                _loadedAudios = new Dictionary<string, AudioClip>();
            }

            if (_loadedAudios.ContainsKey(id))
            {
                return _loadedAudios[id];
            }
            
            var clip = Resources.Load<AudioClip>(id);
            _loadedAudios.Add(id, clip);
            return clip;
        }
        
        private IEnumerator CheckForAudioCompletion(string id, float volume, float clipDuration,float startWait)
        {
            yield return new WaitForSeconds(startWait);

            AudioSource.Play();
            _audioFadeTween = AudioSource.DOFade(volume, AudioFadeInDuration).OnKill(() =>
            {
                AudioSource.volume = volume;
            });
            
            yield return new WaitForSeconds(clipDuration);
            AudioFactory.AddToPool(id, this);
            _soundStopCoroutine = null;
        }
        
        private IEnumerator CheckForAudioCompletion(string id, float clipDuration)
        {
            if (AudioSource.loop)
            {
                yield break;
            }

            yield return new WaitForSeconds(clipDuration);
            AudioFactory.AddToPool(id, this);
            _soundStopCoroutine = null;
        }

        private IEnumerator CheckForAudioLoop(float volume, float clipDuration, float loopOffset,
            float fadeInDuration, float fadeOutDuration,float startWait)
        {
            if (loopOffset == 0)
                loopOffset = 1;
            yield return new WaitForSeconds(startWait);
            AudioSource.loop = true;
            AudioSource.Play();
            _audioFadeTween = AudioSource.DOFade(volume, AudioFadeInDuration).OnKill(() =>
            {
                AudioSource.volume = volume;
            });
        }

        #endregion
        
        #region IAudioDriver
        
        public void PlaySound(string id)
        {
            var audioClip = GetAudioClip(id);
            if (gameObject == null || AudioSource == null || audioClip == null)
                return;
            
            gameObject.SetActive(true);
            
            if (!_volume.HasValue)
            {
                _volume = 1;
            }

            if (!AudioFactory.AddToActivePool(id, this)) return;

            AudioSource.clip = audioClip;
            _audioFadeTween?.Kill();
            AudioSource.Play();
            _audioFadeTween = AudioSource.DOFade(_volume.Value, AudioFadeInDuration).OnKill(() =>
            {
                AudioSource.volume = _volume.Value;
            });

            _soundStopCoroutine = StartCoroutine(CheckForAudioCompletion(id, audioClip.length));
        }

        public void PlaySound(string id, float volume, bool isLooping, float loopOffset,
            float fadeInDuration, float fadeOutDuration,float startWait)
        {
            var audioClip = GetAudioClip(id);
            if (gameObject == null || AudioSource == null || audioClip == null)
                return;
            
            this.gameObject.SetActive(true);
            
            if (!_volume.HasValue)
            {
                _volume = 1;
            }

            if (!AudioFactory.AddToActivePool(id, this)) return;

            AudioSource.clip = audioClip;
            _audioFadeTween?.Kill();
            _volume = volume;
            AudioSource.volume = 0;
            

            if (audioClip)
                _soundStopCoroutine = StartCoroutine(isLooping
                    ? CheckForAudioLoop(volume, audioClip.length, loopOffset, fadeInDuration, fadeOutDuration,startWait)
                    : CheckForAudioCompletion(id,volume, audioClip.length,startWait));
        }

        public void PlaySound(string id, float volume, bool isLooping, float loopOffset, float fadeInDuration,
            float fadeOutDuration)
        {
            PlaySound(id,volume,isLooping,loopOffset,fadeInDuration,fadeOutDuration,0);
        }

        public void PlaySound(string id, float volume)
        {
            _volume = volume;
            AudioSource.volume = _volume.Value;
            PlaySound(id);
        }

        public void PlaySound(string id, float volume, float pitch)
        {
            AudioSource.pitch = pitch;
            PlaySound(id, volume);
        }

        public void PlaySound(string id, float volume, string parameterName, string parameterValue)
        {
            PlaySound(id, volume);
        }

        public void PlaySound(string id, float volume, string parameterName, int parameterValue)
        {
            PlaySound(id, volume);
        }

        public void PlaySound(string id, string parameterName, string parameterValue)
        {
            PlaySound(id);
        }

        public void PlaySound(string id, string parameterName, int parameterValue)
        {
            PlaySound(id);
        }

        public void PlaySoundWithPitch(string id, float pitch)
        {
            AudioSource.pitch = pitch;
            PlaySound(id);
        }

        public void ChangeSound(string id, string previousSoundId)
        {
            StopSound(id);
            _audioFadeTween.OnComplete(() => PlaySound(id));
        }

        public void ChangePitch(string id, float pitch)
        {
            AudioSource.pitch = pitch;
        }

        public void ChangeVolume(string id, float volume)
        {
            _volume = volume;
            AudioSource.volume = _volume.Value;
        }

        public void StopSound(string id)
        {
            if (AudioSource == null) return;
            
            if (GetAudioClip(id) == AudioSource.clip)
            {
                _audioFadeTween?.Kill();
                _audioFadeTween = AudioSource.DOFade(0, AudioFadeOutDuration).OnKill(() =>
                {
                    AudioSource.volume = _volume.HasValue ? _volume.Value : 1;
                    AudioSource.Stop();
                    if(_soundStopCoroutine!=null)
                        StopCoroutine(_soundStopCoroutine);
                    _soundStopCoroutine = null;

                    AudioFactory.AddToPool(id, this);
                });
            }
        }

        public void StopSound(string id, bool forceStop)
        {
            if (AudioSource == null) return;

            if (!forceStop)
            {
                StopSound(id);
            }
            else
            {
                if (GetAudioClip(id) == AudioSource.clip)
                {
                    _audioFadeTween?.Kill();
                    AudioSource.volume = _volume.HasValue ? _volume.Value : 1;
                    AudioSource.Stop();
                    if (_soundStopCoroutine != null)
                        StopCoroutine(_soundStopCoroutine);
                    _soundStopCoroutine = null;

                    AudioFactory.AddToPool(id, this);
                }
            }
        }

        public void Pause(string id)
        {
            if (GetAudioClip(id) == AudioSource.clip)
            {
                if(_soundStopCoroutine!=null)
                    StopCoroutine(_soundStopCoroutine);
                AudioSource.Pause();
            }
        }

        public void Resume(string id)
        {
            var audioClip = GetAudioClip(id);
            
            if (GetAudioClip(id) == AudioSource.clip)
            {
                _soundStopCoroutine = StartCoroutine(CheckForAudioCompletion(id, audioClip.length));
                AudioSource.Play();
            }
        }
        
        public void ResetSettings()
        {
            AudioSource.loop = false;
        }

        [Button]
        private void DebugPlay()
        {
            Debug.LogError($"Is Playing :: {AudioSource.isPlaying}");
            AudioSource.Play();
        }

        #endregion
    }
}