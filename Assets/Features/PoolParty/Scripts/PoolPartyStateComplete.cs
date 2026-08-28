using System.Collections;

namespace PoolParty
{
    public class PoolPartyStateComplete : PoolPartyState
    {
        public PoolPartyStateComplete(PoolPartySystem poolPartySystem) : base(poolPartySystem)
        {

        }

        #region Public Methods/Properties

        public override int StateId => (int)PoolPartyMacroState.Complete;

        public override bool CanShowMainMenuIcon()
        {
            return true;
        }

        public override bool MainMenuButtonTimeExpire()
        {
            return true;
        }

        public override void MainMenuInit()
        {
            if (_poolPartySystem.HasPendingRewards) return;
            
            _poolPartySystem.ChangeToInActive();
        }

        public override string GetDescription()
        {
            return "Congratulations! You completed the challenge!";
        }

        public override string GetRemainingTime()
        {
            return "Finished";
        }

        #endregion

        #region IEnumerators

        public override IEnumerator MainMenuEventBtn()
        {
            if (_poolPartySystem.IsCurrentStreakGreaterThanLastSeenStreak)
            {
                yield return ShowEventView(EventViewOpenReason.LevelComplete);
            }
            else
            {
                yield return ShowEventView(EventViewOpenReason.EventCompleted);
            }

            var userData = _poolPartySystem.UserData;
            userData.FinishViewShown = true;
            _poolPartySystem.SaveUserData(userData);

            yield break;
        }

        public override IEnumerator MainMenuStart(bool isLevelComplete)
        {
            if (_poolPartySystem.CanAutoOpenView && !_poolPartySystem.UserData.FinishViewShown)
            {
                yield return MainMenuEventBtn();
            }

            yield break;
        }

        #endregion
    }
}