namespace Economy
{
    public class EconomyAnimationEvents
    {
        public delegate void CounterAnimation();
        public static event CounterAnimation PlayCoinCounterJumpAnim;
        public static event CounterAnimation PlayCoinTextAnim;
        public static event CounterAnimation PlayCoinTextUpdateAnim;
        public static event CounterAnimation PlayButtonPunchAnim;
        public static event CounterAnimation MetaButtonPunchAnim;
        public static event CounterAnimation PlayLivesCounterJumpAnim;

        public static event CounterAnimation PlayLivesCounterLoseAnim;

        public static void PlayCoinCounterJumpAnimation()
        {
            PlayCoinCounterJumpAnim?.Invoke();
        }

        public static void PlayCoinTextAnimation()
        {
            PlayCoinTextAnim?.Invoke();
        }

        public static void PlayCoinCounterTextAnimation()
        {
            PlayCoinTextUpdateAnim?.Invoke();
        }

        public static void PlayButtonPunchAnimation()
        {
            PlayButtonPunchAnim?.Invoke();
        }

        public static void MetaButtonPunchAnimation()
        {
            MetaButtonPunchAnim?.Invoke();
        }
    
        public static void PlayLivesCounterJumpAnimation()
        {
            PlayLivesCounterJumpAnim?.Invoke();
        }

        public static void PlayLivesCounterLoseAnimation()
        {
            PlayLivesCounterLoseAnim?.Invoke();
        }
    }
}
