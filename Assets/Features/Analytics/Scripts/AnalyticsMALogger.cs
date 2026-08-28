using System;
using System.Collections.Generic;

using UnityEngine;

using Mindstorm.Analytics;
using Mindstorm.IAPValidation;

namespace Analytics
{
    [CreateAssetMenu(fileName = "AnalyticsMALogger", menuName = "Analytics/AnalyticsMALogger")]
    public class AnalyticsMALogger : ScriptableObject
    {
        private string IAPRevenueAdjustToken
        {
            get
            {
#if UNITY_ANDROID
                return IAPRevenueAdjustTokenAndroid;
#else
                return IAPRevenueAdjustTokenIOS;
#endif
            }
        }

        [SerializeField] private string IAPRevenueAdjustTokenAndroid;
        [SerializeField] private string IAPRevenueAdjustTokenIOS;
        
        #region Gameplay Events

        public void LogGameStarted()
        {
            MA.GameStarted(GetCommonParameters());
        }
        public void LogGameEnded()
        {
            MA.GameEnded(GetCommonParameters());
        }
        
        public void LogSessionQuit()
        {
            MA.LogSessionQuit();
        }

        public void LogSessionResumed()
        {
            MA.LogSessionResumed();
        }

        public void LogSessionStarted()
        {
            MA.LogSessionStarted();
        }

        public void LogProgressionStep(string progressionType, string state, string progressionId, int progressionValue, int maxLevelAchieved, int progressionAttempts, Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            MA.Progression(ProgressionState.Step, progressionType, progressionId, progressionValue, 0, progressionAttempts, maxLevelAchieved, state, additionalData: additionalData);;
        }
        
        public void LogProgressionFailed(string progressionType,string progressionId, int progressionValue, int maxLevelAchieved, int progressionAttempts, Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            MA.Progression(ProgressionState.Failed, progressionType, progressionId, progressionValue, 0, progressionAttempts, maxLevelAchieved, failReason: "out_of_slots", additionalData: additionalData);;
        }
        
        public void LogProgressionAbandoned(string progressionType,string progressionId, int progressionValue, int maxLevelAchieved, int progressionAttempts,string reason, Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            MA.Progression(ProgressionState.Abandoned, progressionType, progressionId, progressionValue, 0, progressionAttempts, maxLevelAchieved, failReason:reason, additionalData: additionalData);;
        }
        
        public void LogProgressionStarted(ProgressionType progressionType, string progressionId, int progressionValue, int maxLevelAchieved, int progressionAttempts, Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            MA.Progression(ProgressionState.Started, progressionType.ToString(), progressionId, progressionValue, 0, progressionAttempts, maxLevelAchieved, additionalData: additionalData); ;
        }

        public void LogProgressionCompleted(string progressionType, string progressionId, int progressionValue, int progressionAttempts, int maxLevelAchieved, RewardItem[] levelupRewards, Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            Reward reward = null;

            if (levelupRewards != null)
            {
                var product = new Product();
                foreach (var levelReward in levelupRewards)
                {
                    var itemType = levelReward.Type;
                    product.AddItem(itemType, itemType, 1);
                }
                reward = new Reward("spawned_reward", product);
            }

            MA.Progression(ProgressionState.Completed,progressionType, progressionId, progressionValue, 0, progressionAttempts, maxLevelAchieved, reward: reward, additionalData: additionalData);
        }
        
        public void LogGameInteraction(string interactionType, float dropPosition)
        {
            Dictionary<string, object> additionalData = new Dictionary<string, object>();
            additionalData.Add("drop_position", dropPosition);
            additionalData.Add("star_count", -1);
            AddCommonParameter(ref additionalData);
            MA.GameInteraction(interactionType, additionalData);
        }

        #endregion

        #region Additional Data

        private Dictionary<string, object> GetCommonParameters()
        {
            var lifeTimeStatus = GetLifeTimeParameters();
            var additionalData = new Dictionary<string, object>
            {
                { "app_version", Application.version },
                { "life_time_status" , lifeTimeStatus}
            };

            return additionalData;
        }
        
        private AnalyticsLifetimeGameStatus GetLifeTimeParameters() 
        {
            var lifetimeParameters = new AnalyticsLifetimeGameStatus()
            {

            };

            return lifetimeParameters;
        }

        private void AddCommonParameter(ref Dictionary<string, object> additionalData)
        {
            if (additionalData == null)
                additionalData = new();

            foreach (var parameter in GetCommonParameters())
            {
                additionalData.Add(parameter.Key, parameter.Value);
            }
        }

        #endregion

        #region In App Purchase Events

        public void LogInAppPurchase(
            UnityEngine.Purchasing.Product product,
            float price,
            string shopIntent,
            ReceiptStatus receiptStatus,
            Dictionary<string, object> additionalData = null)
        {
            var productId = product.definition.id;
            var localPrice = (double)product.metadata.localizedPrice;
            var currencyCode = product.metadata.isoCurrencyCode;
            
            AddCommonParameter(ref additionalData);
            additionalData.Add("shop_intent", shopIntent);

            var purchaseData = new PurchaseData()
            {
                AdjustPlatformToken = IAPRevenueAdjustToken,
                LocalCurrencyCode = currencyCode,
                LocalPrice = localPrice,
                ProductID = productId,
                ReceiptStatus = receiptStatus,
                TransactionID = product.transactionID,
                PriceUsd = price,
                PurchaseIntent = productId,
                Receipt = product.receipt,
                HasReceipt = product.hasReceipt,
            };
            
            MA.InAppPurchaseRevenue(purchaseData, additionalData);
        }
        
        public void LogInAppPurchaseStatus(IAPStatus iapStatus, string purchaseIntent, float price,
            string productID,ReceiptStatus receiptStatus, List<RewardItem> rewards, string transactionId, Dictionary<string, object> additionalData = null)
        {
            var productsReceived = GetProductsReceived(rewards);
            var realCurrency = new RealCurrency("USD", price);
            var spendProduct = new Product(null, realCurrency, null);
            var transaction = new Transaction(productID, "Purchase", productsReceived, spendProduct, transactionId);
            AddCommonParameter(ref additionalData);
            MA.InAppPurchaseStatus(transaction, iapStatus, purchaseIntent, productID, receiptStatus, additionalData);
        }
        
        private Product GetProductsReceived(List<RewardItem> rewards)
        {
            if(rewards == null)
                return new Product();
            
            var productsReceived = new Product();
            foreach (var reward in rewards)
            {
                var productName = reward.Type;
                var itemType = productName;
                var quantity = reward.Amount;

                if (reward.IsCoin)
                {
                    VirtualCurrency currency = new VirtualCurrency(productName, "soft", quantity);
                    productsReceived.AddVirtualCurrency(currency);
                }

                productsReceived.AddItem(productName, itemType, quantity);
            }

            return productsReceived;
        }

        #endregion
        
        #region UI Interaction Events

        public void LogUIInteraction(string uiAction, string uiName, string uiLocation, string uiType,
                Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            MA.UiInteraction(uiAction, uiName, uiLocation, uiType, additionalData);
        }

        #endregion

        public void LogPowerUpUsed(string powerUpName, Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            MA.PowerUpUsed(powerUpName,additionalData);
        }

        public void LogEconomyEvent(List<AnalyticsRewardData> rewards, string placement,
            string currencyName, int coinsSpent, string type, Dictionary<string, object> additionalData = null)
        {
            var spentProducts = new Product();
            spentProducts.AddVirtualCurrency(new VirtualCurrency(currencyName, type, coinsSpent));
            var receivedProducts = new Product();
            foreach (var reward in rewards)
            {
                receivedProducts.AddItem(reward.Name, reward.Type, reward.Amount);
            }

            AddCommonParameter(ref additionalData);
            var transaction =  new Transaction(rewards[0].Name, "Economy" , receivedProducts, spentProducts);
            MA.Economy(transaction, additionalData);
        }

        public void ItemCollected(string placement, string itemType, int amount, Dictionary<string, object> additionalData = null)
        {
            AddCommonParameter(ref additionalData);
            Product itemTypeProduct = new Product();
            itemTypeProduct.AddItem(itemType, itemType, amount);
            var reward = new Reward(placement, itemTypeProduct);
            MA.ItemCollected(reward, additionalData);
        }

        public void LogCustomEvent(string eventName)
        {
            MA.CustomEvent(eventName, GetCommonParameters());
        }

        public void LogABCohort(string experimentName, string bucketName)
        {
            MA.AbCohort(experimentName, bucketName);
        }
    }
    
    [Serializable]
    public class AnalyticsLifetimeGameStatus
    {

    }
}