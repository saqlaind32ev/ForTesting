using Haptics;
using UnityEngine;

public class Feedbacks : MonoBehaviour
{
    [Header("Sounds")]
    public MoreMountains.Feedbacks.MMF_Player ButtonClick;
    public MoreMountains.Feedbacks.MMF_Player Tap;
    public MoreMountains.Feedbacks.MMF_Player TapError;
    public MoreMountains.Feedbacks.MMF_Player SandFall;
    public MoreMountains.Feedbacks.MMF_Player ConfettiExplosion;
    public MoreMountains.Feedbacks.MMF_Player EconomyCoinCollect;
    public MoreMountains.Feedbacks.MMF_Player LivesReward;
    public MoreMountains.Feedbacks.MMF_Player BoostersClaim;
    public MoreMountains.Feedbacks.MMF_Player PadlockShake;
    public MoreMountains.Feedbacks.MMF_Player BattlePassBoosterClaim;
    public MoreMountains.Feedbacks.MMF_Player BattlePassDivider;
    public MoreMountains.Feedbacks.MMF_Player BattlePassBonusBank;
    public MoreMountains.Feedbacks.MMF_Player CollectibleSpawn;
    public MoreMountains.Feedbacks.MMF_Player CollectibleToIcon;
    public MoreMountains.Feedbacks.MMF_Player PoolPartyCardPop;
    public MoreMountains.Feedbacks.MMF_Player PoolPartyCardJump;
    public MoreMountains.Feedbacks.MMF_Player PoolPartyCardFall;
    
    #region Singleton

    private static Feedbacks _instance;
    
    public static Feedbacks Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Instantiate(Resources.Load<Feedbacks>("Feedbacks"));
            }

            return _instance;
        }
        private set => _instance = value;
    }

    #endregion

    #region Mono

    private void Awake()
    {
        if (_instance != null)
        {
            DestroyImmediate(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (_instance == this) 
        {
            _instance = null;
        }
    }

    #endregion

    #region Public Methods

    public void SetSoundsStatus(bool status)
    {
        if (status)
        {
            MoreMountains.Tools.MMSoundManager.Current.UnmuteSfx();
            MoreMountains.Tools.MMSoundManager.Current.UnmuteUI();

            MoreMountains.Tools.MMSoundManager.Current.SetVolumeSfx(1);
            MoreMountains.Tools.MMSoundManager.Current.SetVolumeUI(1);

            MaxSdk.SetMuted(false);
        }
        else
        {
            MoreMountains.Tools.MMSoundManager.Current.MuteSfx();
            MoreMountains.Tools.MMSoundManager.Current.MuteUI();

            MaxSdk.SetMuted(true);
        }
    }

    #endregion
}
