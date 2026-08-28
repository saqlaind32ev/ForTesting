using System;
using System.Collections;

using Core.Utils;
using UnityEngine;

namespace PoolParty
{
    #region Enums

    public enum PoolPartyMacroState
    {
        Inactive,
        InvitePending,
        Active,
        Complete,
        Fail,
        Cooldown,
        EventOver
    }

    internal enum EventViewOpenReason
    {
        None,
        InviteAccepted,
        LevelComplete,
        LevelFail,
        EventCompleted,
        EventOver
    }

    #endregion

    public class PoolPartyState
    {
        protected PoolPartySystem _poolPartySystem;

        protected PoolPartyState(PoolPartySystem poolPartySystem)
        {
            _poolPartySystem = poolPartySystem;
        }

        #region Public Methods/Properties

        public virtual int StateId => (int)PoolPartyMacroState.Inactive;

        public virtual int Duration => 0;

        public virtual void MainMenuInit()
        {

        }

        public virtual void LevelFailStart()
        {

        }

        public virtual void LevelFail()
        {
            
        }

        public virtual void LevelRevive()
        {

        }

        public virtual void LevelComplete()
        {

        }

        public virtual bool CanShowMainMenuIcon()
        {
            return false;
        }

        public virtual bool MainMenuButtonTimeExpire()
        {
            return false;
        }

        public virtual string GetDescription()
        {
            return "";
        }

        public virtual string GetRemainingTime()
        {
            int remainingTime = _poolPartySystem.EndTime - _poolPartySystem.CurrentTimeEpoch;

            return remainingTime >= 0 ? CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime) : "Finished";
        }
        
        #endregion

        #region Protected Methods/Properties

        protected virtual bool HasStateExpired()
        {
            return _poolPartySystem.HasStateTimeExpired;
        }

        #endregion

        #region Private Methods/Properties

        private IEnumerator OpenEventView(Action viewCloseCallback, EventViewOpenReason reason)
        {
            if (_poolPartySystem == null || _poolPartySystem.MainMenuListener == null)
                yield break;
            
            int oldUsers = _poolPartySystem.UserCount;

            switch (reason)
            {
                case EventViewOpenReason.LevelFail:
                    _poolPartySystem.UpdateUserCount(_poolPartySystem.CompletedLevels + 1);
                    break;
            }

            int newUsers = _poolPartySystem.UserCount;

            var listener = _poolPartySystem.MainMenuListener;

            if (listener.CanOpenView())
            {
                var view = PoolPartyView.Create(listener, viewCloseCallback, (int)reason, oldUsers, newUsers);
                yield return new WaitUntil(() => view == null);
            }
        }

        #endregion

        #region Internal Methods

        internal IEnumerator ShowMatchMakingView(Action viewCloseCallback)
        {
            var listener = _poolPartySystem.MainMenuListener;

            var view = PoolPartyMatchMakingView.Create(listener, viewCloseCallback);
            yield return new WaitUntil(() => view == null);
        }

        internal IEnumerator ShowEventView(EventViewOpenReason reason)
        {
            if (reason == EventViewOpenReason.InviteAccepted)
            {
                _poolPartySystem.InviteAccepted();

                yield return ShowMatchMakingView(null);
                yield return OpenEventView(null, reason);

                yield break;
            }

            yield return OpenEventView(null, reason);
        }

        internal IEnumerator ShowInviteView()
        {
            if (!_poolPartySystem) yield break;
            
            var listener = _poolPartySystem.MainMenuListener;

            if (listener == null) yield break;

            var userData = _poolPartySystem.UserData;
            userData.InviteViewShown = true;
            _poolPartySystem.SaveUserData(userData);

            if (listener.CanOpenView())
            {
                var view = PoolPartyInviteView.Create(listener, null);
                yield return new WaitUntil(() => view == null);

                yield return ShowEventView(EventViewOpenReason.InviteAccepted);
            }
        }

        internal void ShowCooldownView()
        {
            var listener = _poolPartySystem.MainMenuListener;

            if (listener.CanOpenView())
            {
                PoolPartyCooldownView.Create(listener, null);
            }
        }
        
        #endregion

        #region IEnumerators

        public virtual IEnumerator MainMenuStart(bool isLevelComplete)
        {
            yield break;
        }
        
        public virtual IEnumerator AutoOpenView(bool isLevelComplete)
        {
            yield break;
        }

        public virtual IEnumerator MainMenuEventBtn()
        {
            yield break;
        }

        #endregion
    }
}