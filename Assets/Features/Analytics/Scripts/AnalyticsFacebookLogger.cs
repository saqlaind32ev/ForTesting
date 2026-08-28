using System.Collections.Generic;
using System.Linq;
using Facebook.Unity;
using UnityEngine;

namespace Analytics
{
    [CreateAssetMenu(fileName = "AnalyticsFacebookLogger", menuName = "Analytics/AnalyticsFacebookLogger")]
    public class AnalyticsFacebookLogger : ScriptableObject
    {
        private readonly string APP_OPEN_EVENT_NAME = "fb_app_open";
        private readonly string IAP_PURCHASE_EVENT_NAME = "fb_iap_purchase";
        private readonly string POWERUPS_USED_EVENT_NAME = "fb_powerUps_consumed";
        private readonly string INTER_VIDEO_EVENT_NAME = "fb_interstitial";
        private readonly string REWARDED_VIDEO_EVENT_NAME = "fb_watch_rewarded";
        private string LEVEL_COMPLETE_UP_NAME = "fb_level_up";

        [SerializeField] private int[] PowerUpsUsedTriggerPoint;
        [SerializeField] private int[] InterVideoTriggerPoints;
        [SerializeField] private int[] RewardedVideoTriggerPoints;
        [SerializeField] private int[] LevelUpTriggerPoints;

        #region Public Methods

        public void LogGameStarted()
        {
            LogEventWithEventName(APP_OPEN_EVENT_NAME);
        }

        public void LogRewardedVideo(int rewardedVideoWatched)
        {
            LogEventWithEventName(REWARDED_VIDEO_EVENT_NAME);
            LogEventNameWithValue(RewardedVideoTriggerPoints, REWARDED_VIDEO_EVENT_NAME, rewardedVideoWatched);
        }

        public void LogInterVideo(int interVideoWatched)
        {
            LogEventWithEventName(INTER_VIDEO_EVENT_NAME);
            LogEventNameWithValue(InterVideoTriggerPoints, INTER_VIDEO_EVENT_NAME, interVideoWatched);
        }

        public void LogPowerUpsUsed(int powerUpsUsed)
        {
            LogEventWithEventName(POWERUPS_USED_EVENT_NAME);
            LogEventNameWithValue(PowerUpsUsedTriggerPoint, POWERUPS_USED_EVENT_NAME, powerUpsUsed);
        }

        public void LogLevelUp(int level)
        {
            LogEventWithEventName(LEVEL_COMPLETE_UP_NAME);
            LogEventNameWithValue(LevelUpTriggerPoints, LEVEL_COMPLETE_UP_NAME, level);
        }

        public void LogInAppPurchase(string productId, string transactionID)
        {
            var parameters = new Dictionary<string, object>
            {
                { "product_id", productId },
                { "transaction_id", transactionID },
            };
            LogEventWithEventNameAndParams(IAP_PURCHASE_EVENT_NAME, parameters);
        }

        #endregion

        #region Private Methods

        private void LogEventWithEventName(string eventName)
        {
            if (!IsFacebookIntialized)
            {
                return;
            }

            FB.LogAppEvent(eventName);
        }

        private void LogEventWithEventNameAndParams(string eventName, Dictionary<string, object> parameters)
        {
            if (!IsFacebookIntialized)
            {
                return;
            }

            FB.LogAppEvent(eventName, null, parameters);
        }

        private void LogEventNameWithValue(int[] eventValues, string eventName, int value)
        {
            if (!IsFacebookIntialized || !eventValues.Contains(value))
            {
                return;
            }

            LogEventWithEventName($"{eventName}_{value}");
        }

        private bool IsFacebookIntialized => FB.IsInitialized;

        #endregion
    }
}