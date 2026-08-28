using System;
using System.Threading.Tasks;
using UnityEngine;

using Mindstorm.Variables;
using Monetization;

namespace UM.Ads
{
    public abstract class FullScreenAd : ScriptableObject
    {
        [Header("Config")]
        [SerializeField] protected MaxAdsConfig MaxAdsConfig;

        [Header("Variables")]
        [SerializeField] protected Int LastAdShowTime;
        [SerializeField] protected Bool SkipAds;
        [SerializeField] protected int LoadingDelaySeconds = 15;

        [NonSerialized] public double LoadedAdRevenue;
        [NonSerialized] protected IFullScreenAd _listener;
        [NonSerialized] protected float _timeElapsedSinceLastAdRequested = 0;

        #region Abstract Methods

        public abstract bool Show(string placement, IFullScreenAd listener);
        public abstract void Load();
        public abstract bool IsAdLoaded();
        public abstract bool IsAdReady();
        protected abstract string AdUnitId();

        #endregion
        
        #region Public Methods/Properties
        
        public bool AdShowing
        {
            get { return _listener != null; }
        }
        
        #endregion

        #region Protected Methods/Properties

       
        
        protected bool CanSkipAds
        {
            get { return SkipAds != null && SkipAds; }
        }

        protected void ResetAdTimer()
        {
            LastAdShowTime.SetValue((int)DateTimeOffset.Now.ToUnixTimeSeconds());
        }

        protected void SkipShowAd(string placement)
        {
            SkipAdRoutine(placement);
        }

        #endregion

        #region Private Methods

        private async void SkipAdRoutine(string placement)
        {
            await Task.Yield();
            _listener?.AdShown(this, true, placement);
            await Task.Yield();
            _listener?.AdHidden(this, true, placement);
            _listener = null;
        }

        #endregion
        
        #region Callbacks

        public virtual void OnDisplayed(string placement, MaxSdkBase.AdInfo adInfo)
        {
            _listener?.AdShown(this, true, adInfo.Placement);
        }

        public virtual void OnAdLoaded(string placement, MaxSdkBase.AdInfo adInfo)
        {
            LoadedAdRevenue = adInfo.Revenue;
        }

        public virtual void OnFailedToDisplay(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            if (_listener == null) return;

            Load();
            _listener?.AdShown(this, false, adInfo.Placement);
            _listener = null;
        }

        public virtual void OnAdLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (AdUnitId() != adUnitId) return;

            if (Time.unscaledTime > _timeElapsedSinceLastAdRequested)
            {
                _timeElapsedSinceLastAdRequested = Time.unscaledTime + LoadingDelaySeconds;
                Load();
            }
        }

        public virtual void OnHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (AdUnitId() != adUnitId) return;

            ResetAdTimer();
            Load();
        }

        public virtual void OnReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            ResetAdTimer();
            Load();
        }

        #endregion
    }
}