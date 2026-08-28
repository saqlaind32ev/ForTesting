using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections.Generic;

using System.Linq;
using DG.Tweening;

using Mindstorm.CustomExtensions;
using Mindstorm.Store;
using Rewards;
using UI;

namespace Monetization
{
    public class StoreView : UIView, IStoreItem, IItemPurchase
    {
        [Header("UI Refs")]
        [SerializeField] private Canvas MainCanvas;
        [SerializeField] private ScrollRect ScrollRect;
        [SerializeField] private ContentSizeFitter ContentSizeFitter;
        [SerializeField] private VerticalLayoutGroup VerticalLayoutGroup;
        [SerializeField] private Button CloseButton;
        
        [Header("Rect Transforms")]
        [SerializeField] private RectTransform ScrollViewRect;
        [SerializeField] private RectTransform SectionsContainer;
        [SerializeField] private RectTransform ContainerRect;

        [Header("Game Objects")]
        [SerializeField] private GameObject Overlay;
        [SerializeField] private GameObject DarkBG;
        [SerializeField] private GameObject NormalBG;
        
        [Header("Section View Prefabs")]
        [SerializeField] private SectionView GridSectionPrefab;
        [SerializeField] private SectionView VerticalListSectionPrefab;
        [SerializeField] private SectionView HorizontalPageSectionPrefab;
        [SerializeField] private SectionView LockedHorizontalListSectionPrefab;
        
        [Header("Objects")]
        [SerializeField] private IAPStore IAPStore;
        [SerializeField] private RewardServiceProvider RewardServiceProvider;

        #region Private Variables

        private Action _viewCloseCallback;
        private IStoreView _storeViewListener;
        private StoreOpenSource _storeOpenSource;
        private Coroutine _scrollAnalyticCoroutine;
        private List<SectionView> _sectionViews = new List<SectionView>();
        private static StoreView _loadedPrefab;

        #endregion

        #region Monocalls

        private void OnEnable()
        {
            CloseButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            CloseButton.onClick.RemoveListener(Close);
        }

        #endregion

        #region Public Methods

        public static StoreView Create()
        {
            if (_loadedPrefab == null)
            {
                _loadedPrefab = Instantiate(Resources.Load<StoreView>("StoreView"));
            }
            return _loadedPrefab;
        }

        public void OpenShop(List<SectionData> sections, IStoreView storeViewListener,
            StoreOpenSource openSource, Action viewCloseCallback)
        {
            Init(storeViewListener, openSource, viewCloseCallback);
            SetupUI();
            CreateSections(sections);
            FinalizeUI();
            Show();
        }

        public void DestroySections()
        {
            SlideOut(() =>
            {
                ContainerRect.gameObject.SetActive(false);
                foreach (var sectionView in _sectionViews)
                {
                    Destroy(sectionView.gameObject);
                }
            });
        }
        
        public void Hide()
        {
            _storeViewListener.Closed();
            SlideOut(() => Destroy(gameObject));
        }

        #endregion

        #region Button Callbacks

        private void Close()
        {
            _viewCloseCallback?.Invoke();
            Hide();
        }

        #endregion

        #region Private Methods

        private void Init(IStoreView storeViewListener, StoreOpenSource openSource,
            Action viewCloseCallback)
        {
            _storeOpenSource = openSource;
            _storeViewListener = storeViewListener;
            _viewCloseCallback = viewCloseCallback;
        }

        private void SetupUI()
        {
            MainCanvas.enabled = false;
            ContentSizeFitter.enabled = false;
            VerticalLayoutGroup.enabled = false;
            
            CloseButton.gameObject.SetActive(_storeOpenSource != StoreOpenSource.MainMenu);

            Overlay.SetActive(false);
        }

        private void CreateSections(List<SectionData> sections) 
        {
            foreach (var sectionView in _sectionViews)
            {
                if (sectionView != null)
                {
                    Destroy(sectionView.gameObject);
                }
            }
            _sectionViews.Clear();

            foreach (var section in sections)
            {
                var sectionView = Instantiate(GetSectionViewPrefab(section.Type), SectionsContainer);
                sectionView.Init(section, this, _storeOpenSource);
                
                _sectionViews.Add(sectionView);
            }
        }
        
        private SectionView GetSectionViewPrefab(SectionType sectionType)
        {
            switch (sectionType)
            {
                case SectionType.SmallGrid:
                    return GridSectionPrefab;
                case SectionType.HorizontalCardPaging:
                    return HorizontalPageSectionPrefab;
                case SectionType.LockedHorizontalList:
                    return LockedHorizontalListSectionPrefab;
                case SectionType.None:
                case SectionType.VerticalCardList:
                default:
                    return VerticalListSectionPrefab;
            }
        }

        private void FinalizeUI()
        {
            VerticalLayoutGroup.enabled = true;
            ContentSizeFitter.enabled = true;
            MainCanvas.enabled = true;
        }

        private void PostPurchase(StoreIAPItem item)
        {
            try
            {
                _storeViewListener.PurchaseSuccessful(item);
                RefreshStore();
            }
            catch (Exception e)
            {
                Debug.LogError($"[ERR][SV] Exception: {e.Message} | StackTrace: {e.StackTrace}");
            }
        }

        private void RefreshStore()
        {
            var sections = _storeViewListener.GetCurrentShopSections();

            foreach (var view in _sectionViews)
            {
                var title = view.Title.ToLower();
                var section = sections.FirstOrDefault(x => x.Title.ToLower() == title);

                view.Refresh(section);
            }
        }

        private void Show()
        {
            SlideIn();
        }
        
        private void SlideIn()
        {
            ContainerRect.DOKill();
            ContainerRect.gameObject.SetActive(true);
            ContainerRect.SetLocalPositionX(-ContainerRect.rect.width);
            ContainerRect.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutQuad);
        }
        
        private void SlideOut(Action callback)
        {
            ContainerRect.DOKill();
            ContainerRect.SetLocalPositionX(0);
            ContainerRect.DOLocalMoveX(-ContainerRect.rect.width, 0.3f).SetEase(Ease.OutQuad)
                .OnComplete(() =>
                {
                    callback?.Invoke();
                })
                .OnKill(() => ContainerRect.gameObject.SetActive(false));
        }

        #endregion

        #region IStoreItem

        void IStoreItem.PurchaseItem(ItemView item, StoreIAPItem iAPItem, string itemName, int itemAmount)
        {
            if (iAPItem == null)
            {
                return;
            }
            
            switch(iAPItem.CurrencyType) 
            {
                case StoreCurrencyType.Hard:
                    if (IAPStore.PurcahseItem(iAPItem, this))
                    {
                        Overlay.SetActive(true);
                    }
                    break;
            }
        }

        #endregion

        #region IItemPurchase

        void IItemPurchase.PurchaseFail(IAPItem iAPItem)
        {
            if (Overlay != null)
                Overlay.SetActive(false);
        }

        void IItemPurchase.PurchaseSuccess(IAPItem iAPItem)
        {
            Overlay.SetActive(false);
            StoreIAPItem item = (StoreIAPItem)iAPItem;
            
            var rewardOptions = new RewardOptions
            {
                IAPItem = item,
                Feature = Feature.None,
                AnimationType = RewardAnimationType.Economy,
                Callback = () => { PostPurchase(item); }
            };
            RewardServiceProvider.RewardManager.GiveReward(rewardOptions);
        }

        #endregion
    }
}