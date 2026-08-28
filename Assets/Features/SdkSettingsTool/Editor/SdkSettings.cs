using AdjustSdk;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;

namespace SdkSettingsTool
{
    /// <summary>The assets/prefabs the window reads & writes. Used to flag which are missing.
    /// Firebase is no longer a separate target — it lives on the SdksInit prefab.</summary>
    public enum SdkTarget
    {
        MaxAdsConfig,
        AppLovin,
        Facebook,
        SdksInit,
        Adjust
    }

    /// <summary>In-memory holder for every editable SDK value. No asset/Unity logic.</summary>
    public class SdkSettings
    {
        // --- Max: MaxAdsConfig (Android) ---
        public string AndroidRewardedAdId;
        public string AndroidInterAdId;
        public string AndroidAppOpenAdId;
        public string AndroidBannerAdId;

        // --- Max: MaxAdsConfig (iOS) ---
        public string IOSRewardedAdId;
        public string IOSInterAdId;
        public string IOSAppOpenAdId;
        public string IOSBannerAdId;

        // --- Max: AppLovinSettings ---
        public string AppLovinSdkKey;

        // --- Max: SdksInit component (public fields) ---
        public bool EnableVerboseLogging;
        public bool DisableAllLogs;
        public float TimeOutSeconds;

        // --- Shared across SdksInit + AdjustInit (single backing value) ---
        public Bool SharedCanShowEventLogs;
        public DBBool SharedUserAlreadyExist;

        // --- Facebook: FacebookSettings (entry at selectedAppIndex) ---
        public string FacebookAppName;
        public string FacebookAppId;
        public string FacebookClientToken;

        // --- Firebase: FirebaseInit component on SdksInit.prefab ---
        public FirebaseRemoteData FirebaseRemoteData;
        public Bool IsFirebaseInitialised;
        /// <summary>Read-only: whether the FirebaseInit reference on the SdksInit component is wired.</summary>
        public bool SdksInitFirebaseRefAssigned;

        // --- Adjust: AdjustInit prefab ---
        public DBString AdjustUserId;
        public DBString AdjustCampaignName;
        public DBInt AdjustLevel;
        public string AdjustAndroidAppKey;
        public string AdjustIosAppKey;
        public AdjustEnvironment AdjustEnvironment;
        public AdjustLogLevel AdjustLogLevel;
    }
}
