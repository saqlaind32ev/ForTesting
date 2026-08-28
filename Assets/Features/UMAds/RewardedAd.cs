using System;
using System.Collections.Generic;
using Mindstorm.Analytics;
using Monetization;
using UM.Ads;
using UnityEngine;

namespace UM.Ads
{
    [CreateAssetMenu(fileName = "RewardedAd", menuName = "Ads/Rewarded Ad")]
    public class RewardedAd : FullScreenAd
    {
        [NonSerialized] public Action ShowCallback;
        [NonSerialized] public Action AdNotReadyCallback;

        protected override string AdUnitId()
        {
            return MaxAdsConfig.RewardedAdId;
        }
        
        #region Public Methods/Properties

        /// <summary>
        /// Sets the available rewards for the advertisement. 
        /// This must be called before invoking the Show method to ensure rewards are properly set.
        /// </summary>
        /// <param name="adReward">A list of <see cref="AdReward"/> objects to be assigned.</param>
        public void SetRewards(List<AdReward> adReward)
        {
            if(adReward == null) return;
            var rewards = new List<Item>();

            foreach (var reward in adReward)
            {
                var item = new Item(reward.RewardType, reward.RewardName, reward.RewardAmount);
                rewards.Add(item);
            }
            
            MA.SetRewardedVideoRewards(rewards);
        }
        
        /// <summary>
        /// Displays the ad for the specified placement.
        /// <para><b>Note:</b> Ensure that <c>SetRewards()</c> is called before invoking this method, 
        /// as the reward list is processed during the show and reset immediately afterward.</para>
        /// </summary>
        /// <param name="placement">The specific placement ID or location for the ad.</param>
        /// <param name="listener">The listener to handle full-screen ad events.</param>
        /// <returns>True if the ad was successfully shown; otherwise, false.</returns>
        public override bool Show(string placement, IFullScreenAd listener)
        {
            _listener = listener;

            if (CanSkipAds)
            {
                SkipShowAd(placement);
                return true;
            }

            if (IsAdLoaded())
            {
                MaxSdk.ShowRewardedAd(AdUnitId(), placement);
                ShowCallback?.Invoke();
                return true;
            }
            else
            {
                _listener = null;
                Load();
                AdNotReadyCallback?.Invoke();
                return false;
            }
        }

        public override void Load()
        {
            if (!MaxSdk.IsRewardedAdReady(AdUnitId()))
            {
                MaxSdk.LoadRewardedAd(AdUnitId());
            }

        }
        
        public override bool IsAdLoaded()
        {
            if (MaxSdk.IsRewardedAdReady(AdUnitId()))
                return true;
            Load();

            return MaxSdk.IsRewardedAdReady(AdUnitId());
        }

        public override bool IsAdReady()
        {
            return MaxSdk.IsRewardedAdReady(AdUnitId());
        }

        #endregion

        #region Callbacks

        public override void OnReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            if (_listener == null)
            {
                return;
            }

            try
            {
                base.OnReceivedReward(adUnitId, reward, adInfo);
                _listener?.AdHidden(this, true, adInfo.Placement);
            }
            catch (Exception e)
            {
                Debug.LogError(
                    $"[ERR][RewardedAd] Couldn't give rewards from source: {adInfo.Placement} :: {e.Message}");
            }

            _listener = null;
        }

        public override void OnHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (_listener == null)
            {
                return;
            }

            base.OnHidden(adUnitId, adInfo);
            _listener?.AdHidden(this, false, adInfo.Placement);
            _listener = null;
        }

        #endregion
    }
}