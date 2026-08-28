using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using Analytics;
using Mindstorm.Analytics;
using Mindstorm.IAPValidation;
using Mindstorm.ServerTime;
using UnityEngine;
using UnityEngine.Purchasing;

using Mindstorm.Variables;
using Product = UnityEngine.Purchasing.Product;

namespace Mindstorm.Store
{
    [CreateAssetMenu(fileName = "IAPStore", menuName = "Store/IAP Store")]
    public class IAPStore : ScriptableObject, IStoreListener, IIAPStoreContext
    {
        #region Events

        public delegate void IAPPurchasedHandlerWithStatus(string productID, string transactionID, string itemName, float price, IAPRecordStatus status, List<IAPReward> rewards);
        public static event IAPPurchasedHandlerWithStatus IAPPurchasedEvent;

        public delegate void IAPStoreEvent();
        public static event IAPStoreEvent PurchaseStarted;
        public static event IAPStoreEvent PurchaseSucceed;
        public static event IAPStoreEvent PurchaseFailed;

        #endregion

        [Header("Variables")]
        [SerializeField] private DBInt Coins;

        [Header("Objects")] 
        [SerializeField] private ServerTimeSystem ServerTimeSystem;
        
        [Header("Store Configuration")]
        [SerializeField] private FakeStoreUIMode FakeStoreUIMode;
        [SerializeField] public List<IAPItem> IAPItems;
        [SerializeField] private IAPRecordBook IAPRecordBook;
        
        [Header("Variables")]
        [SerializeField] private DBFloat TotalSpending;
        [SerializeField] private DBFloat CurrentLevelTotalIAPRevenue;
        [SerializeField] private DBBool RemoveAds;
        [SerializeField] private DBBool PremiumUser;
        
        [NonSerialized] private ConfigurationBuilder _configurationBuilder;
        [NonSerialized] private StandardPurchasingModule _purchasingModule;
        [NonSerialized] private IStoreController _storeController;
        [NonSerialized] private IExtensionProvider _extensionProvider;
        [NonSerialized] private IItemPurchase _purchaseListener;

        [NonSerialized] private IAPItem _purchasingItem;
        [NonSerialized] private Action<bool> _restoreCallback;
        [NonSerialized] private IAPRecord _iAPRecord;

        #region Public Properties/Methods

        public bool IAPInProgress => _purchaseListener != null;
        public bool IsInitialized => _storeController != null && _extensionProvider != null;
        
        public void Initialize(Action<bool> purchaseRestoreCallback)
        {
            _restoreCallback = purchaseRestoreCallback;
            IAPRecordBook.Load();
            SetupStoreConfigurationBuilder();

            if (!IsInitialized)
            {
                UnityPurchasing.Initialize(this, _configurationBuilder);
            }
        }
        
        public bool PurcahseItem(IAPItem item, IItemPurchase purchaseListener)
        {
            if (!IsInitialized)
            {
                UnityPurchasing.Initialize(this, _configurationBuilder);
            }
            if (!IsInitialized) return false;
            
            var result = PurchaseItemWithId(item.SKU, purchaseListener);

            if (result)
            {
                _purchasingItem = item;
                PurchaseStarted?.Invoke();
            }

            return result;
        }
        
        public IAPItem GetIAPItem(string id)
        {
            return IAPItems.FirstOrDefault(x => x.SKU == id);
        }
        
        public bool PurchaseItemWithId(string id, IItemPurchase purchaseListener)
        {
            if (!IsInitialized) return false;
            if (_purchaseListener != null) return false;

            _purchaseListener = purchaseListener;
            _storeController.InitiatePurchase(id);

            return true;
        }
        
        private void SetupStoreConfigurationBuilder()
        {
            if (_configurationBuilder == null)
            {
                _purchasingModule = StandardPurchasingModule.Instance();
                _purchasingModule.useFakeStoreUIMode = FakeStoreUIMode;

                _configurationBuilder = ConfigurationBuilder.Instance(_purchasingModule);
                _configurationBuilder.AddProducts(IAPItems.Select(x => x.ProductDefinition));
            }
        }
        
        public void ForcePurchaseFail()
        {
            PurchaseFailed?.Invoke();
            _purchaseListener?.PurchaseFail(GetIAPItem(_purchasingItem.Product.definition.id));
            _purchaseListener = null;
        }
        
        private void RestorePurchases(Action<bool> callback)
        {
            if (_restoreCallback == null)
                _restoreCallback = callback;

            if (_extensionProvider == null)
            {
                callback?.Invoke(false);
                return;
            }

            switch (Application.platform)
            {
                case RuntimePlatform.IPhonePlayer:
                case RuntimePlatform.OSXPlayer:
                case RuntimePlatform.tvOS:
                {
                    var provider = _extensionProvider.GetExtension<IAppleExtensions>();
                    if (provider != null)
                    {
                        provider.RestoreTransactions(OnTransactionsRestored);
                    }
                    else
                    {
                        callback?.Invoke(false);
                    }
                    break;
                }
                case RuntimePlatform.Android:
                {
                    var provider = _extensionProvider.GetExtension<IGooglePlayStoreExtensions>();
                    if (provider != null)
                    {
                        provider.RestoreTransactions(OnTransactionsRestored);
                    }
                    else
                    {
                        callback?.Invoke(false);
                    }
                    break;
                }
                default:
                    break;
            }
        }
        
        #endregion

        #region Private Methods

       private void AssignProductsToItems()
        {
            for (int i = 0; i < IAPItems.Count; i++)
            {
                var item = IAPItems[i];
                item.Product = _storeController.products.WithID(item.SKU);
            }
        }
        
        private void SkipVerification(IAPRecord iAPRecord)
        {
            IAPRecordBook.UpdateRecordStatus(iAPRecord, IAPRecordStatus.SkippedVerification);
            ReportPurchaseSuccess(iAPRecord, ReceiptStatus.Sandbox);
        }
        
        
        private void OnTransactionsRestored(bool success, string message)
        {
            _restoreCallback?.Invoke(success);
            _restoreCallback = null;
        }

        private void ReportPurchaseSuccess(IAPRecord iAPRecord, ReceiptStatus status)
        {
            ReportToAnalyticsSystem(iAPRecord, status);
            UpdateVariables(iAPRecord);
            PostPurchaseSuccess(_iAPRecord);
        }
        
        private void PostPurchaseSuccess(IAPRecord iAPRecord)
        {
            try
            {
                IAPRecordBook.UpdateRecordStatus(iAPRecord, IAPRecordStatus.RewardClaimed);
                PurchaseSucceed?.Invoke();

                var iapItem = GetIAPItem(iAPRecord.SkuId);
                _purchaseListener?.PurchaseSuccess(iapItem);
            }
            catch (Exception e)
            {
                Debug.LogError($"[ERR][IAP][PostPurchase] SKU:{iAPRecord.SkuId} ErrorMessage:{e.Message} StackTrace:{e.StackTrace}");
            }
            finally
            {
                _purchaseListener = null;
            }
        }

        private void ReportToAnalyticsSystem(IAPRecord iAPRecord, ReceiptStatus status)
        {
            try
            {
                if (_purchaseListener != null)
                {
                    var product = iAPRecord.PurchasedProduct;
                    var productID = product.definition.id;
                    var transactionID = product.transactionID;
                    var iapItem = GetIAPItem(productID);
                    var price = iapItem.Price;
                    string intent = "purchase";

                    if (status == ReceiptStatus.Success)
                    {
                        AnalyticsSystem.OnInAppPurchase?.Invoke(product,price, intent, status);
                    }

                    AnalyticsSystem.OnInAppPurchaseStatus?.Invoke(IAPStatus.Completed, intent, price, productID,
                        status, iapItem.GetAnalyticsRewardItems(), transactionID);
                    IAPPurchasedEvent?.Invoke(productID, transactionID, iapItem.Title, price, iAPRecord.RecordStatus, iapItem.Rewards);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[ERR][IAP] SKU:{iAPRecord.SkuId} ErrorMessage:{e.Message}");
            }
        }
        
        #endregion

        #region IStoreListener

        void IStoreListener.OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _storeController = controller;
            _extensionProvider = extensions;

            AssignProductsToItems();

            //pending purchases are not working commenting out.
            
            // List<IAPRecord> pendingPurchaseRecords = IAPRecordBook.GetPendingRecords();
            // if (pendingPurchaseRecords != null && pendingPurchaseRecords.Count > 0)
            // {
            //     SkipVerification(pendingPurchaseRecords[0]);
            // }

            RestorePurchases(null);
        }

        void IStoreListener.OnInitializeFailed(InitializationFailureReason error, string message)
        {

        }

        void IStoreListener.OnInitializeFailed(InitializationFailureReason error)
        {

        }

        void IStoreListener.OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            if (failureReason == PurchaseFailureReason.DuplicateTransaction)
            {
                var prod = GetIAPItem(product.definition.id);
                PurchaseSucceed?.Invoke();
                _purchaseListener?.PurchaseSuccess(prod);
            }
            else
            {
                PurchaseFailed?.Invoke();
                _purchaseListener?.PurchaseFail(GetIAPItem(product.definition.id));
            }

            _purchaseListener = null;
        }

        PurchaseProcessingResult IStoreListener.ProcessPurchase(PurchaseEventArgs purchaseEvent)
        {
            IAPRecordBook.Load();

            var sku = purchaseEvent.purchasedProduct.definition.id;
            _iAPRecord = null;
            if (_purchaseListener == null)
            {
                IAPRecordBook.CleanupForRecord(sku);
                _iAPRecord = IAPRecordBook.GetIAPRecord(sku);
                if (_iAPRecord != null)
                {
                    _iAPRecord.PurchasedProduct = purchaseEvent.purchasedProduct;
                }
                
                if (purchaseEvent.purchasedProduct.definition.type != ProductType.Consumable)
                {
                    RemoveAds.SetValue(true);
                    UpdateVariables(_iAPRecord);
                    IAPRecordBook.UpdateRecordStatus(_iAPRecord, IAPRecordStatus.RewardClaimed);
                    return PurchaseProcessingResult.Complete;
                }
            }

            if (_iAPRecord == null)
            {
                _iAPRecord = new IAPRecord(purchaseEvent, this);
                IAPRecordBook.AddRecord(_iAPRecord);
            }
            
#if !UNITY_EDITOR
            if (_purchaseListener != null)
            {
                IAPRecordBook.UpdateRecordStatus(_iAPRecord, IAPRecordStatus.PendingVerification);
                Mindstorm.IAPValidation.IAPVerification.VerifyPurchase(purchaseEvent.purchasedProduct.hasReceipt, purchaseEvent.purchasedProduct.receipt, sku, OnIapVerification);
            }
            else
            {
                SkipVerification(_iAPRecord);
            }
#else
            SkipVerification(_iAPRecord);
#endif

            return PurchaseProcessingResult.Complete;
        }
        
        private void UpdateVariables(IAPRecord iAPRecord)
        {
            if (iAPRecord == null)
            {
                Debug.Log($"[ERR][IAP] iAPRecord is null");
                return;
            }

            var IAPItem = GetIAPItem(iAPRecord.SkuId);
            if (IAPItem == null)
            {
                Debug.LogError($"[ERR][IAP] IAPItem with SKU:{iAPRecord.SkuId} not found.");
                return;
            }

            if (PremiumUser != null
                && (iAPRecord.RecordStatus == IAPRecordStatus.Valid
                    || iAPRecord.RecordStatus == IAPRecordStatus.Test
                    || iAPRecord.RecordStatus == IAPRecordStatus.SkippedVerification))
            {
                PremiumUser.SetValue(true);
            }

            if (_purchaseListener != null && iAPRecord.RecordStatus == IAPRecordStatus.Valid)
            {
                TotalSpending.ApplyChange(IAPItem.Price);
                CurrentLevelTotalIAPRevenue.ApplyChange(IAPItem.Price);
            }
        }
        
        #endregion

        #region IPurchaseVerification

        private void PurchaseVerificationSuccess()
        {
            IAPRecordBook.UpdateRecordStatus(_iAPRecord, IAPRecordStatus.Valid);
            ReportPurchaseSuccess(_iAPRecord, ReceiptStatus.Success);
        }

        private void PurchaseVerificationInvalid()
        {
            ReportToAnalyticsInvalid(_iAPRecord, ReceiptStatus.Invalid);
            IAPRecordBook.UpdateRecordStatus(_iAPRecord, IAPRecordStatus.Invalid);
            _purchaseListener?.PurchaseFail(GetIAPItem(_iAPRecord.SkuId));
            _purchaseListener = null;
            PurchaseFailed?.Invoke();
        }

        private void PurchaseVerificationSuccessOnTest()
        {
            IAPRecordBook.UpdateRecordStatus(_iAPRecord, IAPRecordStatus.Test);
            ReportPurchaseSuccess(_iAPRecord, ReceiptStatus.Sandbox);
        }

        private void PurchaseVerificationUnknown()
        {
            IAPRecordBook.UpdateRecordStatus(_iAPRecord, IAPRecordStatus.Unknown);
            ReportPurchaseSuccess(_iAPRecord, ReceiptStatus.Unknown);
        }

        private void PurchaseVerificationFailed()
        {
            IAPRecordBook.UpdateRecordStatus(_iAPRecord, IAPRecordStatus.FailedServerCall);
            ReportPurchaseSuccess(_iAPRecord, ReceiptStatus.Failure);
            _purchaseListener?.PurchaseFail(GetIAPItem(_iAPRecord.SkuId));
            _purchaseListener = null;
        }
        
        #endregion

        #region IIAPStoreContext

        string IIAPStoreContext.GetCurrentTime()
        {
            return ServerTimeSystem.GetCurrenTime().ToString(CultureInfo.InvariantCulture);
        }

        int IIAPStoreContext.GetCoinBalance()
        {
            return Coins.GetValue();
        }

        #endregion
        
        private void OnIapVerification(ReceiptStatus status)
        {
            switch (status)
            {
                case ReceiptStatus.Success:
                    PurchaseVerificationSuccess();
                    break;
                case ReceiptStatus.Invalid:
                    PurchaseVerificationInvalid();
                    break;
                case ReceiptStatus.Sandbox:
                    PurchaseVerificationSuccessOnTest();
                    break;
                case ReceiptStatus.Unknown:
                    PurchaseVerificationUnknown();
                    break;
                case ReceiptStatus.Failure:
                    PurchaseVerificationFailed();
                    break;
                default:
                    PurchaseVerificationUnknown();
                    break;
            }
        }
        
        private void ReportToAnalyticsInvalid(IAPRecord iAPRecord, ReceiptStatus status)
        {
            try
            {
                if (_purchaseListener != null)
                {
                    var product = iAPRecord.PurchasedProduct;
                    var productID = product.definition.id;
                    var transactionID = product.transactionID;
                    var iapItem = GetIAPItem(productID);
                    var price = 0; //since it's invalid, we report 0 price
                    string intent = "purchase";

                    AnalyticsSystem.OnInAppPurchaseStatus?.Invoke(IAPStatus.Completed, intent, price, productID,
                        status, iapItem.GetAnalyticsRewardItems(), transactionID);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[ERR][IAP] SKU:{iAPRecord.SkuId} ErrorMessage:{e.Message}");
            }
        }

    }
}