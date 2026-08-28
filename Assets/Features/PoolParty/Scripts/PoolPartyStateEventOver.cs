using System.Collections;

namespace PoolParty
{
    public class PoolPartyStateEventOver : PoolPartyState
    {
        public PoolPartyStateEventOver(PoolPartySystem poolPartyEventSystem) : base(poolPartyEventSystem)
        {
            
        }

        #region Public Methods/Properties

        public override int StateId => (int)PoolPartyMacroState.EventOver;

        public override bool CanShowMainMenuIcon()
        {
            return true;
        }

        public override bool MainMenuButtonTimeExpire()
        {
            return true;
        }

        public override string GetDescription()
        {
            return "Pool Party is over!\nBetter luck next time!";
        }

        public override string GetRemainingTime()
        {
            return "Finished";
        }

        #endregion

        #region IEnumerators

        public override IEnumerator MainMenuEventBtn()
        {
            yield return ShowEventView(EventViewOpenReason.EventOver);
            yield break;
        }

        #endregion
        
    }
}