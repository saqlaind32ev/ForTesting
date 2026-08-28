using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Profile
{
    public class ProfileItemSelectionView : MonoBehaviour, IProfileItemSelection
    {
        [Header("UI References")] 
        [SerializeField] protected Transform AvatarScrollContainer;
        [SerializeField] protected ScrollRect ScrollRect;
        [SerializeField] protected GridLayoutGroup GridLayout;
        [SerializeField] private CanvasGroup FloaterCanvasGroup;
        [SerializeField] private TextMeshProUGUI LockedFloaterText;
        
        [Header("GameObjects")]
        [SerializeField] protected UserProfileSelectionItem SelectionItemPrefab;
        
        [Header("Objects")]
        [SerializeField] protected UserProfileAvatars UserProfileAvatars;
        [SerializeField] protected UserProfile UserProfile;
        [SerializeField] private ProfileAnimationConfig AnimationConfig;
        
        #region Private Variables

        protected IProfileView _listener;
        protected int _selectedIndex;
        protected UserProfileSelectionItem _selectedItem;
        protected List<UserProfileSelectionItem> _scrollItems = new List<UserProfileSelectionItem>();
        protected Sequence _scrollSequence;
        protected Sequence _itemsPopupSequence;
        private Sequence _floaterSequence;
        
        protected readonly int COLUMN_COUNT = 3;

        #endregion

        #region Properties

        protected int TotalRows => Mathf.CeilToInt((float) _scrollItems.Count / COLUMN_COUNT);

        #endregion

        #region Monocalls

        private void OnDisable()
        {
            _floaterSequence?.Kill();
            _scrollSequence?.Kill();
            _itemsPopupSequence?.Kill();
        }

        #endregion

        #region Virtual Functions

        protected virtual void UpdateUserProfileView(UserProfileSelectionItem profileItem)
        {
            
        }
        
        protected virtual void SetupSelectionItems()
        {
            
        }
        
        public virtual void MarkUnclaimedItemsAsClaimed()
        {
            
        }

        #endregion

        #region Public Functions

        public void Init(IProfileView listener, int userSelectedIndex)
        {
            _listener = listener;
            _selectedIndex = userSelectedIndex;
            SetupSelectionItems();
        }
        
        public void ScrollToNewItemsSequence()
        {
            var unclaimedItems = GetUnclaimedItems();

            foreach (var item in unclaimedItems)
            {
                item.MarkItemAsSeen();
            }
            
            var lastUnlockedItem = unclaimedItems.LastOrDefault();
            if (lastUnlockedItem == null) return;
            
            _scrollSequence?.Kill();
            _scrollSequence = DOTween.Sequence();
            Canvas.ForceUpdateCanvases();

            var scrollToRow = Mathf.CeilToInt((float)lastUnlockedItem.Index / COLUMN_COUNT);
            var totalRows = Mathf.CeilToInt((float) _scrollItems.Count / COLUMN_COUNT);
            
            float cellHeight = GridLayout.cellSize.y + GridLayout.spacing.y;
            float visibleRows = ScrollRect.viewport.rect.height / cellHeight; 
            float adjustedRow = scrollToRow - visibleRows / 2f;
            float scrollPercentage = 1f - Mathf.Clamp01(adjustedRow / (totalRows - visibleRows));
            
            _scrollSequence.Append(ScrollRect.DOVerticalNormalizedPos(scrollPercentage, AnimationConfig.ScrollDuration)
                .SetEase(AnimationConfig.ScrollEase));

            _scrollSequence.OnComplete(() => NewItemsPopupAnimation(unclaimedItems));

            _scrollSequence.Play();
        }

        #endregion
        
        #region Protected Functions

        private void NewItemsPopupAnimation(List<UserProfileSelectionItem> newItems)
        {
            _itemsPopupSequence?.Kill();
            _itemsPopupSequence = DOTween.Sequence();
            
            _itemsPopupSequence.AppendInterval(0.3f);
            
            foreach (var item in newItems)
            {
                _itemsPopupSequence.AppendCallback(() => item.NewItemPopupAnimation());
                _itemsPopupSequence.AppendInterval(0.15f);
            }
        }
        
        protected List<UserProfileSelectionItem> GetUnclaimedItems()
        {
            var unclaimedItems = new List<UserProfileSelectionItem>();

            foreach (var item in _scrollItems)
            {
                if (item.IsNewItem) unclaimedItems.Add(item);
            }
            
            return unclaimedItems;
        }

        #endregion

        #region Private Functions

        private void SetFloaterText(UserProfileSelectionItem profileItem)
        {
            LockedFloaterText.text = profileItem.GetUnlockingText();
        }

        private void DisplayLockedFloater()
        {
            _floaterSequence?.Kill();
            _floaterSequence = DOTween.Sequence();
            
            var floaterTransform = FloaterCanvasGroup.transform;
            floaterTransform.localPosition = AnimationConfig.FloaterInitialPosition;
            FloaterCanvasGroup.gameObject.SetActive(true);
            
            _floaterSequence.Append(FloaterCanvasGroup.DOFade(1, AnimationConfig.FloaterDuration)
                .SetEase(AnimationConfig.FloaterEase));
            _floaterSequence.Join(floaterTransform.DOLocalMoveY(AnimationConfig.FloaterVerticalMovement, AnimationConfig.FloaterDuration)
                .SetEase(AnimationConfig.FloaterEase));

            _floaterSequence.AppendInterval(AnimationConfig.FloaterDelay);
            
            _floaterSequence.Append(FloaterCanvasGroup.DOFade(0, AnimationConfig.FloaterDisappearDuration));
            
            _floaterSequence.OnComplete(() =>
            {
                FloaterCanvasGroup.gameObject.SetActive(false);
            });

            _floaterSequence.OnKill(() =>
            {
                FloaterCanvasGroup.gameObject.SetActive(false);
                FloaterCanvasGroup.alpha = 0;
            });
            
            _floaterSequence.Play();
        }

        #endregion
        
        #region IAvatarSelection Implementation

        void IProfileItemSelection.SelectProfileItem(UserProfileSelectionItem profileItem)
        {
            if (_selectedItem == profileItem) return;
            if (!profileItem.HasUnlocked())
            {
                SetFloaterText(profileItem);
                DisplayLockedFloater();
                return;
            }
            
            if (_selectedItem != null) _selectedItem.SetSelected(false);
            _selectedItem = profileItem;
            _selectedItem.SetSelected(true);
            UpdateUserProfileView(profileItem);
        }
        
        #endregion
    }
}