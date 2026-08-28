using System;
using System.Collections;
using System.Collections.Generic;
using MainMenu;
using MoreMountains.Tools;
using PiggyBank;
using StarterPack;
using UI;
using UnityEngine;
using RemoveAds;

namespace LiveOps
{
    // [CreateAssetMenu(fileName = "FspSystem", menuName = "Live Ops/FspSystem")]
    public class FspSystem : ScriptableObject
    {
        [Header("Live Ops Systems")]
        [SerializeField] private StarterPackSystem StarterPackSystem;
        [SerializeField] private PiggyBankSystem PiggyBankSystem;
        [SerializeField] private RemoveAdsSystem RemoveAdsSystem;

        #region Private Variables

        [NonSerialized] private List<LiveOpsSystemType> _popupsToShow = new List<LiveOpsSystemType>();
        [NonSerialized] private bool _hasShownPopupRecently = false;
        [NonSerialized] private bool _hasSeenInter = false;

        #endregion

        #region Public Functions

        public void CheckForFspPopups()
        {
            if (RemoveAdsSystem.CanShowPopUp && _hasSeenInter) AddPopupToShow(LiveOpsSystemType.RemoveAds);
            else RemovePopupToShow(LiveOpsSystemType.RemoveAds);
            
            if (StarterPackSystem.CanShowPopupInMainMenu) AddPopupToShow(LiveOpsSystemType.StarterPack);
            else RemovePopupToShow(LiveOpsSystemType.StarterPack);
            
            if (PiggyBankSystem.CanShowPiggyPopup) AddPopupToShow(LiveOpsSystemType.PiggyBank);
            else RemovePopupToShow(LiveOpsSystemType.PiggyBank);
        }

        public void HasSeenInter()
        {
            _hasSeenInter = true;
            RemoveAdsSystem.InterSeen();
        }

        #endregion

        #region Private Functions

        private void AddPopupToShow(LiveOpsSystemType popupType)
        {
            if (!_popupsToShow.Contains(popupType)) _popupsToShow.Add(popupType);
        }
        
        private void RemovePopupToShow(LiveOpsSystemType popupType)
        {
            _popupsToShow.Remove(popupType);
        }

        #endregion

        #region Public Coroutines

        public IEnumerator MainMenuStart(IMainMenuView listener)
        {
            if (_hasShownPopupRecently)
            {
                _hasShownPopupRecently = false;
                yield break;
            }
            
            if (_popupsToShow == null || _popupsToShow.Count == 0) yield break;

            if (_popupsToShow.Count > 1 && _popupsToShow.Contains(LiveOpsSystemType.RemoveAds) &&
                _popupsToShow[0] != LiveOpsSystemType.RemoveAds)
            {
                var temp = _popupsToShow[0];
                _popupsToShow[0] = _popupsToShow[1];
                _popupsToShow[1] = temp;
            }
            
            yield return ShowFspPopup(_popupsToShow[0], listener);
            
            _popupsToShow.RemoveAt(0);
        }
        
        #endregion
        
        #region Private Coroutines
        
        private IEnumerator ShowFspPopup(LiveOpsSystemType popupType, IMainMenuView listener)
        {
            if (_popupsToShow == null || _popupsToShow.Count == 0) yield break;

            UIView view = null;
            
            switch (popupType)
            {
                case LiveOpsSystemType.StarterPack:
                    if (StarterPackSystem.CanShowPopupInMainMenu) 
                        view = StarterPackSystem.CreateStarterPackFSP(listener, null);
                    StarterPackSystem.HasSeenPopupInMainMenu();
                    break;
                case LiveOpsSystemType.PiggyBank:
                    if (PiggyBankSystem.CanShowPiggyPopup) 
                        view = PiggyBankSystem.ShowPiggyFSP(listener);
                    break;
                case LiveOpsSystemType.RemoveAds:
                    if (RemoveAdsSystem.CanShowPopUp)
                        view = RemoveAdsSystem.CreateRemoveAdsView(listener, null);
                    _hasSeenInter = false;
                    break;
            }

            yield return new WaitUntil(() => view == null);
            _hasShownPopupRecently = true;
        }

        #endregion
    }
}