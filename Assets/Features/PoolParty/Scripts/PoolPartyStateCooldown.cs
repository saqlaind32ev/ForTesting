using System.Collections;

namespace PoolParty
{
    public class PoolPartyStateCooldown : PoolPartyState
    {
        public PoolPartyStateCooldown(PoolPartySystem poolPartyEventSystem) : base(poolPartyEventSystem)
        {

        }

        #region Public Methods/Properties

        public override int StateId => (int)PoolPartyMacroState.Cooldown;

        public override int Duration => _poolPartySystem.CoolDownDuration;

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
            return "You failed the challenge.\nWait for the next Pool Party to start!";
        }

        #endregion

        #region Protected Methods/Properties

        protected override bool HasStateExpired()
        {
            if (!_poolPartySystem.IsEventAvailable)
            {
                _poolPartySystem.ChangeToInActive();
                
                return true;
            }

            if (!_poolPartySystem.HasStateTimeExpired) return false;
            
            _poolPartySystem.ChangeToInvitePending();
            return true;
        }

        #endregion

        #region IEnumerators

        public override IEnumerator MainMenuEventBtn()
        {
            ShowCooldownView();
            yield break;
        }

        public override IEnumerator MainMenuStart(bool isLevelComplete)
        {
            HasStateExpired();
            yield break;
        }

        #endregion
    }
}