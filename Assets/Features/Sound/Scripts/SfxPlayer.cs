namespace Sounds
{
    public class SfxPlayer : AudioPlayer
    {
        protected override void PlaySound(string id)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id);
            }
        }

        protected override void PlaySound(string id, float volume, bool isLooping, float loopOffset,
            float fadeInDuration, float fadeOutDuration)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id,volume, isLooping, loopOffset, fadeInDuration, fadeOutDuration);
            }
        }
        
        protected override void PlaySound(string id, float volume, bool isLooping, float loopOffset,
            float fadeInDuration, float fadeOutDuration,float startWait)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id,volume, isLooping, loopOffset, fadeInDuration, fadeOutDuration,startWait);
            }
        }

        protected override void PlaySound(string id, float volume)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id, volume);
            }
        }

        protected override void PlaySound(string id, float volume, float pitch)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id, volume, pitch);
            }
        }
        
        protected override void PlaySound(string id, string parameterName, string parameterValue)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id, parameterName, parameterValue);
            }
        }
        
        protected override void PlaySound(string id, float volume, string parameterName, string parameterValue)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id, volume, parameterName, parameterValue);
            }
        }
        
        protected override void PlaySound(string id, float volume, string parameterName, int parameterValue)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id, volume, parameterName, parameterValue);
            }
        }
        
        protected override void PlaySound(string id, string parameterName, int parameterValue)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySound(id, parameterName, parameterValue);
            }
        }

        protected override void PlaySoundWithPitch(string id, float pitch)
        {
            if (SoundSettings.IsSoundEnabled)
            {
                base.PlaySoundWithPitch(id, pitch);
            }
        }
    }
}