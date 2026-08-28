using System.Collections;
using UnityEngine;
using MainMenu;
using DailyReward;
using MainMenu;
using PiggyBank;
using BattlePass;
using PoolParty;
using Profile;
using StarterPack;

namespace LiveOps
{
    //[CreateAssetMenu(fileName = "LiveOpsSystem", menuName = "Live Ops/LiveOpsSystem")]
    public class LiveOpsSystem : ScriptableObject
    {
        [Header("Live Ops Systems")]
        [SerializeField] private DailyRewardSystem DailyRewardSystem;
        [SerializeField] private PiggyBankSystem PiggyBankSystem;
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private StarterPackSystem StarterPackSystem;
        [SerializeField] private FspSystem FspSystem;
        [SerializeField] private PoolPartySystem PoolPartySystem;
        [SerializeField] private UserProfile UserProfile;

        #region Properties

        public bool CanShowStarterPack => StarterPackSystem.IsAvailable;
        public int GetStarterPackDuration => StarterPackSystem.RemainingTime;
        public bool CanShowPiggyBank => PiggyBankSystem.CanShowPiggyButton;

        #endregion
        
        public void Init()
        {
            DailyRewardSystem.Init();
            PiggyBankSystem.Init();
            BattlePassSystem.MainMenuInit(false);
            PoolPartySystem.MainMenuInit();
        }

        public void MainMenuExit()
        {
            BattlePassSystem.MainMenuExit();
        }

        public void RegisterListeners(IMainMenuView mainMenuListener)
        {
            BattlePassSystem.MainMenuListener = mainMenuListener;
            PoolPartySystem.MainMenuListener = mainMenuListener;
        }

        public IEnumerator AutoOpenViews(bool isLevelComplete)
        {
            StarterPackSystem.Init();
            FspSystem.CheckForFspPopups();

            yield break;
        }

        public void SplashStateInit()
        {
            UserProfile.Init();
            StarterPackSystem.Init();
            BattlePassSystem.SplashStateInit();
            PoolPartySystem.Init();
        }

        public void PreLevelComplete()
        {
            
        }

        public void PostLevelComplete()
        {
            BattlePassSystem.LevelComplete();
            PiggyBankSystem.LevelComplete(CanShowPiggyBank);
            PoolPartySystem.LevelComplete();
        }

        public void LevelFail()
        {
            BattlePassSystem.LevelFail();
            PiggyBankSystem.LevelFail();
            PoolPartySystem.LevelFail();
        }

        public void LevelAbandon()
        {
            PiggyBankSystem.LevelAbandon();
        }

        #region Coroutines

        public IEnumerator MainMenuStart(bool isLevelComplete, IMainMenuView listener)
        {
            yield return FspSystem.MainMenuStart(listener);
            yield return BattlePassSystem.MainMenuStart(isLevelComplete);
            yield return BattlePassSystem.AutoOpenView(isLevelComplete);
            yield return PoolPartySystem.MainMenuStart(isLevelComplete);
            yield return PoolPartySystem.AutoOpenView(isLevelComplete);
        }

        #endregion
    }
    
    public enum LiveOpsSystemType
    {
        PiggyBank,
        StarterPack,
        RemoveAds,
    }
}
