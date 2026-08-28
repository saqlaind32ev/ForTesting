using Mindstorm.ServerTime;
using Monetization;
using UM.Ads;
using UnityEngine;

namespace Features.ServerTime
{
    public class ServerTimeInit : MonoBehaviour
    {
        [Header("Objects")]
        [SerializeField] private ServerTimeSystem ServerTimeSystem;
        [SerializeField] private RewardedAd RewardedAd;
        [SerializeField] private InterstitialAd InterstitialAd;
        [SerializeField] private AppOpenInterAd AppOpenInterAd;
        [SerializeField] private InterstitialSystem InterstitialSystem;

        #region Mono

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }
        
        private void OnEnable()
        {
            ServerTimeSystem.Init(this);
            GlobalTime.Init(ServerTimeSystem);
        }

#if UNITY_ANDROID
        private void OnApplicationFocus(bool focus)
        {
            if (focus)
            {
                FetchTimeFromServer();
            }
        }
#endif

#if UNITY_EDITOR || UNITY_IOS
        private void OnApplicationPause(bool pause)
        {
            if (!pause)
            {
                FetchTimeFromServer();
            }
        }
#endif

        #endregion

        #region Private Methods

        private void FetchTimeFromServer()
        {
            if (RewardedAd.AdShowing ||
                InterstitialSystem.IsAdVisible ||
                AppOpenInterAd.AdShowing)
            {
                return;
            }

            ServerTimeSystem.SessionStart();
        }

        #endregion
      
    }
}