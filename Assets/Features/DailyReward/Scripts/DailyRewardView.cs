using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Utils;
using MainMenu;
using Mindstorm.Store;
using UI;

namespace DailyReward
{
    public class DailyRewardView : UIView, IDailyRewardView
    {
        [Header("References")]
        [SerializeField] private DailyRewardRow FreeRow;
        [SerializeField] private List<DailyRewardRow> RVRows;
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private Button CloseButton;

        [Header("Objects")]
        [SerializeField] private DailyRewardSystem DailyRewardSystem;

        private static DailyRewardView _loadedPrefab;
        private IMainMenuView _listener;
        private Coroutine _rvTimerCoroutine;

        #region Mono Methods
        
        private void OnEnable()
        {
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }

        private void OnDisable()
        {
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            
            StopRVTimerCoroutine();
        }
        
        #endregion
        
        #region Public Methods

        public static DailyRewardView Create(IMainMenuView listener)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<DailyRewardView>("DailyRewardView");
            }
            
            var dailyRewardView = Instantiate(_loadedPrefab);
            dailyRewardView.Init(listener);
            
            return dailyRewardView;
        }
        
        #endregion
        
        #region Private Methods

        private void Init(IMainMenuView listener)
        {
            _listener = listener;
            _listener?.ViewOpened(this);
            
            GlobalView.SetButtonStatus(false);
            SetupFreeRow();
            SetupRVRows();
        }

        private void SetupFreeRow()
        {
            var reward = DailyRewardSystem.FreeReward;
            var iapReward = DailyRewardSystem.GetIAPRewardForRewardData(reward);
            FreeRow.InitFree(this, iapReward);
        }

        private void SetupRVRows()
        {
            var coinIndex = 1;
            var rvIndex = DailyRewardSystem.RVIndex;
            var rvRewards = DailyRewardSystem.RVRewards;
            for (int i = 0; i < RVRows.Count; i++)
            {
                var iapReward = DailyRewardSystem.GetIAPRewardForRewardData(rvRewards[i]);
                var rvRow = RVRows[i];
                var rvState = DailyRewardRVState.Available;
                if (i < rvIndex)
                {
                    rvState = DailyRewardRVState.Claimed;
                }
                else if (i > rvIndex)
                {
                    rvState = DailyRewardRVState.Locked;
                }
                
                rvRow.InitRV(this, iapReward, rvState, i, coinIndex);

                if (iapReward.RewardType.IsCoins)
                {
                    coinIndex++;
                }
            }

            if (rvIndex > 0)
            {
                TimerText.gameObject.SetActive(true);
                StopRVTimerCoroutine();
                _rvTimerCoroutine = StartCoroutine(RVTimerCoroutine());
            }
            else
            {
                TimerText.gameObject.SetActive(false);
            }
        }
        
        private IEnumerator RVTimerCoroutine()
        {
            var wait = new WaitForSeconds(1);
            var remainingTime = DailyRewardSystem.RVRewardRemainingTime;
            while (remainingTime > 0)
            {
                TimerText.text = $"Resets in {CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime)}";
                yield return wait;
                remainingTime = DailyRewardSystem.RVRewardRemainingTime;
            }
            DailyRewardSystem.Reset();
            SetupRVRows();
        }

        private void Close()
        {
            GlobalView.SetButtonStatus(true);
            Hide();
            _listener.RefreshOfferButtons();
            _listener.ViewClosed();
        }
        
        private void StopRVTimerCoroutine()
        {
            if (_rvTimerCoroutine != null)
            {
                StopCoroutine(_rvTimerCoroutine);
                _rvTimerCoroutine = null;
            }
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnCloseButtonPressed()
        {
            Close();
        }
        
        #endregion
        
        #region IDailyRewardView
        
        void IDailyRewardView.CollectFreeReward(IAPReward reward)
        {
            DailyRewardSystem.CollectFreeReward(reward);
            
            if (DailyRewardSystem.RemainingRewardsCount <= 0)
            {
                Close();
            }
            else
            {
                SetupFreeRow();
            }
        }
        
        void IDailyRewardView.CollectRVReward(IAPReward reward)
        {
            DailyRewardSystem.CollectRVReward(reward);
            
            if (DailyRewardSystem.RemainingRewardsCount <= 0)
            {
                Close();
            }
            else
            {
                SetupRVRows();
            }
        }

        int IDailyRewardView.GetFreeRewardRemainingTime()
        {
            return DailyRewardSystem.FreeRewardRemainingTime;
        }
        
        #endregion
    }
}