using System.Collections.Generic;
using UnityEngine;

using Analytics;
using Gameplay;
using MainMenu;

namespace UI
{
    public class UIView : MonoBehaviour
    {
        [Header("Variables")]
        [SerializeField] protected bool CanOverrideAnalytics;
        [SerializeField] protected string UIName;
        public string ViewName => UIName;

        #region Protected Variables

        protected IGameLoop _listener;
        protected IMainMenuView _mainMenuListener;

        #endregion
        
        #region Protected Methods

        protected virtual void Init()
        {
            Show();
            LogOpenAnalytics();
        }

        protected virtual void Init(IGameLoop listener)
        {
            _listener = listener;
            _listener?.AddView(this);
            Show();
            LogOpenAnalytics();
        }

        protected virtual void Init(IMainMenuView listener)
        {
            _mainMenuListener = listener;
            Show();
            LogOpenAnalytics();
        }

        protected virtual void Init(IGameLoop gameLoopListener, IMainMenuView mainMenuListener)
        {
            _listener = gameLoopListener;
            _mainMenuListener = mainMenuListener;
            _listener?.AddView(this);
            Show();
            LogOpenAnalytics();
        }
        
        protected virtual void Show()
        {            
            gameObject.SetActive(true);
        }

        protected virtual string GetUIName()
        {
            return UIName;
        }

        protected virtual void PauseView()
        {
            gameObject.SetActive(false);
        }
        
        #endregion

        #region Public Methods/Properties
        
        public  virtual void ResumeView()
        {
            gameObject.SetActive(true);
        }

        public enum UIViewAction
        {
            open,
            button_press,
            button_press_close,
        }
        
        public virtual void Hide(bool resumeGameplay = true)
        {
            Close(resumeGameplay);
            Destroy(gameObject);
        }
        
        public virtual void Close(bool resumeGameplay = true)
        {
            if (!CanOverrideAnalytics)
            {
                LogCloseAnalytics();
            }
            _listener?.CloseView(this, resumeGameplay);
            _mainMenuListener?.ViewClosed();
            gameObject.SetActive(false);
        }
        
        #endregion

        #region Analytics

        protected void LogUIInteraction(string uiName, string uiAction, string placement, string uiType,
            Dictionary<string, object> additionalData = null)
        {
            AnalyticsSystem.OnUIInteraction?.Invoke(uiName, uiAction, placement, uiType, additionalData);
        }
        
        protected void LogCloseAnalytics(Dictionary<string, object> additionalData = null)
        {
            LogUIInteraction(GetUIName(), UIViewAction.button_press_close.ToString(), GetUIName(), "popup", additionalData);
        }
        
        protected void LogOpenAnalytics(Dictionary<string, object> additionalData = null)
        {
            LogUIInteraction(GetUIName(), UIViewAction.open.ToString(), GetUIName(), "popup", additionalData);
        }

        #endregion
    }
}