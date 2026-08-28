using System;
using Features.ServerTime;
using UnityEngine;

using Sirenix.OdinInspector;

using Mindstorm.Variables;
using Mindstorm.CustomExtensions;

namespace Lives
{
    //[CreateAssetMenu(fileName = "Infinite Life Booster", menuName = "Life/Infinite Life Booster")]
    public class InfiniteLivesBooster : ScriptableObject
    {
        [SerializeField] private DBInt BoosterExpireTime;
        [SerializeField] private DBInt BoosterStartTime;

        private int CurrentTime => GlobalTime.NowEpoch;

        public int GetBoosterExpireTime
        {
            get
            {
                BoosterStartTime.SetValue(CurrentTime);
                return BoosterExpireTime;
            }
        }

        public bool IsBoosterActive => CurrentTime >= BoosterStartTime && CurrentTime < BoosterExpireTime;
        
        [Button]
        public void GiveBooster(int time)
        {
            if (IsBoosterActive)
            {
                BoosterExpireTime.ApplyChange(time);
            }
            else
                SetBoosterTime(time);
        }

        public void SetBoosterTime(int time)
        {
            BoosterStartTime.SetValue(CurrentTime);
            BoosterExpireTime.SetValue(CurrentTime + time);
        }

        public void DisableBooster()
        {
            BoosterExpireTime.SetValue(0);
            
        }
    }
}