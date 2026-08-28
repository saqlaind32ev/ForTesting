using UnityEngine;
using UnityEngine.UI;

using TMPro;

using Mindstorm.Store;

namespace Monetization
{
    public class StoreItemView : ItemView
    {
        [Header("UI Refs")]
        [SerializeField] private TextMeshProUGUI TagTxt;
        [SerializeField] private Image DealTypeImg;
        [SerializeField] private TextMeshProUGUI DealTypeTxt;
        [SerializeField] private Transform ItemsContainer;
        [SerializeField] private RewardElement RewardElementPrefab;
        [SerializeField] private MainRewardElement MainRewardElement;
        [SerializeField] private StoreItemViewAnimator ViewAnimator;
        [SerializeField] protected Image TopCardBackground;
        
        [Header("Game Objects")]
        [SerializeField] private GameObject TagObj;
        
        [Header("Card Sprites")]
        [SerializeField] protected Sprite NormalCardBg;
        [SerializeField] protected Sprite StarterPackCardBg;

        #region Private Variables

        private IAPReward _mainReward;

        #endregion

        #region Monocalls

        private void Start()
        {
            SetupUI();
        }

        private void OnEnable()
        {
            PurchaseButton.onClick.AddListener(OnClick);
        }

        private void OnDisable()
        {
            PurchaseButton.onClick.RemoveListener(OnClick);
        }

        #endregion

        #region Override Functions

        public override void Remove()
        {
            if (ViewAnimator != null)
            {
                ViewAnimator.SlideOut(() => _section.RemoveItem(this));
                return;
            }

            _section.RemoveItem(this);
        }

        #endregion

        #region Virtual Functions

        protected virtual void SetupUI()
        {
            SetupDealType();
            SpawnRewards();
            SetupCardBackground();

            TagTxt.text = $"{_iapItem.ExtraValuePct}%";
            bool hasExtraVal = _iapItem.ExtraValuePct > 0;
            TagObj.SetActive(hasExtraVal);
        }

        #endregion

        #region Private Methods

        private void SpawnRewards()
        {
            _mainReward = null;
            if (MainRewardElement != null)
            {
                _mainReward = MainRewardElement.GetMainReward(_iapItem);
            }
            
            var iAPRewards = _iapItem.Rewards;
            foreach (var reward in iAPRewards)
            {
                if (_mainReward != reward)
                {
                    SpawnRewardItem(reward);
                }
            }
        }

        private void SpawnRewardItem(IAPReward reward)
        {
            var item = Instantiate(RewardElementPrefab, ItemsContainer);
            item.Init(reward);
        }

        private void SetupDealType()
        {
            var valueType = _iapItem.DealType;
            var isPopular = valueType == StoreItemDealValueType.Popular;
            var isBestValue = valueType == StoreItemDealValueType.BestValue;

            if (!isPopular && !isBestValue)
            {
                DealTypeImg.gameObject.SetActive(false);
                return;
            }

            if (isPopular)
            {
                DealTypeTxt.text = "Popular";
            }
            else if (isBestValue)
            {
                DealTypeTxt.text = "Best Value";
            }

            DealTypeImg.gameObject.SetActive(true);
        }

        private void SetupCardBackground()
        {
            switch (_iapItem.OfferType)
            {
                case IAPOfferType.StarterPack:
                    TopCardBackground.sprite = StarterPackCardBg;
                    break;
                default:
                    TopCardBackground.sprite = NormalCardBg;
                    break;
            }
        }

        #endregion
    }
}

