using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

using Core.Utils;
using Mindstorm.Store;
using Monetization;
using UI;

namespace BattlePass
{
    public class BattlePassIAPView : IAPOfferView
    {
        [Header("References")]
        [SerializeField] private Image ArtImage;
        [SerializeField] private TextMeshProUGUI TimerText;
        [SerializeField] private TextMeshProUGUI IAPPriceText;
        [SerializeField] private Button BuyButton;
        [SerializeField] private Button CloseButton;
        [SerializeField] private GameObject PurchaseOverlay;
        
        [Header("Systems")]
        [SerializeField] private IAPStore IAPStore;
        [SerializeField] private BattlePassSystem BattlePassSystem;
        //[SerializeField] private UserProfile UserProfileInfo;
        
        private Sequence _buttonCTATween;
        private IItemPurchase _purchase;
        
        private StoreIAPItem CurrentIAPItem => BattlePassSystem.GetCurrentIAPItem();
        
        #region Mono Methods
        
        private void OnEnable()
        {
            BuyButton.onClick.AddListener(OnBuyButtonPressed);
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }
        
        private void OnDisable()
        {
            BuyButton.onClick.RemoveListener(OnBuyButtonPressed);
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            
            _buttonCTATween?.Kill();
        }
        
        #endregion

        #region Public Methods
        
        public void Init(IItemPurchase purchase, bool isComingFromRevive)
        {
            if (BattlePassSystem.BattlePassRemoteConfig == null || BattlePassSystem.GetTheme() == null)
            {
                Hide();
                return;
            }
            
            _purchase = purchase;

            SetupUI();
            SetupTheme();
        }

        public void SetPurchaseOverlayState(bool active)
        {
            PurchaseOverlay.SetActive(active);
        }
        
        #endregion
        
        #region Private Methods
        
        private void SetupUI()
        {
            var remainingTime = BattlePassSystem.GetRemainingTime();
            TimerText.text = $"{CustomUtilities.TimeFromSecondsDoubleLetter(remainingTime)}";

            var iapItem = CurrentIAPItem;
            if (iapItem != null)
            {
                IAPPriceText.text = iapItem.GetLocalizePrice();
            }
            
            //SingleIAPAvatarImage.sprite = BattlePassSystem.GetAvatar();
            //SingleIAPUsernameText.text = UserProfileInfo.Name;
            //SpawnSeasonalFrames(SingleIAPFrameImage);
        }

        private void SetupTheme()
        {
            var currentTheme = BattlePassSystem.GetTheme();

            ArtImage.sprite = currentTheme.ThemeData.IAPViewArt;
            ArtImage.SetNativeSize();
        }

        private void SpawnSeasonalFrames(RectTransform parentRect)
        {
            /*var seasonalFrameInfo = BattlePassSystem.GetSeasonalFrame();
            if (seasonalFrameInfo == null)
            {
                return;
            }
            var frameRect = Instantiate(seasonalFrameInfo.FramePrefab, parentRect.transform).transform as RectTransform;
            
            var scaleConstant = parentRect.sizeDelta.x / frameRect.sizeDelta.x;
            frameRect.localScale = new Vector3(scaleConstant, scaleConstant, scaleConstant);*/
        }

        private void PurchaseIAP()
        {
            var iapItem = CurrentIAPItem;
            if (iapItem != null)
            {
                LogUIInteraction(iapItem.SKU, $"{UIViewAction.button_press}", GetUIName(), "popup");
            }

            if (!CanInitiatePurchase)
            {
                return;
            }

            PurchaseOverlay.SetActive(true);
            
            IAPStore.PurcahseItem(iapItem, _purchase);
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnBuyButtonPressed()
        {
            PurchaseIAP();
        }

        private void OnCloseButtonPressed()
        {
            LogCloseAnalytics();
            Hide();
        }

        #endregion
    }
}