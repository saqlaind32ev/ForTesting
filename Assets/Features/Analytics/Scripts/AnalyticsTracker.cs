using System;
using Mindstorm.Analytics;
using Mindstorm.Variables;
using UnityEngine;
using Catalog;
using Economy;
using Gameplay;


namespace Analytics
{
    [CreateAssetMenu(fileName = "AnalyticsTracker", menuName = "Analytics/Analytics Tracker")]
    public class AnalyticsTracker : ScriptableObject
    {
        [SerializeField] private DBInt Level;
        [SerializeField] private DBInt LevelAttempts;
        [SerializeField] private DBInt LifetimeMoves;
        [SerializeField] private DBInt LifetimeDeadMoves;
        [SerializeField] private DBInt CurrentMovesCount;
        [SerializeField] private DBInt DeadMovesCount;
        [SerializeField] private DBInt LevelStartTime;
        [SerializeField] private DBInt PlayOnsUsed;
        [SerializeField] private DBInt ExtraSlotsUsed;
        [SerializeField] private Coin Coins;
        [SerializeField] private DBFloat CurrentLevelTotalIAPRevenue;
        
        [Header("Objects")]
        [SerializeField] private CatalogSystem CatalogSystem;
        
        #region Public Methods/Properties

        public int LevelStartTimeEpoch => LevelStartTime.GetValue();
        public int CurrentMoves => CurrentMovesCount.GetValue();
        public int DeadMoves => DeadMovesCount.GetValue();
        public int LevelAttemptsCount => LevelAttempts.GetValue();
        public int CurrentLevel => Level.GetValue();
        public int LifetimeDeadMovesCount => LifetimeDeadMoves;
        public int LifetimeMovesCount => LifetimeMoves;
        public int NumExtraSlotsUsed => ExtraSlotsUsed.GetValue();
        public int NumPlayOnsUsed => PlayOnsUsed.GetValue();
        public int TimeSpendInLevel => (int)(DateTimeOffset.Now.ToUnixTimeSeconds() - LevelStartTimeEpoch);
        public LevelConfig CurrentLevelConfig => CatalogSystem.GetCurrentCatalog().GetCurrentLevelConfig();
        public string CurrentLevelId => CurrentLevelConfig.name;
        public DifficultyLevel CurrentLevelDifficultyType => CurrentLevelConfig.DifficultyLevel;
        public int CoinBalance => Coins.GetValue();
        
        public void NewLevelStarted()
        {
            LevelStartTime.SetValue((int)DateTimeOffset.Now.ToUnixTimeSeconds());
            LevelAttempts.ApplyChange(1);
            CurrentMovesCount.SetValue(0);
            PlayOnsUsed.SetValue(0);
            ExtraSlotsUsed.SetValue(0);
            CurrentLevelTotalIAPRevenue.SetValue(0);
        }

        public void LevelComplete()
        {
            
        }

        public void PostLevelComplete()
        {
            PlayOnsUsed.SetValue(0);
            ExtraSlotsUsed.SetValue(0);
            LevelAttempts.SetValue(0);
        }

        public void LevelFailed()
        {
            
        }

        public void LevelAbandoned()
        {
           
        }

        public void LevelRevived()
        {
            PlayOnsUsed.ApplyChange(1);
        }
        
        public void MovePerformed()
        {
            CurrentMovesCount.ApplyChange(1);
            LifetimeMoves.ApplyChange(1);
        }

        public void ExtraSlotUsed()
        {
            ExtraSlotsUsed.ApplyChange(1);
        }
        
        public ProgressionType GetProgressionType()
        {
            var progressionType = ProgressionType.level;
            return progressionType;
        }
        #endregion
        
        #region Ads
        
        public void RecordAdImpression(AdType adType)
        {
            
        }
        
        #endregion
    }
}