using System.Collections;

namespace PoolParty
{
    public class PoolPartyStateFail : PoolPartyState
    {
        private bool _canRevive = true;
        
        public PoolPartyStateFail(PoolPartySystem poolPartySystem) : base(poolPartySystem)
        {

        }

        #region Public Methods/Properties

        public override int StateId => (int)PoolPartyMacroState.Fail;

        public override bool CanShowMainMenuIcon()
        {
            return true;
        }

        public override bool MainMenuButtonTimeExpire()
        {
            return true;
        }
        
        public override void LevelFailStart()
        {
            _canRevive = false;
        }

        public override void LevelRevive()
        {
            if (!_canRevive) return;
            
            var nextState = new PoolPartyStateActive(_poolPartySystem);
            _poolPartySystem.ChangeState(nextState);
        }

        public override string GetDescription()
        {
            return "You failed the challenge.\nBetter luck next time!";
        }

        public override string GetRemainingTime()
        {
            return "Finished";
        }

        #endregion

        #region IEnumerators

        public override IEnumerator MainMenuStart(bool isLevelComplete)
        {
            if (!_poolPartySystem.IsEventAvailable)
            {
                _poolPartySystem.ChangeToInActive();
                yield break;
            }

            if (_poolPartySystem.CanAutoOpenView && !_poolPartySystem.UserData.FailViewShown)
            {
                yield return MainMenuEventBtn();
            }

            yield break;
        }

        public override IEnumerator MainMenuEventBtn()
        {
            _poolPartySystem.UpdateLastSeenStreakCount();
            yield return ShowEventView(EventViewOpenReason.LevelFail);
            
            var userData = _poolPartySystem.UserData;
            userData.FailViewShown = true;
            _poolPartySystem.SaveUserData(userData);
            yield break;
        }

        #endregion
    }
}