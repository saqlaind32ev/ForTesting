namespace PoolParty
{
    public class PoolPartyStateInactive : PoolPartyState
    {
        public PoolPartyStateInactive(PoolPartySystem poolPartySystem) : base(poolPartySystem)
        {

        }

        #region Public Methods/Properties

        public override int StateId => (int)PoolPartyMacroState.Inactive;

        public override void MainMenuInit()
        {
            if (!_poolPartySystem.IsEventAvailable || !HasStateExpired()) return;
            
            _poolPartySystem.ChangeToInvitePending();
        }

        public override void LevelComplete()
        {
            if (!_poolPartySystem.IsEventAvailable || !HasStateExpired()) return;
            
            _poolPartySystem.ChangeToInvitePending();
        }

        public override bool MainMenuButtonTimeExpire()
        {
            return true;
        }

        public override string GetDescription()
        {
            return "Event is not available right now!";
        }

        public override string GetRemainingTime()
        {
            return "Inactive";
        }

        #endregion
    }
}