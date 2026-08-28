namespace PoolParty
{
    public static class PoolPartyStateFactory
    {
        public static PoolPartyState LoadState(PoolPartySystem poolPartySystem)
        {
            return poolPartySystem.CurrentEventMacroState switch
            {
                PoolPartyMacroState.InvitePending => new PoolPartyStateInvitePending(poolPartySystem),
                PoolPartyMacroState.Active => new PoolPartyStateActive(poolPartySystem),
                PoolPartyMacroState.Complete => new PoolPartyStateComplete(poolPartySystem),
                PoolPartyMacroState.Fail => new PoolPartyStateFail(poolPartySystem),
                PoolPartyMacroState.Cooldown => new PoolPartyStateCooldown(poolPartySystem),
                PoolPartyMacroState.EventOver => new PoolPartyStateEventOver(poolPartySystem),
                _ => new PoolPartyStateInactive(poolPartySystem)
            };
        }
    }
}