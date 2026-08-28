using System.Collections;

namespace BattlePass
{
    public class BattlePassStateUpdateGame : BattlePassState
    {
        public BattlePassStateUpdateGame(BattlePassSystem battlePassSystem) : base(battlePassSystem)
        {
        }
        
        public override int StateId()
        {
            return (int)BattlePassMacroState.UpdateGame;
        }

        public override bool CanShowMainMenuBtn()
        {
            return false;
        }

        public override IEnumerator MainMenuEventBtn()
        {
            yield break;
        }

        public override IEnumerator MainMenuStart()
        {
            if (HasStateExpired())
            {
                _battlePassSystem.ChangeToInActive();
            }
            if (_battlePassSystem.IsEventAvailable && !_battlePassSystem.GetTheme().IsNull)
            {
                _battlePassSystem.GameUpdated();
                yield break;
            }
        }
    }
}