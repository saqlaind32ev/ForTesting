using System;

using UnityEngine;
using UnityEngine.Purchasing;

namespace Mindstorm.Store
{
    [Serializable]
    public class IAPRecord
    {
        [Header("Variables")] 
        public string TransactionID;
        public string SkuId;
        public string Status;
        public string Time;
        public int CoinBalance;
        public IAPRecordStatus RecordStatus;

        [NonSerialized] public Product PurchasedProduct;

        #region Public Methods/Properties

        public bool IsValid => !string.IsNullOrEmpty(SkuId) && !string.IsNullOrEmpty(TransactionID);
        public bool IsPending => RecordStatus is IAPRecordStatus.Valid or IAPRecordStatus.PendingVerification;
        public IAPRecordStatus StatusEnumFromStr => StatusFromString(Status);

        public IAPRecord(PurchaseEventArgs purchaseEventArgs, IIAPStoreContext context)
        {
            PurchasedProduct = purchaseEventArgs.purchasedProduct;
            TransactionID = PurchasedProduct.transactionID;
            SkuId = PurchasedProduct.definition.id;
            Time = context.GetCurrentTime();
            CoinBalance = context.GetCoinBalance();
            UpdateStatus(IAPRecordStatus.IAPCallbackReceived);
        }

        public IAPRecord(string productID, string transactionID, IIAPStoreContext context)
        {
            PurchasedProduct = null;
            SkuId = productID;
            TransactionID = transactionID;
            RecordStatus = IAPRecordStatus.None;
            Time = context.GetCurrentTime();
            CoinBalance = context.GetCoinBalance();
        }

        public void UpdateStatus(IAPRecordStatus status)
        {
            RecordStatus = status;
            Status = status.ToString();
        }

        #endregion

        #region Private Methods

        static IAPRecordStatus StatusFromString(string status)
        {
            switch (status)
            {
                case "IAPCallbackReceived":
                    return IAPRecordStatus.IAPCallbackReceived;

                case "PendingVerification":
                    return IAPRecordStatus.PendingVerification;

                case "FailedVerification":
                case "Invalid":
                    return IAPRecordStatus.Invalid;

                case "PassedVerification":
                case "Valid":
                    return IAPRecordStatus.Valid;

                case "VerificationSkipped":
                case "SkippedVerification":
                    return IAPRecordStatus.SkippedVerification;

                case "Unknown":
                    return IAPRecordStatus.Unknown;

                case "FailedServerCall":
                    return IAPRecordStatus.FailedServerCall;

                case "RewardClaimed":
                    return IAPRecordStatus.RewardClaimed;
            }

            return IAPRecordStatus.None;
        }

        #endregion

    }

    #region Enum

    public enum IAPRecordStatus
    {
        None,
        IAPCallbackReceived,
        PendingVerification,
        Invalid,
        Valid,
        Test,
        SkippedVerification,
        Unknown,
        FailedServerCall,
        RewardClaimed
    }

    #endregion

}