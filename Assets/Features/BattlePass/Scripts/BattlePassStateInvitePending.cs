using System.Collections;
using Features.ServerTime;
using Utilities;

namespace BattlePass
{
    public class BattlePassStateInvitePending : BattlePassState
    {
        public BattlePassStateInvitePending(BattlePassSystem battlePassSystem) : base(battlePassSystem)
        {
        }

        public override int StateId()
        {
            return (int)BattlePassMacroState.InvitePending;
        }

        public override bool CanShowMainMenuBtn()
        {
            return true;
        }

        public override IEnumerator MainMenuStart()
        {
            CheckExpired();
            yield break;
        }

        public override IEnumerator AutoOpenView(bool isLevelComplete)
        {
            if (!GlobalTime.IsAvailable || _battlePassSystem.StateIndex != StateId()) yield break;

            yield return ShowInviteView();
        }

        public override IEnumerator InviteAccepted()
        {
            yield return _battlePassSystem.StartEvent();
        }

        void CheckExpired()
        {
            if (HasStateExpired() || !_battlePassSystem.IsEventAvailable)
            {
                _battlePassSystem.ChangeToInActive();
            }
        }
    }
}