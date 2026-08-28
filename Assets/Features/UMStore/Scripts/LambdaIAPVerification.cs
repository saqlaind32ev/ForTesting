using System;
using Mindstorm.Variables;

using UnityEngine;
using UnityEngine.Networking;

namespace Mindstorm.Store
{
	[CreateAssetMenu(fileName = "LambdaIAPVerification", menuName = "Store/LambdaIAPVerification")]
	public class LambdaIAPVerification : IAPVerification
	{
        private static readonly string URL = "https://1mua0i7bcf.execute-api.us-east-1.amazonaws.com/Prod/validate/";
		
		[Header("Skip Variables")] 
		[SerializeField] private Int SkipIAPVerificationAndroid;
		[SerializeField] private Int SkipIAPVerificationIOS;
        
		 [Obsolete("Obsolete")]
         public override void VerifyPurchase(IAPRecord iAPRecord)
         {
             IAPRecord = iAPRecord;
            try
            {
                if (!iAPRecord.PurchasedProduct.hasReceipt)
                {
                    PurchaseVerificationListener.PurchaseVerificationUnknown(IAPRecord);
                    return;
                }
                
                if (CanSkipVerification())
                {
                    PurchaseVerificationListener.PurchaseVerificationSkip(iAPRecord);
                    return;
                }
                
                var requestJson = GetRequestJson(iAPRecord.PurchasedProduct.receipt, iAPRecord.SkuId);
                var request = UnityWebRequest.Post(URL, requestJson);
                request.SendWebRequest().completed += OnRequestCompleted;
                return;
                
                void OnRequestCompleted(AsyncOperation asyncOperation)
                {
                    if (request.responseCode != 200)
                    {
                        PurchaseVerificationListener.PurchaseVerificationUnknown(IAPRecord);
                        return;
                    }

                    var response = JsonUtility.FromJson<IAPServerResponse>(request.downloadHandler.text);
                    
                    if (string.IsNullOrWhiteSpace(response.env))
                    {
                        PurchaseVerificationListener.PurchaseVerificationUnknown(IAPRecord);
                        return;
                    }
                    
                    switch (response.env)
                    {
                        case "live":
                            PurchaseVerificationListener.PurchaseVerificationSuccess(IAPRecord);
                            break;
                        case "test":
                            PurchaseVerificationListener.PurchaseVerificationSuccessOnTest(IAPRecord);
                            break;
                        case "invalid":
                            PurchaseVerificationListener.PurchaseVerificationInvalid(IAPRecord);
                            break;
                        default:
                            PurchaseVerificationListener.PurchaseVerificationUnknown(IAPRecord);
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                PurchaseVerificationListener.PurchaseVerificationFailed(IAPRecord);
                Debug.LogError($"[ERR][MA]{e.Message}");
            }
        }

        #region Private Methods

        private static string GetRequestJson(string receipt, string skuId)
        {
#if UNITY_ANDROID
            return GetAndroidRequestJson(receipt, skuId);
#else
            return GetIOSRequestJson(receipt);
#endif

        }

        private static string GetIOSRequestJson(string receipt)
        {
            var transactionReceipt = JsonUtility.FromJson<TransactionReceipt>(receipt);
            var receiptData = transactionReceipt.Payload;
            var requestJson = "{\"platform\":\"ios\",\"receipt-data\":\"" + receiptData + "\"}";
            return requestJson;
        }

        private static string GetAndroidRequestJson(string receipt, string skuId)
        {
            var transactionReceipt = JsonUtility.FromJson<TransactionReceipt>(receipt);
            var googleReceipt = JsonUtility.FromJson<GooglePlayReceipt>(transactionReceipt.Payload);
            var googleTransactionReceipt = JsonUtility.FromJson<GoogleTransactionReceipt>(googleReceipt.json);

            var purchaseToken = googleTransactionReceipt.purchaseToken;

            var request = new IAPServerRequestAndroid()
            {
                platform = "android",
                packageName = Application.identifier,
                productId = skuId,
                purchaseToken = purchaseToken
            };

            return JsonUtility.ToJson(request);
        }

        private bool CanSkipVerification()
        {
#if UNITY_IOS
            return SkipIAPVerificationIOS.GetValue() == 1;
#endif
#if UNITY_ANDROID
            return SkipIAPVerificationAndroid.GetValue() == 1;
#endif
            return false;
        }
        #endregion
	}
}