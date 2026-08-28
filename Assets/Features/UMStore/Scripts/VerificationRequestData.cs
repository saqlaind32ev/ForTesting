using System;

namespace Mindstorm.Store
{
    [Serializable]
    internal struct IAPServerResponse
    {
        public string env;
        public string platform;
        public string message;
    }

    [Serializable]
    internal struct TransactionReceipt
    {
        public string Store;
        public string TransactionID;
        public string Payload;
    }

    [Serializable]
    internal struct GooglePlayReceipt
    {
        public string json;
        public string signature;
    }

    [Serializable]
    internal struct GoogleTransactionReceipt
    {
        public string purchaseToken;
    }

    [Serializable]
    internal struct IAPServerRequestAndroid
    {
        public string platform;
        public string packageName;
        public string productId;
        public string purchaseToken;
    }
}