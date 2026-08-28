using System;

namespace PoolParty
{
    [Serializable]
    public class PoolPartyUserData
    {
        public int LevelsToAccept = 0;
        public bool FailViewShown = false;
        public bool InviteViewShown = false;
        public bool FinishViewShown = false;
    }
}