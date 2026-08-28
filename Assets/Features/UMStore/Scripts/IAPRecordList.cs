using System;
using System.Collections.Generic;

namespace Mindstorm.Store
{
    [Serializable]
    public class IAPRecordList
    {
        public int LastIAPTime = 0;
        public List<IAPRecord> Records = new List<IAPRecord>();
    }
}