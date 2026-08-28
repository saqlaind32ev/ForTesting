using System.Collections;
using UnityEngine;

namespace PoolParty
{
    public class PoolPartyStateActive : PoolPartyState
    {
        public PoolPartyStateActive(PoolPartySystem PoolPartyEventSystem) : base(PoolPartyEventSystem)
        {

        }

        #region Public Methods/Properties

        public override int StateId => (int)PoolPartyMacroState.Active;

        public override int Duration => _poolPartySystem.ActiveEventDuration;

        public override void MainMenuInit()
        {
            HasStateExpired();
        }

        public override void LevelFailStart()
        {
            var nextState = new PoolPartyStateFail(_poolPartySystem);
            _poolPartySystem.ChangeState(nextState);
        }

        public override void LevelFail()
        {
            LevelFailStart();
        }

        public override void LevelComplete()
        {
            if (HasStateExpired()) return;
            
            _poolPartySystem.IncrementStreak();
            _poolPartySystem.UpdateUserCount(_poolPartySystem.CompletedLevels);
            
            if (!_poolPartySystem.IsStreakComplete) return;

            _poolPartySystem.EventCompleted();
        }

        public override bool CanShowMainMenuIcon()
        {
            return true;
        }

        public override bool MainMenuButtonTimeExpire()
        {
            return HasStateExpired();
        }

        public override string GetDescription()
        {
            if (_poolPartySystem.IsCurrentStreakGreaterThanLastSeenStreak)
            {
                return "Congratulations! You advanced to the next step!";
            }
            
            return _poolPartySystem.CompletedLevels == 0 
                ? $"Beat {_poolPartySystem.MaxLevelsToComplete} levels to complete the challenge!"
                : $"Beat {_poolPartySystem.RemainingLevels} more levels to complete the challenge!";
        }

        #endregion

        #region Protected Methods/Properties

        protected override bool HasStateExpired()
        {
            if (!_poolPartySystem.HasStateTimeExpired && _poolPartySystem.IsEventAvailable) return false;

            var nextState = new PoolPartyStateEventOver(_poolPartySystem);
            _poolPartySystem.ChangeState(nextState);

            return true;
        }

        #endregion

        #region IEnumerators

        public override IEnumerator MainMenuStart(bool isLevelComplete)
        {
            if (isLevelComplete && _poolPartySystem.CanAutoOpenView)
            {
                yield return MainMenuEventBtn();
            }

            yield break;
        }

        public override IEnumerator MainMenuEventBtn()
        {
            if (_poolPartySystem.IsCurrentStreakGreaterThanLastSeenStreak)
            {
                yield return ShowEventView(EventViewOpenReason.LevelComplete);
            }
            else
            {
                yield return ShowEventView(EventViewOpenReason.None);
            }

            yield return new WaitUntil(() => _poolPartySystem.MainMenuListener.CanOpenView());
        }

        #endregion

    }
}