using System.Collections;
using UnityEngine;

namespace PoolParty
{
    public class PoolPartyStateInvitePending : PoolPartyState
    {
        public PoolPartyStateInvitePending(PoolPartySystem poolPartySystem) : base(poolPartySystem)
        {

        }

        #region Public Methods/Properties

        public override int StateId => (int)PoolPartyMacroState.InvitePending;

        public override bool CanShowMainMenuIcon()
        {
            return true;
        }

        public override bool MainMenuButtonTimeExpire()
        {
            if (HasStateExpired())
            {
                _poolPartySystem.ChangeToInActive();
                
                return true;
            }
            
            return false;
        }

        public override void LevelComplete()
        {
            var userData = _poolPartySystem.UserData;
            if (userData.InviteViewShown)
            {
                userData.LevelsToAccept++;
                _poolPartySystem.SaveUserData(userData);
            }
        }

        public override string GetDescription()
        {
            return
                $"Pool Party has started!\nBeat {_poolPartySystem.MaxLevelsToComplete} levels to complete the challenge!";
        }

        #endregion

        #region IEnumerators

        public override IEnumerator MainMenuEventBtn()
        {
            yield return ShowInviteView();
            yield break;
        }

        public override IEnumerator MainMenuStart(bool isLevelComplete)
        {
            if (!_poolPartySystem.IsEventAvailable)
            {
                _poolPartySystem.ChangeToInActive();
                yield break;
            }
        }

        public override IEnumerator AutoOpenView(bool isLevelComplete)
        {
            if (!_poolPartySystem.IsEventAvailable)
            {
                _poolPartySystem.ChangeToInActive();
                yield break;
            }
            
            if (_poolPartySystem.CanAutoOpenView && !_poolPartySystem.UserData.InviteViewShown)
            {
                yield return ShowInviteView();
            }
        }

        #endregion
    }
}