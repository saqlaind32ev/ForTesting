using System;
using System.Linq;
using System.Collections.Generic;

using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Monetization
{
    public class SectionView : MonoBehaviour, ISectionView
    {
        [SerializeField] private ItemView ItemViewPrefab;
        [SerializeField] private RectTransform ItemsContainer;
        [SerializeField] private TextMeshProUGUI SectionTitle;
        
        [NonSerialized] public bool IsInitialized;
        [NonSerialized] public bool IsAutoScrollEnabled;
        
        public UnityEvent OnItemRemove;
        protected SectionData _sectionData;
        protected List<ItemView> _items;

        #region Properties

        public string Title => _sectionData.Title;

        public bool CanShowHeader => _sectionData.ShowTitle;

        public bool HasTime => _sectionData.HasTime;

        public int RemainingTime => _sectionData.RemainingTime;

        public List<ItemView> Items => _items;

        #endregion

        #region Public Functions

        public void Init(SectionData sectionData, IStoreItem purchase, StoreOpenSource openSource)
        {
            _sectionData = sectionData;
            _items = new List<ItemView>();
            SectionTitle.text = GetTitleText();

            for (int i = 0; i < _sectionData.Items.Count; i++)
            {
                var item = _sectionData.Items[i];
                var path = $"StoreCards/{item.StoreCardName}";
                var prefab = Resources.Load<ItemView>(path);

                if (prefab == null)
                {
                    prefab = ItemViewPrefab;
                }

                var itemView = Instantiate(prefab, ItemsContainer);
                itemView.Init(item, purchase, this, openSource, i);

                _items.Add(itemView);
            }

            IsInitialized = true;
        }

        public void Refresh(SectionData sectionData)
        {
            if (sectionData == null)
            {
                _items.ForEach(x => x.Remove());
                return;
            }

            foreach (var item in _items.ToList())
            {
                var itemData = sectionData.Items.FirstOrDefault(x => x == item.IAPItem);
                
                if (itemData == null && item.IAPItem.OfferType != IAPOfferType.CoinPack)
                {
                    item.Remove();
                }
            }
        }

        #endregion

        #region Private Functions

        private string GetTitleText()
        {
            return _sectionData.Title;
        }

        #endregion
        
        #region ISectionView Implementation

        void ISectionView.RemoveItem(ItemView item)
        {
            _items.Remove(item);
            
            if (_items.Count == 0)
            {
                Destroy(gameObject);
            }
            else
            {
                DestroyImmediate(item.gameObject);
                OnItemRemove?.Invoke();
            }
        }
        
        #endregion
    }
}
