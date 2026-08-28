using System;
using DG.Tweening;
using Sounds;
using UnityEngine;
using UnityEngine.UI;

using TMPro;

namespace Monetization
{
    public class SmallGridItemView : ItemView
    {
        [Header("UI Refs")]
        [SerializeField] private TextMeshProUGUI ExtraPercentTxt;
        [SerializeField] private TextMeshProUGUI RewardsText;
        [SerializeField] private Image RewardIcon;
        
        [Header("Objects")]
        [SerializeField] private SoundSystem SoundSystem;
        
        #region Private Variables
        
        private Sequence _buttonPressSequence;
        
        #endregion

        #region Monocalls

        private void Start()
        {
            SetupUI();
        }

        private void OnEnable()
        {
            PurchaseButton.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            PurchaseButton.onClick.RemoveListener(OnClick);
        }

        #endregion

        #region Private Methods

        private void SetupUI()
        {
            RewardIcon.sprite = _iapItem.Icon;
            RewardsText.text = GetRewardAmountText();

            bool hasExtraValue = _iapItem.ExtraValuePct > 0;
            ExtraPercentTxt.gameObject.SetActive(hasExtraValue);
        }

        private string GetRewardAmountText()
        {
            var reward = _iapItem.Rewards[0];
            return reward.RewardAmount.ToString();
        }

        #endregion
    }
}