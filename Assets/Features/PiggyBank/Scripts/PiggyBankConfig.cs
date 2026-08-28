using System;
using Mindstorm.RemoteConfig;
using UnityEngine;

using Mindstorm.Variables;

namespace PiggyBank
{
    // [CreateAssetMenu(fileName = "PiggyBankConfig", menuName = "PiggyBank/PiggyBankConfig")]
    public class PiggyBankConfig : FirebaseJsonRemoteConfig<PiggyBankInfo>
    {
        [Header("Objects")] 
        [SerializeField] private DBInt Level;

        #region Properties

        public int CoinsToAdd => Config.CoinsToAdd;
        public int MaxCoins => Config.MaxCoins;
        public int MinCoinsRequiredForFsp => Config.MinCoinRequiredForFSP;
        public int MaxFSPForSession => Config.MaxFSPForSession;
        public bool CanShowMMButton => Config.IsEnabled && Config.MinLevel <= Level.GetValue();

        private PiggyBankInfo Config
        {
            get
            {
                if (Data == null)
                {
                    Init();
                    if (Data == null) Data = new PiggyBankInfo();
                }

                return Data;
            }
        }

        #endregion
    }

    [Serializable]
    public class PiggyBankInfo : FirebaseJsonData
    {
        [Header("Values")]
        public int CoinsToAdd = 100;
        public int MaxCoins = 3500;
        public int MaxFSPForSession = 1;
        public int MinCoinRequiredForFSP = 900;
    }
}