using UnityEngine;
using System;
using ApplicationFlow;
using MainMenu;
using Mindstorm.Variables;
using UI;

namespace RemoveAds
{
    // [CreateAssetMenu(fileName = "RemoveAdsSystem", menuName = "RemoveAds/RemoveAdsSystem")]
    public class RemoveAdsSystem : ScriptableObject
    {
        [Header("Objects")]
        [SerializeField] private ApplicationUserState ApplicationUserState;
        [SerializeField] private RemoveAdsConfig Config;
        
        [Header("Variables")]
        [SerializeField] private Int NumIntersSeen;
        [SerializeField] private Int NumRemoveAdsPopUpsSeen;
        [SerializeField] private DBBool HasPurchasedRemoveAds;
        
        #region Private Variables

        [NonSerialized] private bool _hasSeenRemoveAdsPopUp = false;
        
        #endregion

        #region Properties

        public bool CanShowPopUp => (!_hasSeenRemoveAdsPopUp|| 
                                    (NumIntersSeen.GetValue() % Config.Cooldown == 0 && NumRemoveAdsPopUpsSeen.GetValue() < Config.PerSessionCount))
                                    && HasCompleted1Level && !HasPurchasedRemoveAds;
        private bool HasCompleted1Level => ApplicationUserState.LevelsCompletedInSession >= Config.MinimumCompletedLevelsRequired;

        #endregion

        #region Public Functions

        public UIView CreateRemoveAdsView(IMainMenuView listener, Action callback)
        {
            var removeAdsView = RemoveAdsView.Create(listener, callback);

            if (listener == null)
                _hasSeenRemoveAdsPopUp = true;
            
            return removeAdsView;
        }
        
        public void InterSeen()
        {
            NumIntersSeen.ApplyChange(1);
        }

        public void FSPSeen()
        {
            NumRemoveAdsPopUpsSeen.ApplyChange(1);
        }

        #endregion
    }
}