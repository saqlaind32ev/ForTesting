using System;
using System.Collections.Generic;

namespace PoolParty
{
    [Serializable]
    public class PoolPartyEntities
    {
        public List<PoolPartyEntityData> Entities;
    }
    
    [Serializable]
    public class PoolPartyEntityData
    {
        public int AvatarID;
        public int FrameID;
        public List<int> UnlockedFrameIds = new();

        public PoolPartyEntityData(int avatarID, int frameID)
        {
            AvatarID = avatarID;
            FrameID = frameID;
            UnlockedFrameIds = new List<int> { frameID };
        }
    }
}