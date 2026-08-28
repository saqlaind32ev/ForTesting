using UnityEngine;
using System.Collections.Generic;
using Product = UnityEngine.Purchasing.Product;
using System;
using ApplicationFlow;
using Mindstorm.Analytics;
using Mindstorm.IAPValidation;
using Mindstorm.RemoteConfig;

namespace Analytics
{
    [CreateAssetMenu(fileName = "AnalyticsSystem", menuName = "Analytics/AnalyticsSystem")]
    public class AnalyticsSystem : ScriptableObject
    {
        #region Events

        public static Action OnLevelCompleted;
        public static Action<string> OnLevelStep;
        public static Action OnLevelStarted;
        public static Action<string> OnLevelAbandoned;
        public static Action OnLevelFailed;
        public static Action OnLevelRevived;
        public static Action<string> OnPowerUpUsed;
        public static Action OnBannerShown;
        public static Action<string, MaxSdkBase.AdInfo, string, string, int> OnRVRewardReceived;
       
        public static Action OnFacebookInit;
        public static Action OnGameStarted;
        public static Action OnSessionStarted;
        public static Action OnTryLogSessionResumed;
        public static Action OnTryLogSessionQuit;
        public static Action<string, string, string, string, Dictionary<string, object>> OnUIInteraction;
        public static Action<UIPlacement, string, int> OnItemCollected;
        public static Action<Product, float, string, ReceiptStatus> OnInAppPurchase;
        public static Action<IAPStatus, string, float, string, ReceiptStatus, List<RewardItem>, string> OnInAppPurchaseStatus;
        public static Action<string, string, int, UIPlacement, int, CurrencyType> OnEconomyEvent;
        public static Action<string> OnCustomEvent;
        public static Action<string, float> OnGameInteraction;
        public static Action<string, string> ABCohortEventListener;
        
        #endregion

        public const string CURENCY_TYPE_SOFT = "soft";
        public const string CURRENCY_TYPE_HARD = "hard";
        public static string INTER_PLACEMENT = "adbreak";
        public static string BANNER_PLACEMENT = "gameplay";

        
        [Header("Tracker")]
        [SerializeField] private AnalyticsTracker AnalyticsTracker;
        
        [Header("Analytics Loggers")]
        [SerializeField] private AnalyticsMALogger AnalyticsMALogger;
        [SerializeField] private AnalyticsFacebookLogger AnalyticsFacebookLogger;

        #region Public Methods

        public void Init()
        {
            RegisterListeners();
        }

        public void GameQuit()
        {
            AnalyticsMALogger.LogGameEnded();
            AnalyticsMALogger.LogSessionQuit();
            UnregisterListeners();
        }

        #endregion

        #region Level Conversion

        private void LogLevelStarted()
        {
            var additionalData = new Dictionary<string, object>();
            AddCommonParams(additionalData);
            
            AnalyticsTracker.NewLevelStarted();
            var progressionValue = AnalyticsTracker.CurrentLevel;
            var levelAttempts = AnalyticsTracker.LevelAttemptsCount;
            var maxLevelAchieved = AnalyticsTracker.CurrentLevel;
            
            AnalyticsMALogger.LogProgressionStarted(ProgressionType.level, $"level_{progressionValue}",
                progressionValue, maxLevelAchieved, levelAttempts, additionalData);
        }

        private void LogLevelAbandoned(string reason)
        {
            var additionalData = new Dictionary<string, object>();
            AddLevelAbandonParams(additionalData);
            
            var progressionValue = AnalyticsTracker.CurrentLevel;
            var levelAttempts = AnalyticsTracker.LevelAttemptsCount;
            var maxLevelAchieved = AnalyticsTracker.CurrentLevel;
            
            AnalyticsMALogger.LogProgressionAbandoned(ProgressionType.level.ToString(), $"level_{progressionValue}",
                progressionValue, maxLevelAchieved,levelAttempts, reason, additionalData);
            AnalyticsTracker.LevelAbandoned();
        }

        private void LogLevelFailed()
        {
            var additionalData = new Dictionary<string, object>();
            AddLevelFailParams(additionalData);
            
            var progressionValue = AnalyticsTracker.CurrentLevel;
            var maxLevelAchieved = AnalyticsTracker.CurrentLevel;
            var levelAttempts = AnalyticsTracker.LevelAttemptsCount;
            
            AnalyticsMALogger.LogProgressionFailed(ProgressionType.level.ToString(), $"level_{progressionValue}",
                progressionValue, maxLevelAchieved,levelAttempts, additionalData);
            AnalyticsTracker.LevelFailed();
        }
        
        private void LogLevelCompleted()
        {
            var additionalData = new Dictionary<string, object>();
            AddLevelCompleteParams(additionalData);
            
            var progressionValue = AnalyticsTracker.CurrentLevel;
            var maxLevelAchieved = AnalyticsTracker.CurrentLevel;
            var levelAttempts = AnalyticsTracker.LevelAttemptsCount;
            
            AnalyticsTracker.LevelComplete();
            AnalyticsMALogger.LogProgressionCompleted(ProgressionType.level.ToString(), $"level_{progressionValue}", progressionValue, levelAttempts, maxLevelAchieved, null, additionalData);
            AnalyticsTracker.PostLevelComplete();
        }
        
        private void LogLevelStep(string stepState)
        {
            var progressionValue = AnalyticsTracker.CurrentLevel;
            var maxLevelAchieved = AnalyticsTracker.CurrentLevel;
            var levelAttempts = AnalyticsTracker.LevelAttemptsCount;
            
            AnalyticsMALogger.LogProgressionStep(ProgressionType.level.ToString(), stepState,$"level_{progressionValue}", progressionValue, levelAttempts, maxLevelAchieved, null);
        }
        
        private void LogLevelRevived()
        {
            var additionalData = new Dictionary<string, object>();
            AddLevelReviveParams(additionalData);
            
            var progressionValue = AnalyticsTracker.CurrentLevel;
            var maxLevelAchieved = AnalyticsTracker.CurrentLevel;
            var levelAttempts = AnalyticsTracker.LevelAttemptsCount;
            var stepState = "level_revive";
            
            AnalyticsMALogger.LogProgressionStep(ProgressionType.level.ToString(), stepState,$"level_{progressionValue}", progressionValue, levelAttempts, maxLevelAchieved, additionalData);
        }

        #endregion

        #region Game Events

        private void LogPowerUpUsedEvent(string powerUpType)
        {
            var updatedCount = -1;
            
            var additionalData = new Dictionary<string, object>();
            AddBoosterUsedParams(additionalData);

            AnalyticsMALogger.LogPowerUpUsed(powerUpType, additionalData);
            AnalyticsFacebookLogger.LogPowerUpsUsed(updatedCount);
        }

        private void LogProgressionCompleted(ProgressionType progressionType, string progressionId, int progressionValue, int progressionAttempts, RewardItem[] levelUpRewards)
        {
            var maxLevel = -1;
            AnalyticsFacebookLogger.LogLevelUp(progressionValue);
            AnalyticsMALogger.LogProgressionCompleted(progressionType.ToString(), progressionId, progressionValue, progressionAttempts, maxLevel, levelUpRewards);
        }

        private void LogFacebookInit()
        {
            AnalyticsFacebookLogger.LogGameStarted();
        }
        
        private void LogGameStarted()
        {
            AnalyticsMALogger.LogGameStarted();
            AnalyticsMALogger.LogSessionStarted();
        }
        
        private void LogSessionStarted()
        {
            AnalyticsMALogger.LogSessionStarted();
        }
        private void TryLogSessionResumed()
        {
            AnalyticsMALogger.LogSessionResumed();
        }

        private void TryLogSessionQuit()
        {
            AnalyticsMALogger.LogSessionQuit();
        }
        
        private void LogUIInteractionEvent(string uiName, string uiAction, string placement, string uiType, 
            Dictionary<string, object> additionalData = null)
        {
            AnalyticsMALogger.LogUIInteraction(uiAction, uiName, placement, uiType, additionalData);
        }

        private void LogItemCollectedEvent(UIPlacement placement, string itemType, int amount)
        {
            var rewardPlacement = placement.ToString();
            AnalyticsMALogger.ItemCollected(rewardPlacement, itemType, amount);
        }

        private void LogCustomEvent(string eventName)
        {
            AnalyticsMALogger.LogCustomEvent(eventName);
        }

        private void LogGameInteraction(string interactionType, float coinPositionX)
        {
            AnalyticsMALogger.LogGameInteraction(interactionType,coinPositionX);
        }

        private void LogABCohort(string experimentName, string bucketName)
        {
            AnalyticsMALogger.LogABCohort(experimentName, bucketName);
        }

        #endregion

        #region IAP

        private void LogInAppPurchase(Product purchasedProduct, float price, string intent, ReceiptStatus receiptStatus)
        {
            var productId = purchasedProduct.definition.id;
            var transactionId = purchasedProduct.transactionID;
            
#if !UNITY_EDITOR
            AnalyticsMALogger.LogInAppPurchase(purchasedProduct, price, intent, receiptStatus);
            AnalyticsFacebookLogger.LogInAppPurchase(productId, transactionId);
#endif
        }
        
        private void LogInAppPurchaseStatus(IAPStatus iapStatus, string purchaseIntent, float price,
            string productID, ReceiptStatus receiptStatus,  List<RewardItem> rewards, string transactionId)
        {
            AnalyticsMALogger.LogInAppPurchaseStatus(iapStatus, purchaseIntent, price, productID, receiptStatus, rewards, transactionId);
        }

        #endregion

        #region Interstitial Ads

        private void LogInterstitialLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;
            
        }

        private void LogInterstitialLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogInterstitialDisplayed(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            var updatedCount = -1;

            if (!CanFireAdsEvents)
                return;

            AnalyticsFacebookLogger.LogInterVideo(updatedCount);
        }

        private void LogInterstitialShowFail(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogInterstitialHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogInterstitialClicked(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        #endregion

        #region Rewarded Video Ads

        private void LogRewardedVideoLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogRewardedLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogRewardedDisplayed(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogRewardedDisplayFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogRewardedHidden(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogRewardedClicked(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;
        }

        private void LogRewardedReceivedReward(string adUnitId, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;
        }

        private void LogRVRewardReceived(string adUnitId, MaxSdkBase.AdInfo adInfo, string placement, string rewardType, int rewardAmount)
        {
            var updatedCount = -1;
            AnalyticsFacebookLogger.LogRewardedVideo(updatedCount);
        }

        #endregion

        #region Revenue Ad Event

        private void OnInterRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {

        }

        private void OnRvRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {

        }

        private void OnBannerRevenuePaid(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {

        }

        #endregion

        #region Banner Ads Events

        private void LogBannerShow()
        {
            if (!CanFireAdsEvents)
                return;

        }

        private void LogBannerClicked(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {
            if (!CanFireAdsEvents)
                return;
                
        }

        private void OnBannerExpanded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {

        }

        private void OnBannerCollapsed(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {

        }

        private void OnBannerLoaded(string adUnitId, MaxSdkBase.AdInfo adInfo)
        {

        }

        private void OnBannerLoadFailed(string adUnitId, MaxSdkBase.ErrorInfo errorInfo)
        {
            
        }

        #endregion

        #region Economy

        

        private void LogEconomyEvent(string itemName, string itemType, int itemAmount, UIPlacement placement,
            int currencySpent, CurrencyType currencyType)
        {
            var currencyName = currencyType.ToString();
            var uiPlacement = placement.ToString();
            var rewards = new List<AnalyticsRewardData>() { new (itemName, itemAmount, itemType) };
            AnalyticsMALogger.LogEconomyEvent(rewards, uiPlacement, currencyName, currencySpent, CURENCY_TYPE_SOFT);
        }

        #endregion

        #region Private Methods

        private bool CanFireAdsEvents
        {
            get
            {
#if UNITY_EDITOR
                return false;
#endif

                return true;
            }
        }
        
        private void AddCommonParams(Dictionary<string, object> additionalData)
        {
            additionalData[AnalyticsParamType.LevelId] = AnalyticsTracker.CurrentLevelId;
            additionalData[AnalyticsParamType.LevelDifficultyType] = AnalyticsTracker.CurrentLevelDifficultyType;
        }

        private void AddLevelCompleteParams(Dictionary<string, object> additionalData)
        {
            AddCommonParams(additionalData);
            additionalData[AnalyticsParamType.TimeSpendInLevel] = AnalyticsTracker.TimeSpendInLevel;
            additionalData[AnalyticsParamType.Attempts] = AnalyticsTracker.LevelAttemptsCount;
            additionalData[AnalyticsParamType.MovesCount] = AnalyticsTracker.CurrentMoves;
            additionalData[AnalyticsParamType.ExtraSlotsUsed] = AnalyticsTracker.NumExtraSlotsUsed;
            additionalData[AnalyticsParamType.PlayOnsUsed] = AnalyticsTracker.NumPlayOnsUsed;
        }

        private void AddLevelFailParams(Dictionary<string, object> additionalData)
        {
            AddCommonParams(additionalData);
            additionalData[AnalyticsParamType.TimeSpendInLevel] = AnalyticsTracker.TimeSpendInLevel;
            additionalData[AnalyticsParamType.MovesCount] = AnalyticsTracker.CurrentMoves;
            additionalData[AnalyticsParamType.ExtraSlotsUsed] = AnalyticsTracker.NumExtraSlotsUsed;
            additionalData[AnalyticsParamType.PlayOnsUsed] = AnalyticsTracker.NumPlayOnsUsed;
        }

        private void AddLevelAbandonParams(Dictionary<string, object> additionalData)
        {
            AddLevelFailParams(additionalData);
        }

        private void AddLevelReviveParams(Dictionary<string, object> additionalData)
        {
            AddLevelFailParams(additionalData);
        }

        private void AddBoosterUsedParams(Dictionary<string, object> additionalData)
        {
            AddCommonParams(additionalData);
            additionalData[AnalyticsParamType.ExtraSlotsUsed] = AnalyticsTracker.NumExtraSlotsUsed;
            additionalData[AnalyticsParamType.PlayOnsUsed] = AnalyticsTracker.NumPlayOnsUsed;
        }
        
        private void RegisterListeners()
        {
            ApplicationBase.ApplicationQuitEvent += GameQuit;
            OnPowerUpUsed += LogPowerUpUsedEvent;

            OnLevelStarted += LogLevelStarted;
            OnLevelAbandoned += LogLevelAbandoned;
            OnLevelFailed += LogLevelFailed;
            OnLevelRevived += LogLevelRevived;
            OnLevelStep += LogLevelStep;
            OnLevelCompleted += LogLevelCompleted;
            
            OnRVRewardReceived += LogRVRewardReceived;
            OnFacebookInit += LogFacebookInit;
            OnGameStarted += LogGameStarted;
            OnSessionStarted += LogSessionStarted;
            OnTryLogSessionResumed += TryLogSessionResumed;
            OnTryLogSessionQuit += TryLogSessionQuit;
            OnUIInteraction += LogUIInteractionEvent;
            OnItemCollected += LogItemCollectedEvent;
            OnInAppPurchase += LogInAppPurchase;
            OnInAppPurchaseStatus += LogInAppPurchaseStatus;
            OnEconomyEvent += LogEconomyEvent;
            OnBannerShown += LogBannerShow;
            OnCustomEvent += LogCustomEvent;
            OnGameInteraction += LogGameInteraction;
            FirebaseABAnalytics.ABCohortEventListener +=LogABCohort;

            //Interstitial
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent += LogInterstitialLoaded;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent += LogInterstitialLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent += LogInterstitialDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent += LogInterstitialShowFail;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent += LogInterstitialHidden;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent += LogInterstitialClicked;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent += OnInterRevenuePaid;

            //Rewarded
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += LogRewardedVideoLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += LogRewardedLoadFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += LogRewardedDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += LogRewardedDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += LogRewardedClicked;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += LogRewardedHidden;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += LogRewardedReceivedReward;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent += OnRvRevenuePaid;

            //Banner
            MaxSdkCallbacks.Banner.OnAdLoadedEvent += OnBannerLoaded;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent += OnBannerLoadFailed;
            MaxSdkCallbacks.Banner.OnAdClickedEvent += LogBannerClicked;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent += OnBannerRevenuePaid;
            MaxSdkCallbacks.Banner.OnAdExpandedEvent += OnBannerExpanded;
            MaxSdkCallbacks.Banner.OnAdCollapsedEvent += OnBannerCollapsed;
        }

        private void UnregisterListeners()
        {
            ApplicationBase.ApplicationQuitEvent -= GameQuit;
            OnPowerUpUsed -= LogPowerUpUsedEvent;

            OnLevelStarted -= LogLevelStarted;
            OnLevelAbandoned -= LogLevelAbandoned;
            OnLevelFailed -= LogLevelFailed;
            OnLevelRevived -= LogLevelRevived;
            OnLevelStep -= LogLevelStep;
            OnLevelCompleted -= LogLevelCompleted;

            OnRVRewardReceived -= LogRVRewardReceived;
            OnFacebookInit -= LogFacebookInit;
            OnGameStarted -= LogGameStarted;
            OnSessionStarted -= LogSessionStarted;
            OnTryLogSessionResumed -= TryLogSessionResumed;
            OnTryLogSessionQuit -= TryLogSessionQuit;
            OnUIInteraction -= LogUIInteractionEvent;
            OnItemCollected -= LogItemCollectedEvent;
            OnInAppPurchase -= LogInAppPurchase;
            OnInAppPurchaseStatus -= LogInAppPurchaseStatus;
            OnEconomyEvent -= LogEconomyEvent;
            OnBannerShown -= LogBannerShow;
            OnCustomEvent -= LogCustomEvent;
            FirebaseABAnalytics.ABCohortEventListener -=LogABCohort;

            //Interstitial
            MaxSdkCallbacks.Interstitial.OnAdLoadedEvent -= LogInterstitialLoaded;
            MaxSdkCallbacks.Interstitial.OnAdLoadFailedEvent -= LogInterstitialLoadFailed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayedEvent -= LogInterstitialDisplayed;
            MaxSdkCallbacks.Interstitial.OnAdDisplayFailedEvent -= LogInterstitialShowFail;
            MaxSdkCallbacks.Interstitial.OnAdHiddenEvent -= LogInterstitialHidden;
            MaxSdkCallbacks.Interstitial.OnAdClickedEvent -= LogInterstitialClicked;
            MaxSdkCallbacks.Interstitial.OnAdRevenuePaidEvent -= OnInterRevenuePaid;

            //Rewarded
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent -= LogRewardedVideoLoaded;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent -= LogRewardedLoadFailed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent -= LogRewardedDisplayed;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent -= LogRewardedDisplayFailed;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent -= LogRewardedClicked;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent -= LogRewardedHidden;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent -= LogRewardedReceivedReward;
            MaxSdkCallbacks.Rewarded.OnAdRevenuePaidEvent -= OnRvRevenuePaid;

            //Banner
            MaxSdkCallbacks.Banner.OnAdLoadedEvent -= OnBannerLoaded;
            MaxSdkCallbacks.Banner.OnAdLoadFailedEvent -= OnBannerLoadFailed;
            MaxSdkCallbacks.Banner.OnAdClickedEvent -= LogBannerClicked;
            MaxSdkCallbacks.Banner.OnAdRevenuePaidEvent -= OnBannerRevenuePaid;
            MaxSdkCallbacks.Banner.OnAdExpandedEvent -= OnBannerExpanded;
            MaxSdkCallbacks.Banner.OnAdCollapsedEvent -= OnBannerCollapsed;
        }

        #endregion
    }

    public enum ProgressionType
    {
        level,
        quest,
    }

    [Serializable]
    public class RewardItem
    {
        public string Name;
        public string Type;
        public int Amount;
        public bool IsCoin;
        
        public RewardItem(string name, string type, int amount, bool isCoin)
        {
            Name = name;
            Type = type;
            Amount = amount;
            IsCoin = isCoin;
        }
    }
}