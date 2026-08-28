using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

using Core.Utils;
using TMPro;

using Mindstorm.Store;

namespace Monetization
{
    public class MainRewardElement : MonoBehaviour
    {
        [Header("UI Refs")]
        [SerializeField] private Image RewardIcon;
        [SerializeField] private TextMeshProUGUI MainRewardTxt;
        [SerializeField] private TextMeshProUGUI NoAdsBoosterTxt;
        [SerializeField] private Transform MainRewardContainer;
        
        [Header("Game Objects")]
        [SerializeField] private GameObject MainRewardTxtGo;
        
        [Header("Main Reward Prefabs")]
        [SerializeField] private GameObject StarterPackPrefab;

        #region Private Variables

        private IAPReward _mainReward;
        private StoreIAPItem _iapItem;

        #endregion

        #region Properties

        private bool IsMainRewardAvailable
        {
            get
            {
                var offerType = _iapItem.OfferType;
                return offerType == IAPOfferType.NoAdsBundle;
            }
        }

        private bool CanShowRewardAmount
        {
            get
            {
                var isIntentBundle = _iapItem.OfferType == IAPOfferType.StarterPack;
                if (isIntentBundle)
                {
                    return false;
                }

                if (_iapItem.OfferType == IAPOfferType.NoAdsBundle)
                {
                    return false;
                }

                return true;
            }
        }

        #endregion

        #region Public Methods

        public IAPReward GetMainReward(StoreIAPItem iAPItem)
        {
            if (_mainReward == null)
            {
                Init(iAPItem);
            }

            return _mainReward;
        }

        #endregion

        #region Private Methods

        private void Init(StoreIAPItem iAPItem)
        {
            _iapItem = iAPItem;

            InitMainReward();
        }

        private void InitMainReward()
        {
            var rewards = _iapItem.Rewards;
            _mainReward = GetMainRewardFromRewards(rewards);

            if (_mainReward == null)
            {
                _mainReward = rewards[0];
            }

            SetupMainRewardUI();
        }

        private IAPReward GetMainRewardFromRewards(List<IAPReward> rewards)
        {
            if (IsMainRewardAvailable)
            {
                var rewardName = GetRewardName();
                return rewards.FirstOrDefault(r => r.RewardType.Name.ToLower().Contains(rewardName));
            }

            return null;
        }

        private string GetRewardName()
        {
            switch (_iapItem.OfferType)
            {
                case IAPOfferType.NoAdsBundle:
                    return "ads";
                default:
                    return string.Empty;
            }
        }

        private void SetupMainRewardUI()
        {
            var hasRewardPrefab = SpawnRewardPrefab() != null;
            
            RewardIcon.gameObject.SetActive(!hasRewardPrefab);
            RewardIcon.sprite = _iapItem.Icon;
            MainRewardTxt.text = CustomUtilities.FormatNumberWithSpaces(_mainReward.RewardAmount);

            var canShowNoAdsBoosterTxt = (_iapItem.OfferType == IAPOfferType.NoAds || _iapItem.OfferType == IAPOfferType.NoAdsBundle) && _iapItem.SKU.Contains("30days");
            NoAdsBoosterTxt.gameObject.SetActive(canShowNoAdsBoosterTxt);
        }

        private GameObject SpawnRewardPrefab()
        {
            GameObject starterPack = null;

            switch (_iapItem.OfferType)
            {
                case IAPOfferType.StarterPack:
                    starterPack = Instantiate(StarterPackPrefab, MainRewardContainer);
                    break;
            }

            return starterPack;
        }

        #endregion
    }
}