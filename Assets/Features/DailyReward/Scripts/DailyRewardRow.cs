using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Core.Utils;
using Mindstorm.Store;
using UI;

namespace DailyReward
{
    public class DailyRewardRow : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image RewardImage;
        [SerializeField] private TextMeshProUGUI RewardAmountText;
        [SerializeField] private List<GameObject> CoinGameObjects;
        
        [Header("Free")]
        [SerializeField] private GameObject FreeGameObject;
        [SerializeField] private Button FreeButton;
        [SerializeField] private GameObject FreeRemainingTimeGameObject;
        [SerializeField] private TextMeshProUGUI FreeRemainingTimeText;
        
        [Header("RV")]
        [SerializeField] private GameObject RVGameObject;
        [SerializeField] private RVButton RVButton;
        [SerializeField] private GameObject RVLockedGameObject;
        [SerializeField] private GameObject RVClaimedGameObject;

        private IDailyRewardView _listener;
        private IAPReward _reward;
        private Coroutine _freeTimerCoroutine;

        #region Mono Methods
        
        private void OnEnable()
        {
            FreeButton.onClick.AddListener(OnFreeButtonPressed);
        }

        private void OnDisable()
        {
            FreeButton.onClick.RemoveListener(OnFreeButtonPressed);
            
            StopFreeTimerCoroutine();
        }
        
        #endregion

        #region Public Methods

        public void InitFree(IDailyRewardView listener, IAPReward reward, int coinIndex = 0)
        {
            _listener = listener;
            _reward = reward;
            
            SetupReward(reward, coinIndex);
            SetupFreeState();
        }

        public void InitRV(IDailyRewardView listener, IAPReward reward, DailyRewardRVState rvState, int rvIndex, int coinIndex = 0)
        {
            _listener = listener;
            _reward = reward;
            
            SetupReward(reward, coinIndex);
            SetupRVState(rvState, rvIndex);
        }
        
        #endregion
        
        #region Private Methods

        private void SetupReward(IAPReward reward, int coinIndex)
        {
            if (reward.RewardType.IsCoins)
            {
                coinIndex = Mathf.Clamp(coinIndex, 0, CoinGameObjects.Count - 1);
                CoinGameObjects[coinIndex].SetActive(true);
                RewardImage.enabled = false;
            }
            else
            {
                RewardImage.sprite = reward.RewardType.GetIcon;
            }
            
            RewardAmountText.text = reward.GetRewardAmountText();
        }
        
        private void SetupFreeState()
        {
            FreeGameObject.SetActive(true);
            RVGameObject.SetActive(false);

            var remainingTime = _listener?.GetFreeRewardRemainingTime();
            if (remainingTime > 0)
            {
                FreeButton.gameObject.SetActive(false);
                FreeRemainingTimeGameObject.SetActive(true);
                
                StopFreeTimerCoroutine();
                _freeTimerCoroutine = StartCoroutine(FreeTimerCoroutine());
            }
            else
            {
                FreeButton.gameObject.SetActive(true);
                FreeRemainingTimeGameObject.SetActive(false);
            }
        }

        private void SetupRVState(DailyRewardRVState state, int rvIndex)
        {
            RVGameObject.SetActive(true);
            FreeGameObject.SetActive(false);
            
            RVButton.gameObject.SetActive(state == DailyRewardRVState.Available);
            RVClaimedGameObject.SetActive(state == DailyRewardRVState.Claimed);
            RVLockedGameObject.SetActive(state == DailyRewardRVState.Locked);

            var placement = (rvIndex + 1).ToString();
            RVButton.Init(placement, OnRVButtonPressed);
        }

        private IEnumerator FreeTimerCoroutine()
        {
            var wait = new WaitForSeconds(1);
            var remainingTime = _listener.GetFreeRewardRemainingTime();
            while (remainingTime > 0)
            {
                FreeRemainingTimeText.text = $"{CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime)}";
                yield return wait;
                remainingTime = _listener.GetFreeRewardRemainingTime();
            }
            SetupFreeState();
        }

        private void StopFreeTimerCoroutine()
        {
            if (_freeTimerCoroutine != null)
            {
                StopCoroutine(_freeTimerCoroutine);
                _freeTimerCoroutine = null;
            }
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnFreeButtonPressed()
        {
            _listener?.CollectFreeReward(_reward);
        }

        private void OnRVButtonPressed()
        {
            _listener?.CollectRVReward(_reward);
        }
        
        #endregion
    }

    public enum DailyRewardRVState
    {
        Available,
        Claimed,
        Locked,
    }
}