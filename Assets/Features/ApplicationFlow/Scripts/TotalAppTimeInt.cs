using System;
using UnityEngine;

using Mindstorm.Variables;

namespace ApplicationFlow
{
    [CreateAssetMenu(fileName = "TotalAppTimeInt", menuName = "ApplicationBase/UserState/TotalAppTimeInt")]
    public class TotalAppTimeInt : DBInt
    {
        [NonSerialized] private long _startTime = 0;

        private long NowTime => DateTimeOffset.Now.ToUnixTimeSeconds();
        
        public override int GetValue()
        {
            int baseValue = base.GetValue();
            if (_startTime != 0)
                baseValue += (int)(NowTime - _startTime);

            return baseValue;
        }

        public void SetStartTime()
        {
            _startTime = NowTime;
        }

        public void SaveTime()
        {
            if (_startTime != 0)
            {
                var elapsedTime = (int)(NowTime - _startTime);
                ApplyChange(elapsedTime);
                _startTime = 0;
            }
        }
    }
}