using Gameplay;
using UnityEngine;

namespace Sounds
{
    // [CreateAssetMenu(fileName = "SoundSystem", menuName = "Sounds/SoundSystem")]
    public class SoundSystem : SfxPlayer
    {
        [Header("Generic Sounds")]
        [SerializeField] private SoundReference ButtonClick;
        
        [Header("Gameplay Sounds")]
        [SerializeField] private SoundReference ConfettiSound;
        [SerializeField] private SoundReference BoosterUnlockSound;
        [SerializeField] private SoundReference LevelCompleteSound;
        [SerializeField] private SoundReference FailSound;
        
        [Header("Main Menu Sounds")]
        [SerializeField] private SoundReference PopSound;
        [SerializeField] private SoundReference BucketDisappearSound;
        [SerializeField] private SoundReference CartRollingSound;
        
        [Header("Booster Sounds")]
        [SerializeField] private SoundReference ClearBoosterSound;
        [SerializeField] private SoundReference MagnetBoosterSound;
        [SerializeField] private SoundReference ShuffleBoosterSound;
        [SerializeField] private SoundReference ExtraSlotBoosterSparkleSound;
        [SerializeField] private SoundReference ExtraSlotBoosterPopSound;
        
        [Header("Mechanic Sounds")]
        [SerializeField] private SoundReference PinReleaseSound;
        [SerializeField] private SoundReference KeyUnlockSound;

        #region Generic Sounds

        public void PlayButtonClickSound()
        {
            PlaySound(ButtonClick);
        }

        #endregion

        #region Gameplay Sounds

        public void PlayConfettiSound()
        {
            PlaySound(ConfettiSound);
        }
        
        public void PlayBoosterUnlockSound()
        {
            PlaySound(BoosterUnlockSound);
        }
        
        public void PlayLevelCompleteSound()
        {
            PlaySound(LevelCompleteSound);
        }

        public void PlayFailSound()
        {
            PlaySound(FailSound);
        }

        #endregion

        #region Main Menu Sounds

        public void PlayPopSound()
        {
            PlaySound(PopSound);
        }
        
        public void PlayBucketDisappearSound()
        {
            PlaySound(BucketDisappearSound);
        }

        public void PlayCartRollingSound()
        {
            PlaySound(CartRollingSound);
        }

        #endregion

        #region Booster Sounds

        public void PlayClearBoosterSound()
        {
            PlaySound(ClearBoosterSound);
        }
        
        public void PlayMagnetBoosterSound()
        {
            PlaySound(MagnetBoosterSound);
        }
        
        public void PlayShuffleBoosterSound()
        {
            PlaySound(ShuffleBoosterSound);
        }

        #endregion

        #region Mechanic Sounds

        public void PlayPinReleaseSound()
        {
            PlaySound(PinReleaseSound);
        }
        
        public void PlayKeyUnlockSound()
        {
            PlaySound(KeyUnlockSound);
        }

        public void PlayExtraSlotBoosterSparkleSound()
        {
            PlaySound(ExtraSlotBoosterSparkleSound);
        }
        
        public void PlayExtraSlotBoosterPopSound()
        {
            PlaySound(ExtraSlotBoosterPopSound);
        }

        #endregion
    }
}