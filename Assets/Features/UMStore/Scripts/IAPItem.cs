using System;
using System.Collections.Generic;
using Analytics;
using UnityEngine;
using UnityEngine.Purchasing;

using Sirenix.OdinInspector;

namespace Mindstorm.Store
{
    [CreateAssetMenu(fileName = "IAPItem", menuName = "Store/IAP Item")]
    [Required]
    public class IAPItem : ScriptableObject
    { 
        [Header("Variables")]
        public string SKU;
        public string Title;
        public float Price = 0;
        public ProductType ProductType;
        public List<IAPReward> Rewards;

        [NonSerialized] public Product Product;
        [NonSerialized] protected ProductDefinition _productDefinition;

        #region Public Methods

        public ProductDefinition ProductDefinition
        {
            get
            {
                _productDefinition ??= new ProductDefinition(SKU, ProductType);
                return _productDefinition;
            }
        }

        public string GetLocalizePrice()
        {
            var productPrice = "$" + Price;
            try
            {
                if (Product != null && Product.metadata != null)
                {
                    productPrice = Product.metadata.isoCurrencyCode + " " + Product.metadata.localizedPrice;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }

            return productPrice;
        }
        
        public List<RewardItem> GetAnalyticsRewardItems()
        {
            List<RewardItem> rewardItems = new List<RewardItem>();
            foreach (var reward in Rewards)
            {
                rewardItems.Add(new RewardItem(reward.RewardType.Name, reward.RewardType.Category.ToString(), reward.RewardAmount,reward.RewardType.IsCoins));
            }
            return rewardItems;
        }

        #endregion
    }
}