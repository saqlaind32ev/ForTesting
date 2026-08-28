using System;
using Features.ServerTime;
using Sirenix.OdinInspector;
using UnityEngine;

using Mindstorm.Variables;

namespace Lives
{
    //[CreateAssetMenu(fileName = "LifeSystem", menuName = "Life/Life System")]
    public class LifeSystem : ScriptableObject
    {
        [Header("Objects")]
        [SerializeField] private InfiniteLivesBooster InfiniteLivesBooster;
        [SerializeField] private LivesRefillConfig LivesRefillConfig;

        [Header("Variables")] 
        [SerializeField] private DBInt Level;
        [SerializeField] private DBInt LivesRefillTime;
        [SerializeField] private DBBool UsedFreeLivesRefill;
        [SerializeField] private DBBool ExtraLivesBoosterActive;

        public int MaxLivesCount => ExtraLivesBoosterActive.GetValue() ? 8 : 5;

        public bool IsFreeLivesRefillAvailable => !UsedFreeLivesRefill && LivesRefillConfig.CanGiveFirstFreeRefill;
        public bool IsFull => CurrentTime >= LivesRefillTime;
        public bool HasLife => GetLivesCount() > 0;
        public bool IsInfiniteLivesBoosterActive => InfiniteLivesBooster.IsBoosterActive;
        public bool CanShowRv => Level.GetValue() >= LivesRefillConfig.MinimumRvLevel;
        public int RefillPrice => LivesRefillConfig.RefillLivesPrice;
        private int CurrentTime => GlobalTime.NowEpoch;
        public int RvRefillAmount => LivesRefillConfig.RVRefillAmount;
        private int TimeForOneLife => LivesRefillConfig.TimeForOneLife;

        [Button]
        public int GetLivesCount()
        {
            if (LivesRefillTime == 0 || LivesRefillTime < CurrentTime)
            {
                return MaxLivesCount;
            }

            var livesSpent = Mathf.CeilToInt((LivesRefillTime - CurrentTime) / (float)TimeForOneLife);
            return MaxLivesCount - livesSpent;
        }

        public int GetRemainingTime()
        {
            if (IsInfiniteLivesBoosterActive)
            {
                int diff = InfiniteLivesBooster.GetBoosterExpireTime - CurrentTime;
                return diff;
            }

            int livesCount = GetLivesCount();
            var remainingLivesTime = (MaxLivesCount - livesCount - 1) * TimeForOneLife;
            var remainingTime = (LivesRefillTime - remainingLivesTime) - CurrentTime;
            if (LivesRefillTime > CurrentTime + (MaxLivesCount * TimeForOneLife))
            {
                LivesRefillTime.SetValue(CurrentTime + (MaxLivesCount * TimeForOneLife));
            }

            return remainingTime;
        }

        [Button]
        public int GetTotalLivesRefillTime()
        {
            int timeTillLivesFull = Int32.MaxValue;

            if (LivesRefillTime != 0 && LivesRefillTime > CurrentTime)
            {
                timeTillLivesFull = LivesRefillTime - CurrentTime;
            }

            return timeTillLivesFull;
        }
        
        [Button]
        public void SpendLife()
        {
            if (IsInfiniteLivesBoosterActive)
            {
                return;
            }

            int livesCount = GetLivesCount();
            
            if (IsFull)
            {
                LivesRefillTime.SetValue(CurrentTime+ TimeForOneLife);
            }
            else if (livesCount > 0)
            {
                LivesRefillTime.ApplyChange(TimeForOneLife);
            }
            
            // EconomyAnimationEvents.PlayLivesCounterLoseAnimation();
        }

        [Button]
        public void RefillLives()
        {
            LivesRefillTime.SetValue(0);
        }
        
        [Button]
        public void BuyExtraLivesBooster()
        {
            ExtraLivesBoosterActive.SetValue(true);
            RefillLives();
        }

        [Button]
        public void ResetExtraLivesBooster()
        {
            ExtraLivesBoosterActive.SetValue(false);
        }

        [Button]
        public void BuyInfiniteLivesBooster(int expirationTime)
        {
            RefillLives();
            InfiniteLivesBooster.GiveBooster(expirationTime);
        }

        [Button]
        public void AddLife()
        {
            AddLives(1);
        }

        public void AddLives(int count)
        {
            if (GetLivesCount() + count <= MaxLivesCount)
                LivesRefillTime.ApplyChange(-TimeForOneLife * count);
        }

        public void AddRvLives()
        {
            AddLives(LivesRefillConfig.RVRefillAmount);
        }

        public void ResetInfiniteLives()
        {
            InfiniteLivesBooster.SetBoosterTime(0);
        }

        public void UseFreeLivesRefill()
        {
            UsedFreeLivesRefill.SetValue(true);
            RefillLives();
        }

        #region Debugger Functions

        public void DebuggerSpendLife()
        {
            SpendLife();
        }

        public void DebuggerAddLife()
        {
            AddLife();
        }
        
        public void DebuggerActivateInfiniteLivesBooster()
        {
            BuyInfiniteLivesBooster(300);
        }
        
        public void DebuggerDeactivateInfiniteLivesBooster()
        {
            ResetInfiniteLives();
        }

        #endregion
    }
}