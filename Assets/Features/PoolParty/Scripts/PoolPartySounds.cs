using UnityEngine;

using Sounds;

namespace PoolParty
{
    //[CreateAssetMenu(fileName = "PoolPartySounds", menuName = "Live Ops/Pool Party/PoolPartySounds")]
    public class PoolPartySounds : SfxPlayer
    {
        [SerializeField] private SoundReference SparklePopSound;

        #region Public Methods/Properties

        public void PlayButtonClickSound()
        {
            Feedbacks.Instance.ButtonClick.PlayFeedbacks();
        }

        public void PlayBackgroundMusic()
        {
            
        }

        public void PlayCardPopSound()
        {
            Feedbacks.Instance.PoolPartyCardPop.PlayFeedbacks();
        }

        public void PlayCardJumpSound()
        {
            Feedbacks.Instance.PoolPartyCardJump.PlayFeedbacks();
        }

        public void PlayCardFallSound()
        {
            Feedbacks.Instance.PoolPartyCardFall.PlayFeedbacks();
        }

        public void PlayCongratulationsAppearSound()
        {
            Feedbacks.Instance.BoostersClaim.PlayFeedbacks();
        }

        public void PlayUIAppearSound()
        {
            
        }

        public void PlaySparklePopSound()
        {
            PlaySound(SparklePopSound);
        }

        public void StopSoundsAndMusic()
        {
            StopSound(SparklePopSound);
        }

        #endregion
    }
}