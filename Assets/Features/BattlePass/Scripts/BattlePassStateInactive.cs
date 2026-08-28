using System.Collections;

namespace BattlePass
{
    public class BattlePassStateInactive : BattlePassState
    {
        public BattlePassStateInactive(BattlePassSystem battlePassSystem) : base(battlePassSystem)
        {
        }
        
        public override int StateId()
        {
            return (int)BattlePassMacroState.Inactive;
        }

        public override bool CanShowMainMenuBtn()
        {
            return false;
        }

        public override IEnumerator MainMenuStart()
        {
            if (_battlePassSystem.IsEventAvailable && _battlePassSystem.CanStartBattlePass)
            {
                _battlePassSystem.ChangeToInvitePending();
                yield return _battlePassSystem.MainMenuStart(false);
            }
        }
    }
}