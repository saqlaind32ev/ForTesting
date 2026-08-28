using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

using Mindstorm.Store;
using Mindstorm.Variables;
using Sirenix.OdinInspector;
using UI;
using String = Mindstorm.Variables.String;
using LiveOps;
using StarterPack;

namespace Monetization
{
    // [CreateAssetMenu(fileName = "StoreSystem", menuName = "Store/StoreSystem")]
    public class StoreSystem : ScriptableObject, IStoreView
    {
        [Header("Objects")]
        [SerializeField] private StoreConfig MainStoreConfig;
        [SerializeField] private StarterPackSystem StarterPackSystem;

        [Header("Variables")]
        [SerializeField] private DBBool RemoveAds;
        [SerializeField] private String PurchaseIntent;
        
        #region Private Variables

        [NonSerialized] private bool _isInitialised = false;
        [NonSerialized] private List<StoreIAPItem> _allIAPItems;
        [NonSerialized] private Action _purchaseSuccessCallback;
        [NonSerialized] private List<IAPRewardType> _allRewardTypes;
        private StoreOpenSource _currentSource;
        private StoreView _store;
        
        #endregion
        
        #region Properties

        private StoreConfig StoreConfig => MainStoreConfig;
        
        #endregion
        
        #region Private Functions
        
        private void Init()
        {
            _isInitialised = true;
            
            var iAPs = Resources.LoadAll<StoreIAPItem>("IAPs");
            var nonIAPs = Resources.LoadAll<StoreIAPItem>("NonIAPs");
            _allIAPItems = new List<StoreIAPItem>();
            _allIAPItems.AddRange(iAPs);
            _allIAPItems.AddRange(nonIAPs);

            var rewards = Resources.LoadAll<IAPRewardType>("RewardTypes");
            _allRewardTypes = new List<IAPRewardType>();
            _allRewardTypes.AddRange(rewards);
        }

        private List<SectionData> GetSections(StoreOpenSource source)
        {
            List<SectionData> sections = new List<SectionData>();
            var sectionsToUse = StoreConfig.ShopData.MainMenuFullShop;

            for (int i = 0; i < sectionsToUse.Count; i++)
            {
                SectionData section = GetValidSectionData(sectionsToUse[i], source);
                if (section != null)
                {
                    sections.Add(section);
                }
            }

            return sections;
        }

        private SectionData GetValidSectionData(SectionData section, StoreOpenSource source)
        {
            List<StoreIAPItem> items = GetItemsForSection(section, source);

            if (items.Count > 0)
            {
                return new SectionData(section.Title, section.ShowTitle, section.Type, items);
            }

            return null;
        }

        private List<StoreIAPItem> GetItemsForSection(SectionData section, StoreOpenSource source)
        {
            var items = new List<StoreIAPItem>();

            for (int j = 0; j < section.ItemIds.Count; j++)
            {
                var title = section.ItemIds[j];
                var item = GetIAPItem(title, source);

                if (item == null)
                {
                    continue;
                }
                
                if (item.OfferType == IAPOfferType.StarterPack && !StarterPackSystem.IsAvailable)
                {
                    continue;
                }

                if (item.OfferType == IAPOfferType.NoAds && RemoveAds.GetValue())
                {
                    continue;
                }

                items.Add(item);
            }
            return items;
        }

        private StoreIAPItem GetIAPItem(string itemTitle, StoreOpenSource source)
        {
            var data = StoreConfig.ShopData.AllItems.Find(x => x.Title == itemTitle);
            if (data == null || (data.Source != StoreOpenSource.MainMenu && data.Source != source))
            {
                return null;
            }

            return GetValidIAPItem(data, source);
        }

        private StoreIAPItem GetValidIAPItem(StoreViewItemData data, StoreOpenSource source)
        {
            var item = _allIAPItems.Where(x => x.SKU == data.Sku).FirstOrDefault();
            if (item == null) 
            {
                return null;
            }

            bool isAvailable = false;
            switch(item.OfferType)
            {
                case IAPOfferType.CoinPack:
                case IAPOfferType.ShopBundle:
                case IAPOfferType.OfferCard:
                    UpdateItem(item, data);
                    break;
            }

            return item;
        }

        private void UpdateItem(StoreIAPItem iAPItem, StoreViewItemData itemData)
        {
            iAPItem.Title = itemData.Title;
            iAPItem.ExtraValuePct = itemData.ExtraValueTag;
            iAPItem.DealType = itemData.DealType;
            
            if (itemData.Rewards != null && itemData.Rewards.Length > 0)
            {
                UpdateRewards(iAPItem, itemData.Rewards);
            }
        }

        private void UpdateRewards(IAPItem iap, StoreItemReward[] rewards)
        {
            iap.Rewards = new List<IAPReward>();
            foreach (var reward in rewards)
            {
                var r = IAPRewardFromStoreItemReward(reward);
                if (r != null)
                {
                    iap.Rewards.Add(r);
                }
            }
        }

        private IAPReward IAPRewardFromStoreItemReward(StoreItemReward reward)
        {
            var type = RewardTypeForString(reward.Type);
            if (type != null)
            {
                int amount = reward.Amount;
                return new IAPReward(amount, type);
            }

            return null;
        }

        private IAPRewardType RewardTypeForString(string name) 
        {
            return _allRewardTypes.Where(x => x.name == name).FirstOrDefault();
        }
        
        #endregion
        
        #region Public Functions

        [Button]
        public UIView ShowStore(StoreOpenSource source, Action purchaseSuccessCallback, Action viewCloseCallback, StoreView store = null)
        {
            if (!_isInitialised) 
            {
                Init();
            }

            SetStoreOpenSource(source);
            _purchaseSuccessCallback = purchaseSuccessCallback;

            _store = _store == null ? StoreView.Create() : _store;
            
            Action starterPackCloseCallback = viewCloseCallback;
            
            viewCloseCallback += () =>
            {
                if (StarterPackSystem.CanShowPopup) StarterPackSystem.CreateStarterPackFSP(null, null, starterPackCloseCallback);
            };
            
            var sections = GetSections(source);
            _store.OpenShop(sections, this, _currentSource, viewCloseCallback);
            
            return _store;
        }

        public void HideStore()
        {
            _purchaseSuccessCallback = null;
            _store.Hide();
        }

        public void SetStoreOpenSource(StoreOpenSource source)
        {
            _currentSource = source;
        }
        
        #endregion
        
        #region IStoreView

        bool IStoreView.PurchaseSuccessful(StoreIAPItem item)
        {
            if (item.OfferType == IAPOfferType.StarterPack) StarterPackSystem.PurchasedOffer();
            if (item.OfferType != IAPOfferType.NoAds) StarterPackSystem.PurchaseIAP();
            
            _purchaseSuccessCallback?.Invoke();
            return true;
        }

        List<SectionData> IStoreView.GetFullShopSections()
        {
            return GetSections(_currentSource);
        }

        List<SectionData> IStoreView.GetCurrentShopSections()
        {
            return GetSections(_currentSource);
        }

        void IStoreView.Closed()
        {
            _purchaseSuccessCallback = null;
        }

        #endregion

        #region Editor

        public static IEnumerable<string> AllItemIdsForEditor;

        private void OnValidate()
        {
            List<string> allItemIdsForEditor = new List<string>();
#if UNITY_EDITOR
            allItemIdsForEditor = MainStoreConfig.ShopData.AllItems.Select(x => x.Title).ToList();
#endif
            AllItemIdsForEditor = allItemIdsForEditor;
        }
        
        #endregion
    }
}