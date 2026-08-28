namespace Sounds
{
    public interface IAudioDriver
    {
        public void PlaySound(string id);

        public void PlaySound(string id, float volume);

        public void PlaySound(string id, float volume, bool isLooping, float loopOffset,
            float fadeInDuration, float fadeOutDuration);
        
        public void PlaySound(string id, float volume, bool isLooping, float loopOffset,
            float fadeInDuration, float fadeOutDuration,float startWait);

        public void PlaySound(string id, float volume, float pitch);

        public void PlaySound(string id, float volume, string parameterName, string parameterValue);
        
        public void PlaySound(string id, float volume, string parameterName, int parameterValue);
        
        public void PlaySound(string id, string parameterName, string parameterValue);
        
        public void PlaySound(string id, string parameterName, int parameterValue);

        public void PlaySoundWithPitch(string id, float pitch);

        public void ChangeSound(string id, string previousSoundId);
        
        public void ChangePitch(string id, float pitch);
        
        public void ChangeVolume(string id, float volume);

        public void StopSound(string id);

        public void StopSound(string id, bool forceStop);
        
        public void Pause(string id);
        
        public void Resume(string id);
        
        public void ResetSettings();
    }
}