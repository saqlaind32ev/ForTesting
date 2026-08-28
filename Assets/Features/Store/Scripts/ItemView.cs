using UnityEngine;
using System;

using TMPro;
using UnityEngine.UI;

namespace Monetization
{
    public class ItemView : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI TitleText;
        [SerializeField] private TextMeshProUGUI PriceText;
        [SerializeField] protected RectTransform ContainerRect;
        [SerializeField] protected Button PurchaseButton;

        [NonSerialized] public int Index;

        #region Protected Variables

        protected IStoreItem _purchase;
        protected StoreIAPItem _iapItem;
        protected ISectionView _section;
        protected StoreOpenSource _openSource;

        #endregion

        #region Properties

        public StoreIAPItem IAPItem => _iapItem;

        #endregion

        #region Public Functions

        public void Init(StoreIAPItem iapItem, IStoreItem purchase, ISectionView section, StoreOpenSource openSource, int index)
        {
            _iapItem = iapItem;
            _section = section;
            _purchase = purchase;
            _openSource = openSource;
            Index = index;
            
            TitleText.text = GetTitleText();
            PriceText.text = GetPriceText();
        }
        
        #endregion
        
        #region Public Virtual Functions
        
        public virtual void Remove()
        {
            _section.RemoveItem(this);
        }

        #endregion

        #region Button Callbacks

        protected virtual void OnClick()
        {
            var itemName = _iapItem.Title.ToLower().Replace(" ", "_");
            _purchase?.PurchaseItem(this, _iapItem, itemName, 1);
        }

        #endregion
        
        #region Private Functions

        private string GetPriceText()
        {
            var currencyType = _iapItem.CurrencyType;
            switch (currencyType)
            {
                case StoreCurrencyType.Hard:
                    return _iapItem.GetLocalizePrice();
                default:
                    return "Free";
            }
        }

        private string GetTitleText()
        {
            return _iapItem.Title;
        }
        
        #endregion
    }
}