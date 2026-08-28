using System;
using UnityEngine;

using Sirenix.OdinInspector;

using Mindstorm.Helio;
using Mindstorm.Variables;
using Sounds;

namespace CustomerSupport
{
    // [CreateAssetMenu(fileName = "HelioCustomerSupport", menuName = "Helio/CustomerSupport")]
    public class HelioCustomerSupport : ScriptableObject
    {
        [Header("Variables")]
        [SerializeField] private DBString UserId;
        [SerializeField] private DBInt Level;
        [SerializeField] private DBBool PremiumUser;
        [SerializeField] private DBInt Coin;
        
        [Header("Objects")]
        [SerializeField] private HelioSettings HelioSettings;
        [SerializeField] private BackgroundSounds BackgroundSounds;
        
        [NonSerialized] private bool _enableMusic;

        #region Public Methods

        public void Init()
        {
            Helio.Opened += HandleOpened;
            Helio.Loaded += HandleLoaded;
            Helio.Closed += HandleClosed;
        }
        
        [Button]
        public void ShowSupportCenter()
        {
            var context = new HelioContext(UserId.GetValue())
                .With("app_version", Application.version)
                .With("user_level", Level.GetValue())
                .With("is_payer", PremiumUser.GetValue())
                .With("coins", Coin.GetValue());

            Helio.Show(context);
        }

        #endregion

        #region Callbacks
        
        private void HandleOpened()
        {
            if (!SoundSettings.IsMusicEnabled) return;
            
            BackgroundSounds.StopCurrentlyPlayingMusic();
            _enableMusic = true;
        }

        private void HandleLoaded()
        {
           //this will call when the customer support page will be loaded 
        }

        private void HandleClosed()
        {
            if (!_enableMusic) return;
            
            BackgroundSounds.PlayCurrentlyPlayingMusic();
            _enableMusic = false;
        }

        #endregion
       
    }
}