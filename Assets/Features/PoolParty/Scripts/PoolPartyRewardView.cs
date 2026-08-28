using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Rewards;
using Monetization;
using Profile;

namespace PoolParty
{
    public class PoolPartyRewardView : PoolPartyPopup
    {
        [Header("RectTransforms")]
        [SerializeField] private RectTransform RewardContainer;
        
        [Header("Cards")]
        [SerializeField] private PoolPartyUserCard UserCard;
        [SerializeField] private PoolPartyUserCard[] EntitiesCard;

        [Header("TextFields")]
        [SerializeField] private TextMeshProUGUI RewardedCoinsAmountText;

        [Header("Buttons")]
        [SerializeField] private Button RewardClaimButton;

        [Header("Objects")]
        [SerializeField] private UserProfile UserProfile;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;
        
        private static PoolPartyRewardView _loadedPrefab;

        private Tween _scaleTween;
        private Action _viewCloseCallback;
        private Action _rewardAnimEndCallback;
        private GameObject _rewardObject;
        
        #region Public Methods/Properties

        public static PoolPartyRewardView Create(Action rewardAnimEndCallback, Action viewCloseCallback)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<PoolPartyRewardView>("PoolPartyRewardView");
            }

            var poolPartyRewardView = Instantiate(_loadedPrefab);
            poolPartyRewardView.Initialize(rewardAnimEndCallback, viewCloseCallback);

            return poolPartyRewardView;
        }
        
        public void OnRewardClaimButtonPressed()
        {
            GiveReward();
        }

        #endregion

        #region Protected Methods/Properties

        protected override void PopupOnEnable()
        {
            base.PopupOnEnable();
            RewardClaimButton.onClick.AddListener(OnRewardClaimButtonPressed);
        }
        
        protected override void PopupOnDisable()
        {
            base.PopupOnDisable();
            _scaleTween?.Kill();
            RewardClaimButton.onClick.RemoveListener(OnRewardClaimButtonPressed);
        }

        protected override void SetupView()
        {
            base.SetupView();

            ApplyTheme();

            RewardedCoinsAmountText.text = $"{PoolPartySystem.TotalRewardAmount / PoolPartySystem.UserCount}";

            int frameId = UserProfile.FrameId;
            int avatarId = UserProfile.AvatarId;
            List<int> unlockedFrameIds = new List<int>(){0};

            UserCard.SetupCard(true);

            int cardsToShow = Mathf.Min(EntitiesCard.Length, PoolPartySystem.UserCount - 1);

            for (int i = 0; i < cardsToShow; i++)
            {
                if (i >= EntitiesCard.Length || i >= PoolPartySystem.Entities.Count) break;

                frameId = PoolPartySystem.Entities[i].FrameID;
                avatarId = PoolPartySystem.Entities[i].AvatarID;
                unlockedFrameIds = PoolPartySystem.Entities[i].UnlockedFrameIds;

                EntitiesCard[i].SetupCard(avatarId, frameId, false, "", unlockedFrameIds);
                EntitiesCard[i].gameObject.SetActive(true);
            }
        }

        protected override void UpdateDescription()
        {
            if (!HasDescription || DescriptionText == null) return;

            DescriptionText.text = $"You are sharing the reward with {PoolPartySystem.UserCount - 1} other winners!";
        }

        #endregion

        #region Private Methods/Properties

        private void Initialize(Action rewardAnimEndCallback, Action viewCloseCallback)
        {
            _viewCloseCallback = viewCloseCallback;
            _rewardAnimEndCallback = rewardAnimEndCallback;
        }

        private void ApplyTheme()
        {
            var theme = PoolPartySystem.GetTheme();

            if (_rewardObject == null)
            {
                _rewardObject = Instantiate(theme.ThemeData.RewardPrefab, RewardContainer);
            }
        }
        
        private void GiveReward()
        {
            PoolPartySystem.DivideEventRewardAmongWinners();

            var rewardOptions = new RewardOptions
            {
                Reward = PoolPartySystem.IAPReward,
                Feature = Feature.PoolParty,
                Placement = "pool_party_complete_reward",
                AnimationType = RewardAnimationType.Economy,
                Callback = OnRewardAnimationComplete
            };
            RewardServiceProvider.RewardManager.GiveReward(rewardOptions);
            
            PoolPartySystem.HasPendingRewards = false;

            OnCloseButtonPressed();
        }

        private void OnRewardAnimationComplete()
        {
            DOVirtual.DelayedCall(0.3f, () => _rewardAnimEndCallback?.Invoke());
        }

        #endregion
        
        #region Button Callbacks
        
        public override void OnCloseButtonPressed()
        {
            base.OnCloseButtonPressed();
            _viewCloseCallback?.Invoke();
        }
        
        #endregion
    }
}