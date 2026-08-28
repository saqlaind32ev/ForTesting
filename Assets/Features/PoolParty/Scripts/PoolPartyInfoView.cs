using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PoolParty
{
    public class PoolPartyInfoView : PoolPartyPopup
    {
        private static PoolPartyInfoView _loadedPrefab;

        [Header("References")]
        [SerializeField] private RectTransform RewardContainer;
        [SerializeField] private Image TitleImage;
        [SerializeField] private Button CloseButton;
        [SerializeField] private TextMeshProUGUI Item3Text;

        private Action _viewCloseCallback;
        private GameObject _rewardObject;
        
        #region Override Methods

        protected override void PopupOnEnable()
        {
            base.PopupOnEnable();
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }
        
        protected override void PopupOnDisable()
        {
            base.PopupOnDisable();
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
        }
        
        #endregion
        
        #region Public Methods

        public static PoolPartyInfoView Create(Action closeCallback)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<PoolPartyInfoView>("PoolPartyInfoView");
            }

            var poolPartyInfoView = Instantiate(_loadedPrefab);
            poolPartyInfoView.Initialize(closeCallback);

            return poolPartyInfoView;
        }

        #endregion

        #region Protected Methods

        public override void OnCloseButtonPressed()
        {
            base.OnCloseButtonPressed();
            _viewCloseCallback?.Invoke();
        }

        #endregion

        #region Private Methods

        private void Initialize(Action closeCallback)
        {
            _viewCloseCallback = closeCallback;

            Item3Text.text = $"Win your share of\n{PoolPartySystem.TotalRewardAmount} coins!";
            
            ApplyTheme();
        }

        private void ApplyTheme()
        {
            var theme = PoolPartySystem.GetTheme();

            TitleImage.sprite = theme.ThemeData.TitleSprite;

            if (_rewardObject == null)
            {
                _rewardObject = Instantiate(theme.ThemeData.RewardPrefab, RewardContainer);
            }
        }

        #endregion
    }
}