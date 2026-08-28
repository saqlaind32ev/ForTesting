using System.Linq;
using System.Collections.Generic;
using UnityEngine;

using Sirenix.OdinInspector;

using Mindstorm.Store;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Monetization
{
    [CreateAssetMenu(fileName = "IAPItem", menuName = "Store/Store IAP Item")]
    public class StoreIAPItem : IAPItem
    {
        public delegate void IAPPurchaseHandler(StoreIAPItem item);
        public static event IAPPurchaseHandler ItemPurchased;
        
        public StoreCurrencyType CurrencyType;
        public StoreItemDealValueType DealType;
        public IAPOfferType OfferType;
        
        [ValueDropdown("@AllStoreCardsForEditor")]
        public string StoreCardName;
        public int ExtraValuePct;
        public Sprite Icon;

        #region Static Fields

        public static IEnumerable<string> AllIAPSkus;
        public static IEnumerable<string> AllStoreCardsForEditor;

        #endregion

        #region Public Functions

        public void Purchased()
        {
            ItemPurchased?.Invoke(this);
        }

        #endregion

        #region Private Functions

        private void OnValidate()
        {
            List<string> skus = new List<string>();
            skus.Add("None");
            List<string> allStoreCardsForEditor = new List<string>();
#if UNITY_EDITOR
            allStoreCardsForEditor = Resources.LoadAll("StoreCards").Select(x => x.name).ToList();

            var guids = AssetDatabase.FindAssets("t:IAPItem");

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                skus.Add(AssetDatabase.LoadAssetAtPath<IAPItem>(path)?.SKU);
            }
#endif
            AllIAPSkus = skus;
            AllStoreCardsForEditor = allStoreCardsForEditor;
        }

        #endregion
    }
}