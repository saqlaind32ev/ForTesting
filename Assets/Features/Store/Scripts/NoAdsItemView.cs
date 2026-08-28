using UnityEngine;
using UnityEngine.UI;

namespace Monetization
{
    public class NoAdsItemView : ItemView
    {
        [Header("UI Refs")]
        [SerializeField] private StoreItemViewAnimator ViewAnimator;

        #region Monocalls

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
    }
}

