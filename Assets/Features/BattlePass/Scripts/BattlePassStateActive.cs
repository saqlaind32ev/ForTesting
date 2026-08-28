using System.Collections;

namespace BattlePass
{
    public class BattlePassStateActive : BattlePassState
    {
        public BattlePassStateActive(BattlePassSystem battlePassSystem) : base(battlePassSystem)
        {
        }

        public override IEnumerator MainMenuEventBtn()
        {
            yield return ShowMainView();
        }

        public override void LevelFailStart()
        {
        }

        public override void LevelFail()
        {
        }

        public override void LevelRevive()
        {
        }

        public override bool CanShowMainMenuBtn()
        {
            return !_battlePassSystem.GetTheme().IsNull;
        }

        public override void LevelComplete()
        {
            _battlePassSystem.IncrementStreak();
        }

        public override IEnumerator AutoOpenView(bool isLevelComplete)
        {
            if (CheckExpired())
            {
                yield return _battlePassSystem.ClaimAllRewards();
            }
            if (_battlePassSystem.CurrentState != this)
            {
                yield return _battlePassSystem.CurrentState.AutoOpenView(isLevelComplete);
            }
        }
        
        bool CheckExpired()
        {
            if (!_battlePassSystem.IsEventAvailable)
            {
                _battlePassSystem.ChangeToInActive();
                return true;
            }
            
            if (HasStateExpired())
            {
                return true;
            }

            return false;
        }

        public override void RewardsClaimed()
        {
            if (_battlePassSystem.IsEventAvailable)
                _battlePassSystem.ChangeToInActive();
        }
    }
}