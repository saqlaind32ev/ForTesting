using System;
using BattlePass;
using DailyReward;
using Mindstorm.ServerTime;
using UnityEngine;

using SRDebugger;
using Mindstorm.Variables;
using Mindstorm.Analytics;
using Gameplay;
using Lives;

using Mindstorm.CustomExtensions;
using PiggyBank;
using PoolParty;
using StarterPack;
using UM.Ads;
using Utilities;

namespace Debugger
{
    [CreateAssetMenu(fileName = "DebuggerOptions", menuName = "Debugging/Debugger Options")]
    public class DebuggerOptions : ScriptableObject
    {
        private static readonly string DEFAULT_CATEGORY = "0Default";
        private static readonly string ADS_CATEGORY = "ADS";
        private static readonly string ANALYTICS_CATEGORY = "Analytics";
        private static readonly string SERVER_TIME_CATEGORY = "ServerTime";
        private static readonly string CATALOG = "Catalog";
        private static readonly string PIGGY_BANK = "PiggyBank";
        private static readonly string LIFE_SYSTEM = "LifeSystem";
        private static readonly string STARTER_PACK = "StarterPack";
        private static readonly string BOOSTERS = "Boosters";
        private static readonly string BATTLE_PASS_CATEGORY = "BattlePass";
        private static readonly string POOL_PARTY_CATEGORY = "PoolParty";
        private static readonly string GAMEPLAY_CATEGORY = "Gameplay";

        [Header("Objects")]
        [SerializeField] private InterstitialAd InterstitialAd;
        [SerializeField] private RewardedAd RewardedAd;
        [SerializeField] private BannerAd BannerAd;
        [SerializeField] private ServerTimeSystem ServerTimeSystem;
        [SerializeField] private DailyRewardSystem DailyRewardSystem;
        [SerializeField] private LifeSystem LifeSystem;
        [SerializeField] private StarterPackSystem StarterPackSystem;
        [SerializeField] private BattlePassSystem BattlePassSystem;
        [SerializeField] private PoolPartySystem PoolPartySystem;
        

        [Header("Variables")]
        [SerializeField] private Bool SkipAds;
        [SerializeField] private DBBool RemoveAds;
        [SerializeField] private Bool CanShowEventLogs;
        [SerializeField] private DBInt GameLevel;
        [SerializeField] private DBInt Coins;
        [SerializeField] private Bool EnableTestCatalog;
        [SerializeField] private CatalogDebuggerOptions CatalogDebuggerOptions;
        [SerializeField] private PiggyBankCoin PiggyBankCoins;

        [NonSerialized] private bool _isInitialized;

        public void Initialize()
        {
            if (_isInitialized) return;

            _isInitialized = true;

            
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("DeleteLocalUserState", DeleteLocalUserState, DEFAULT_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ShowMaxDebugger", ShowMaxDebugger, ADS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ShowBanner", ShowBanner, ADS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ShowRv", ShowRewarded, ADS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ShowInter", ShowInter, ADS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("CompleteLevel", LevelComplete, DEFAULT_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("FailLevel", LevelFail, DEFAULT_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("FirebaseTokenCopy", CopyFirebaseToken, DEFAULT_CATEGORY));
            
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("Spend Life", LifeSystem.DebuggerSpendLife, LIFE_SYSTEM));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("Add Life", LifeSystem.DebuggerAddLife, LIFE_SYSTEM));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("Enable Infinite Lives for 5 mins", LifeSystem.DebuggerActivateInfiniteLivesBooster, LIFE_SYSTEM));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("Disable Infinite Lives", LifeSystem.DebuggerDeactivateInfiniteLivesBooster, LIFE_SYSTEM));
            
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("Add 1 Day for Starter Pack", StarterPackSystem.Add1DayForStarterPack, STARTER_PACK));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("Spend 1 Day for Starter Pack", StarterPackSystem.Spend1DayForStarterPack, STARTER_PACK));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("Reset Starter Pack", StarterPackSystem.ResetStarterPack, STARTER_PACK));
            
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("BattlePassExpireState", BattlePassSystem.DebugExpireState, BATTLE_PASS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("BattlePassLevelComplete", BattlePassSystem.DebugLevelComplete, BATTLE_PASS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("BattlePassCompleteAllStages", BattlePassSystem.DebugCompleteStages, BATTLE_PASS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("BattlePassBuyGoldPass", BattlePassSystem.DebugBuyGoldPass, BATTLE_PASS_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("BattlePassCompleteCurrentBonusBank", BattlePassSystem.DebugCompleteBonusBankIteration, BATTLE_PASS_CATEGORY));
            
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("DebugExpireState", PoolPartySystem.DebugExpireState, POOL_PARTY_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("DebugLevelComplete", PoolPartySystem.DebugLevelComplete, POOL_PARTY_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("DebugEventComplete", PoolPartySystem.DebugEventComplete, POOL_PARTY_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("DebugChangeToInActiveState", PoolPartySystem.DebugChangeToInActiveState, POOL_PARTY_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("DebugChangeToInvitePendingState", PoolPartySystem.DebugChangeToInvitePendingState, POOL_PARTY_CATEGORY));
            
            CreateDBBoolOption("SkipAds", SkipAds, ADS_CATEGORY);
            CreateDBBoolOption("RemoveAds", RemoveAds, ADS_CATEGORY);
            CreateDBBoolOption("CanShowEventLogs", CanShowEventLogs, ANALYTICS_CATEGORY, MALogging);
            CreateDBIntOption("Level", GameLevel, category: DEFAULT_CATEGORY);
            CreateBoolOption("ServerTimeEnable", ServerTimeSystem.ServerTimeEnabled, SERVER_TIME_CATEGORY,
                UpdateDebugServerTimeDisabledValue);
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ServerTimeAddTempered1Day", ServerTimeSystem.AddTempered1Day, SERVER_TIME_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ServerTimeAddTempered1Hour", ServerTimeSystem.AddTempered1Hour, SERVER_TIME_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ServerTimeAddTempered5Minutes", ServerTimeSystem.AddTempered5Minutes, SERVER_TIME_CATEGORY));
            SRDebug.Instance.AddOption(OptionDefinition.FromMethod("ServerTimeResetOffset", ServerTimeSystem.ResetTemperedOffset, SERVER_TIME_CATEGORY));
            CreateIntOption("Coins", Coins, DEFAULT_CATEGORY, UpdateCoins);
            CreateDBBoolOption("EnableTestCatalog", EnableTestCatalog, CATALOG);
            CreateCatalogOption();
            CreateDBIntOption("Piggy Bank", PiggyBankCoins, PIGGY_BANK);
        }

        #region Max

        private void ShowMaxDebugger()
        {
            MaxSdk.ShowMediationDebugger();
        }

        #endregion
        
        #region Options Methods

        private void CreateDBIntOption(string optionName, Int property, string category = null,
            Action onValueChanged = null)
        {
            if (category == null)
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property.GetValue(),
                    (newValue) =>
                    {
                        property.SetValue(newValue);
                        onValueChanged?.Invoke();
                    },
                    DEFAULT_CATEGORY
                );
                SRDebug.Instance.AddOption(option);
            }
            else
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property.GetValue(),
                    (newValue) =>
                    {
                        property.SetValue(newValue);
                        onValueChanged?.Invoke();
                    }, category
                );
                SRDebug.Instance.AddOption(option);
            }
        }

        private void CreateDBBoolOption(string optionName, Bool property, string category = null,
            Action onValueChanged = null)
        {
            if (category == null)
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property.GetValue(),
                    (newValue) =>
                    {
                        property.SetValue(newValue);
                        onValueChanged?.Invoke();
                    },
                    DEFAULT_CATEGORY
                );
                SRDebug.Instance.AddOption(option);
            }
            else
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property.GetValue(),
                    (newValue) =>
                    {
                        property.SetValue(newValue);
                        onValueChanged?.Invoke();
                    }, category
                );
                SRDebug.Instance.AddOption(option);
            }
        }

        private void CreateDBFloatOption(string optionName, Float property, string category = null,
            Action onValueChanged = null)
        {
            if (category == null)
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property.GetValue(),
                    (newValue) =>
                    {
                        property.SetValue(newValue);
                        onValueChanged?.Invoke();
                    }, DEFAULT_CATEGORY
                );
                SRDebug.Instance.AddOption(option);
            }
            else
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property.GetValue(),
                    (newValue) =>
                    {
                        property.SetValue(newValue);
                        onValueChanged?.Invoke();
                    }, category
                );
                SRDebug.Instance.AddOption(option);
            }
        }

        private void CreateBoolOption(string optionName, bool property, string category = null,
            Action<bool> onValueChanged = null)
        {
            if (category == null)
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property,
                    (newValue) =>
                    {
                        property = newValue;
                        onValueChanged?.Invoke(newValue);
                    },
                    DEFAULT_CATEGORY
                );
                SRDebug.Instance.AddOption(option);
            }
            else
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property,
                    (newValue) =>
                    {
                        property = newValue;
                        onValueChanged?.Invoke(newValue);
                    }, category
                );
                SRDebug.Instance.AddOption(option);
            }
        }
        
        private void CreateFloatOption(string optionName, float property, string category = null,
            Action<float> onValueChanged = null)
        {
            if (category == null)
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property,
                    (newValue) =>
                    {
                        property = newValue;
                        onValueChanged?.Invoke(newValue);
                    }, DEFAULT_CATEGORY
                );
                SRDebug.Instance.AddOption(option);
            }
            else
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property,
                    (newValue) =>
                    {
                        property = newValue;
                        onValueChanged?.Invoke(newValue);
                    }, category
                );
                SRDebug.Instance.AddOption(option);
            }
        }

        private void CreateIntOption(string optionName, int property, string category = null,
            Action<int> onValueChanged = null)
        {
            if (category == null)
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property,
                    (newValue) =>
                    {
                        property = newValue;
                        onValueChanged?.Invoke(newValue);
                    },
                    DEFAULT_CATEGORY
                );
                SRDebug.Instance.AddOption(option);
            }
            else
            {
                var option = OptionDefinition.Create(
                    optionName,
                    () => property,
                    (newValue) =>
                    {
                        property = newValue;
                        onValueChanged?.Invoke(newValue);
                    }, category
                );
                SRDebug.Instance.AddOption(option);
            }
        }
        #endregion
        
        #region Levels

        public void LevelComplete()
        {
            var gameLoop = FindObjectOfType<GameLoop>();
            if (gameLoop != null)
            {
                gameLoop.Complete();
            }
        }

        public void LevelFail()
        {
            var gameLoop = FindObjectOfType<GameLoop>();
            if (gameLoop != null)
            {
                gameLoop.Fail();
            }
        }

        public void LevelRestart()
        {
            var gameLoop = FindObjectOfType<GameLoop>();
            if (gameLoop != null)
            {
                gameLoop.Restart();
            }
        }

        public void UpdateCoins(int coins)
        {
            Coins.SetValue(coins);
        }

        #endregion

        #region Inter

        private void ShowInter()
        {
            InterstitialAd.Show("debugger_button", null);
        }

        #endregion

        #region Rewarded

        private void ShowRewarded()
        {
            RewardedAd.Show("debugger_button", null);
        }

        #endregion

        #region Banner

        private void ShowBanner()
        {
            BannerAd.Show("debugger_button");
        }

        #endregion

        #region MA

        private void MALogging()
        {
            if (CanShowEventLogs)
            {
                MA.EnableLogging();
            }
        }

        #endregion

        #region Server Time

        private void UpdateDebugServerTimeDisabledValue(bool value)
        {
            ServerTimeSystem.ServerTimeEnabled = value;
        }

        private void UpdateDebugServerTimeEnabledValue(bool value)
        {
            ServerTimeSystem.ServerTimeEnabled = value;
        }

        #endregion
        
        #region User State

        private void DeleteLocalUserState()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
        }
        
        #endregion

        #region Catalog

        private OptionDefinition _catalogOption;
        private void CreateCatalogOption()
        {
            _catalogOption = OptionDefinition.Create(
                "Dev Catalog",
                () => CatalogDebuggerOptions.DevCatalogName.GetValue(),
                category: CATALOG
            );
            SRDebug.Instance.AddOption(_catalogOption);

            var option = OptionDefinition.Create(
                "CatalogId",
                () => CatalogDebuggerOptions.ActiveCatalogId,
                (newValue) => {
                    
                    CatalogDebuggerOptions.ActiveCatalogId = newValue;
                    _catalogOption.Property.NotifyValueChanged(); 
                },
                CATALOG
            );
            SRDebug.Instance.AddOption(option);
        }
        
        private void CopyFirebaseToken()
        {
            string deviceId;
            Firebase.Installations.FirebaseInstallations.DefaultInstance.GetTokenAsync(forceRefresh: true).ContinueWith(
                task => {
                    if (!(task.IsCanceled || task.IsFaulted) && task.IsCompleted)
                    {
                        deviceId = task.Result;
                        Debug.Log(System.String.Format("[INFO][Firebase] Firebase token {0}", deviceId));
                        deviceId.CopyToClipboard();
                    }
                });
        }

        
        #endregion
       
    }
}