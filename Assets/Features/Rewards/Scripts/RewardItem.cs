using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

using Core.Utils;
using Mindstorm.Store;

namespace Rewards
{
    public class RewardItem : MonoBehaviour
    {
        [SerializeField] private Image RewardImg;
        [SerializeField] private TextMeshProUGUI AmountText;
        [SerializeField] private RectTransform RectTransform;

        [NonSerialized] private IAPReward _iAPReward;

        public RectTransform Rect
        {
            get
            {
                return RectTransform;
            }
        }

        public IAPReward Reward
        {
            get
            {
                return _iAPReward;
            }
        }

        public void Init(IAPReward reward)
        {
            _iAPReward = reward;

            var rewardType = reward.RewardType;
            Init(rewardType.GetIcon, reward.RewardAmount, rewardType.IsTimeBasedReward);
        }

        public void Init(Sprite icon, int amount, bool isTimeBased)
        {
            RewardImg.sprite = icon;
            AmountText.text = isTimeBased ? CustomUtilities.TimeFromSecondsSingleLetter(amount) : $"x{amount}";
        }
    }
}