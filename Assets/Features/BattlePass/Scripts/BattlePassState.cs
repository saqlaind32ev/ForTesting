using System.Collections;
using UnityEngine;
using UI;
using Features.ServerTime;
using Utilities;

namespace BattlePass
{
    public enum BattlePassMacroState
    {
        Inactive,
        InvitePending,
        Active,
        UpdateGame,
    }
    
    public class BattlePassState
    {
        protected BattlePassSystem _battlePassSystem;

        public BattlePassState(BattlePassSystem battlePassSystem)
        {
            _battlePassSystem = battlePassSystem;
        }
        
        public virtual int StateId()
        {
            return (int)BattlePassMacroState.Active;
        }

        public virtual void LevelComplete()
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

        public virtual IEnumerator MainMenuStart()
        {
            yield break;
        }

        public virtual IEnumerator AutoOpenView(bool isLevelComplete)
        {
            yield break;
        }
        
        public virtual bool CanShowMainMenuBtn()
        {
            return GlobalTime.IsValidSessionTime;
        }

        public virtual IEnumerator MainMenuEventBtn()
        {
            yield break;
        }

        public virtual void RewardsClaimed()
        {
            
        }

        public virtual IEnumerator InviteAccepted()
        {
            yield break;
        }

        public IEnumerator ShowMainView()
        {
            if (_battlePassSystem == null) yield break;
            if (_battlePassSystem.MainMenuListener == null) yield break;
            
            yield return new WaitUntil(() =>
            {
                return _battlePassSystem.MainMenuListener.CanOpenView();
            });
            
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            if(_battlePassSystem.MainView == null)
                _battlePassSystem.MainView = MonoBehaviour.Instantiate(_battlePassSystem.BattlePassView);
            _battlePassSystem.MainMenuListener?.ViewOpened(_battlePassSystem.MainView);
            _battlePassSystem.MainMenuListener?.HideMainMenu();
            _battlePassSystem.MainView.Initialize();
            
            yield return new WaitUntil(() => _battlePassSystem.MainView == null || !_battlePassSystem.MainView.gameObject.activeSelf);
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
            _battlePassSystem.MainMenuListener?.ViewClosed();
            _battlePassSystem.MainMenuListener?.ShowMainMenu();
            _battlePassSystem.MainMenuListener?.RefreshOfferButtons();
            _battlePassSystem.MainMenuListener?.CheckForNewProfileItems();
        }

        public IEnumerator ShowEventEndView()
        {
            if (_battlePassSystem == null || _battlePassSystem.BattlePassEndView == null ||
                _battlePassSystem.MainMenuListener == null)
                yield break;
            
            yield return new WaitUntil(() =>
            {
                return _battlePassSystem.MainMenuListener.CanOpenView();
            });
            
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            var view = MonoBehaviour.Instantiate(_battlePassSystem.BattlePassEndView);
            _battlePassSystem.MainMenuListener.ViewOpened(view);
            view.Initialize();
            
            yield return new WaitUntil(() => view == null);
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
    
            _battlePassSystem.MainMenuListener.ViewClosed();
        }

        public IEnumerator ShowBankView()
        {
            if (_battlePassSystem.MainMenuListener == null)
            {
                yield break;
            }
            
            if (_battlePassSystem.MainMenuListener.CanOpenView())
            {
                GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
                var bankView = MonoBehaviour.Instantiate(_battlePassSystem.BattlePassBonusBankView);
                bankView.Initialize();
                _battlePassSystem.MainMenuListener.ViewOpened(bankView);

                yield return new WaitUntil(() => bankView == null);
                _battlePassSystem.MainMenuListener.ViewClosed();
                GlobalView.UpdateGlobalView(GlobalViewState.Previous, GlobalViewAnimationType.None);
            }
        }

        public IEnumerator ShowInviteView()
        {
            if (_battlePassSystem.MainMenuListener == null)
            {
                yield break;
            }
            
            if (_battlePassSystem.MainMenuListener.CanOpenView())
            {
                var userData = _battlePassSystem.UserData;
                userData.InviteViewShown = true;
                _battlePassSystem.SaveUserData(userData);

                GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
                var inviteView = MonoBehaviour.Instantiate(_battlePassSystem.BattlePassInviteView);
                _battlePassSystem.MainMenuListener.ViewOpened(inviteView);
                inviteView.Initialize();

                yield return new WaitUntil(() => inviteView == null);
                _battlePassSystem.MainMenuListener.ViewClosed();
                yield return _battlePassSystem.InviteAccepted();
            }
        }
        
        protected bool HasStateExpired()
        {
            return _battlePassSystem.HasStateTimeExpired;
        }
    }
}