using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;
using LiveOps;
using Sirenix.OdinInspector;

namespace BattlePass
{
    // [CreateAssetMenu(menuName = "Live Ops/Battle Pass/Battle Pass Remote Config", fileName = "BattlePassRemoteConfig")]
    public class BattlePassRemoteConfig : FirebaseJsonRemoteConfig<BattlePassRemoteData>
    {
        [SerializeField] private DBInt Level;

        #region Properties
        
        public bool IsFeatureEnabled => GetData().IsEnabled && GetData().FeatureEnabled;
        public int MinLevel => GetData().MinLevel;
        public bool HasLevel => (Level >= GetData().MinLevel) && (Level <= GetData().MaxLevel || GetData().MaxLevel <= 0);
        public int BonusBankRewardPerStep => GetData().BonusBankRewardPerStep;
        public int BonusBankMaxReward => GetData().BonusBankMaxReward;
        public int BonusBankKeysPerStep => GetData().BonusBankKeysPerStep;
        public List<BattlePassSystem.BattlePassCheckPoint> CheckPoints
        {
            get
            {
                var data = GetData();
                if (data.CheckPoints == null)
                {
                    return JsonDataForFirebase.CheckPoints;
                }
                return data.CheckPoints;
            }
        }
        
        #endregion
        
        #region Public Methods
        
        public void SetRewardsAtIndex(bool isFree, int index, List<LiveOpsRewardItem> rewards)
        {
            if(CheckPoints == null) return;
            if(index >= CheckPoints.Count) return;

            if (isFree)
            {
                CheckPoints[index].FreeRewardsList = rewards;
            }
            else
            {
                CheckPoints[index].PaidRewardsList = rewards;
            }
        }

        public void Reset()
        {
            _lastJsonUsed = null;
            Init();
        }
        
        #endregion
        
        #region Private Methods
        
        private BattlePassRemoteData GetData()
        {
            if (Data == null)
            {
                Init();
            }
            return Data;
        }
        
        #endregion
        
        #region Debug Methods

        [Button]
        private void DebugLogStats()
        {
            // Keys
            var totalKeys = CheckPoints.Sum(cp => cp.KeysCount);
            
            // Free rewards
            var freeTotals = CheckPoints
                .SelectMany(cp => cp.FreeRewardsList)
                .GroupBy(r => r.Type)
                .Select(g => new
                {
                    Type = g.Key,
                    TotalAmount = g.Sum(r => r.Amount)
                });

            // Paid rewards
            var paidTotals = CheckPoints
                .SelectMany(cp => cp.PaidRewardsList)
                .GroupBy(r => r.Type)
                .Select(g => new
                {
                    Type = g.Key,
                    TotalAmount = g.Sum(r => r.Amount)
                });

            Debug.Log($"=== Total Keys === : {totalKeys}");
            
            Debug.Log("=== Free Rewards Totals ===");
            foreach (var item in freeTotals)
            {
                Debug.Log($"{item.Type}: {item.TotalAmount}");
            }

            Debug.Log("\n=== Paid Rewards Totals ===");
            foreach (var item in paidTotals)
            {
                Debug.Log($"{item.Type}: {item.TotalAmount}");
            }
        }
        
        #endregion
    }

    [Serializable]
    public class BattlePassRemoteData : FirebaseJsonData
    {
        public bool FeatureEnabled;
        public int BonusBankRewardPerStep;
        public int BonusBankMaxReward;
        public int BonusBankKeysPerStep;
        
        public List<BattlePassSystem.BattlePassCheckPoint> CheckPoints;
    }
}