using System;
using System.Linq;
using System.Collections.Generic;

using TMPro;
using UnityEngine;
using UnityEngine.UI;

using UI;
using Mindstorm.Store;

namespace Rewards
{
    public class CollectiveRewardsView : UIView
    {
        [SerializeField] private Image HeaderImg;
        [SerializeField] private GameObject TitleGo;
        [SerializeField] private Transform ItemsContainer;
        [SerializeField] private RewardItem RewardItemPrefab;
        [SerializeField] private TextMeshProUGUI TitleTxt;
        [SerializeField] private TextMeshProUGUI DescriptionTxt;
        [SerializeField] private RectTransform HeaderArtContainerRect;

        private bool _hasHeaderArt;
        private Action _closeCallback;
        private List<IAPReward> _rewards;
        private List<RewardItem> _rewardItems;
        private CollectiveRewardsViewData _viewData;

        #region Properties

        public bool HasHeaderArt
        {
            get
            {
                return _hasHeaderArt;
            }
        }

        #endregion

        #region Public Methods

        public void Init(List<IAPReward> rewards, CollectiveRewardsViewData data, Action closeCallback)
        {
            _viewData = data;
            _rewards = rewards;
            _closeCallback = closeCallback;

            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
            
            SetupUI();
        }

        public List<RewardItem> GetRewardItems()
        {
            return _rewardItems;
        }

        #endregion

        #region Private Methods

        private void SetupUI()
        {
            SpawnRewards(_rewards);

            if (!_viewData.CanShowDescription)
            {
                DescriptionTxt.gameObject.SetActive(false);
            }
            else if (!string.IsNullOrWhiteSpace(_viewData.Description))
            {
                DescriptionTxt.text = _viewData.Description;
            }
            else
            {
                DescriptionTxt.text = "We sorted your rewards for you while you were away!";
            }

            if (!string.IsNullOrWhiteSpace(_viewData.Title))
            {
                TitleTxt.text = _viewData.Title;
            }
            else
            {
                TitleTxt.text = "Unclaimed Loot";
            }
            
            TitleGo.SetActive(!HasHeaderArt);
        }

        private void SpawnRewards(List<IAPReward> iAPRewards)
        {
            _rewardItems = new();
            var items = new List<IAPReward>();
            var groupedRewards = iAPRewards.GroupBy(x => x.RewardType);

            foreach (var group in groupedRewards)
            {
                var item = group.First();
                item.SetAmount(group.Sum(x => x.RewardAmount));
                items.Add(item);
            }

            foreach (var reward in items)
            {
                var rewardItem = Instantiate(RewardItemPrefab, ItemsContainer);
                rewardItem.Init(reward);
                rewardItem.transform.localScale = Vector3.zero;
                _rewardItems.Add(rewardItem);
            }
        }

        #endregion

        #region Buttons Callbacks

        public void OnClick()
        {
            Hide();
            _closeCallback?.Invoke();
            GlobalView.UpdateGlobalView(GlobalViewState.Previous, GlobalViewAnimationType.None);
        }

        #endregion
    }
}