using UnityEngine;
using UnityEngine.UI;

using TMPro;

using Mindstorm.Store;

namespace Monetization
{
    public class RewardElement : MonoBehaviour
    {
        [SerializeField] private Image RewardImg;
        [SerializeField] private TextMeshProUGUI RewardAmountTxt;

        public void Init(IAPReward iAPReward)
        {
            var rewardType = iAPReward.RewardType;
            var rewardAmount = iAPReward.RewardAmount;
            
            RewardImg.sprite = rewardType.GetIcon;
            if (rewardType.IsLives)
            {
                int livesTime = rewardAmount / 3600;
                RewardAmountTxt.text = livesTime + " H";
            }
            else 
                RewardAmountTxt.text = $"x{rewardAmount}";

            gameObject.SetActive(true);
        }
    }
}