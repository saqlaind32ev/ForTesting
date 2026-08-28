using UnityEngine;

using Mindstorm.Events;
using Mindstorm.Variables;
using StateMachine;

namespace ApplicationFlow
{
    public class ApplicationBase : MonoBehaviour
    {
        #region Events
        
        public delegate void EventHandler();
        public delegate void EventHandlerWithBool(bool status);
       
        public static EventHandler ApplicationQuitEvent;
        public static EventHandlerWithBool ApplicationFocusEvent;
        
        #endregion
       
        [Header("Variables")]
        [SerializeField] private AppStateMachine AppStateMachine;
        [SerializeField] private TotalAppTimeInt TotalAppTime;
        [SerializeField] private IAPPurchasedEvent IAPPurchasedGameEvent;
        [SerializeField] private GameEvent LevelFailedGameEvent;
        [SerializeField] private GameEvent LevelCompletedGameEvent;
        [SerializeField] private ApplicationUserState ApplicationUserState;
        
        private static ApplicationBase _applicationBase;
        
        #region Mono Methods

        private void Awake()
        {
            if (_applicationBase == null)
            {
                _applicationBase = this;
            }
            else if (_applicationBase != this)
            {
                Destroy(gameObject);
            }
            
            Application.targetFrameRate = 60;
            UnityEngine.QualitySettings.vSyncCount = 0;
            Input.multiTouchEnabled = false;
            
            TotalAppTime.SetStartTime();

            DontDestroyOnLoad(this.gameObject);
            
            ApplicationUserState.AppLaunch();
            
            LevelCompletedGameEvent.Handler += ApplicationUserState.LevelCompleted;
            LevelFailedGameEvent.Handler += ApplicationUserState.LevelFailed;
            IAPPurchasedGameEvent.Handler += ApplicationUserState.ItemPurchased;
            DBManager.OnCollectionFetched += ApplicationUserState.UpdateUserState;
        }

        private void Start()
        {
            StartCoroutine(AppStateMachine.Tick());
        }
        
#if UNITY_ANDROID
        private void OnApplicationFocus(bool hasFocus)
        {
            HandleAppFocused(hasFocus);
        }
#endif

#if UNITY_EDITOR || UNITY_IOS
        private void OnApplicationPause(bool pauseStatus)
        {
            HandleAppFocused(!pauseStatus);
        }
#endif
        private void OnApplicationQuit()
        {
            ApplicationQuitEvent?.Invoke();
        }

        #endregion

        #region Private Methods

        private void HandleAppFocused(bool hasFocus)
        {
            ApplicationUserState.SessionPaused(hasFocus);

            if (hasFocus)
            {
                TotalAppTime.SetStartTime();
            }
            else
            {
                TotalAppTime.SaveTime();
            }

            ApplicationFocusEvent?.Invoke(hasFocus);
        }

        #endregion

    }
}