using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;

using Analytics;
using Monetization;
using UM.Ads;

namespace UI
{
    public class RVButton : MonoBehaviour, IFullScreenAd
    {
        [Header("Variables")]
        [SerializeField] private string AnalyticsPlacement;
        [SerializeField] private string UIName;
        
        [Header("UI Refs")]
        [SerializeField] private Button Button;
        
        [Header("Game Objects")]
        [SerializeField] private GameObject ClickedState;
        [SerializeField] private GameObject NotClickedState;
        [SerializeField] private NoInternetView NoInternetView;
        
        [Header("Objects")]
        [SerializeField] private RewardedAd RewardedAd;
        [SerializeField] private AdRewardData RewardedAdData;
        
        #region Private Variables

        private string _analyticsPlacement;
        private Action _callback;
        private List<AdReward> _rewardAd = new List<AdReward>();
        private Coroutine _adLoadingRoutine;
        
        #endregion

        #region Properties

        private bool HasNoInternet => Application.internetReachability == NetworkReachability.NotReachable;

        #endregion

        #region Mono methods

        private void OnEnable()
        {
            Button.onClick.AddListener(ButtonClick);
            
            SetButtonState(true);
        }

        private void OnDisable()
        {
            Button.onClick.RemoveListener(ButtonClick);
        }

        #endregion

        #region Public methods

        public void Init(Action callback)
        {
            _analyticsPlacement = $"{AnalyticsPlacement}";
            _callback = callback;
        }

        public void Init(string placement, Action callback)
        {
            _analyticsPlacement = $"{AnalyticsPlacement}_{placement}";
            _callback = callback;
        }

        public void Init(AdReward adReward, Action callback)
        {
            _analyticsPlacement = $"{AnalyticsPlacement}";
            _rewardAd.Clear();
            _rewardAd.Add(adReward);
            _callback = callback;
        }

        public void Init(List<AdReward> adRewards, Action callback)
        {
            _analyticsPlacement = $"{AnalyticsPlacement}";
            _rewardAd.Clear();
            _rewardAd = adRewards;
            _callback = callback;
        }

        public void Init(string buttonClickPlacement, AdReward adReward, Action callback)
        {
            _analyticsPlacement = $"{buttonClickPlacement}";
            Init(adReward, callback);
        }

        private void ShowRv()
        {
            RewardedAd.SetRewards(_rewardAd);
            if (!RewardedAd.Show(_analyticsPlacement, this))
            {
                StartAdLoadingRoutine();
            }
        }

        #endregion

        #region Private Functions

        private void SetButtonState(bool isActive)
        {
            Button.interactable = isActive;
            NotClickedState.SetActive(isActive);
            ClickedState.SetActive(!isActive);
        }
        
        private void StartAdLoadingRoutine()
        {
            if (_adLoadingRoutine != null) return;

            _adLoadingRoutine = StartCoroutine(AdLoadingCoroutine());
        }

        #endregion

        #region Coroutines

        private IEnumerator AdLoadingCoroutine()
        {
            if (HasNoInternet)
            {
                Instantiate(NoInternetView);
            }
            else
            {
                var timeToWait = new WaitForSeconds(0.25f);
                var timeOutTime = Time.time + 5;

                while (timeOutTime > Time.time)
                {
                    RewardedAd.SetRewards(_rewardAd);
                    if (RewardedAd.Show(_analyticsPlacement, this))
                    {
                        ShowRv();
                        break;
                    }
                    
                    yield return timeToWait;
                }
            }
            
            _adLoadingRoutine = null;
            SetButtonState(true);
        }

        #endregion

        #region IFullScreenAd interface

        public void AdShown(FullScreenAd sender, bool result, string placement)
        {

        }

        public void AdHidden(FullScreenAd sender, bool result, string placement)
        {
            if (result)
            {
                _callback?.Invoke();
            }
            SetButtonState(true);
        }

        public void OnAdLoaded(FullScreenAd sender, bool result)
        {

        }

        #endregion
        
        #region Button Callbacks
        
        private void ButtonClick()
        {
            SetButtonState(false);
            ShowRv();
            
            if (!string.IsNullOrEmpty(_analyticsPlacement))
                AnalyticsSystem.OnUIInteraction?.Invoke(UIName, UIView.UIViewAction.button_press.ToString(), _analyticsPlacement, "button", null);
        }
        
        #endregion

    }
}