using System.Linq;

namespace Profile
{
    public class FrameSelectionView : ProfileItemSelectionView
    {
        #region Override Functions

        protected override void UpdateUserProfileView(UserProfileSelectionItem profileItem)
        {
            _listener?.UpdateFrame(profileItem);
        }

        protected override void SetupSelectionItems()
        {
            var groupedFrames = UserProfileAvatars.Frames
                .Select((info, index) => new { info, index })
                .GroupBy(x => x.info.UnlockingType);
            
            foreach (var group in groupedFrames)
            {
                foreach (var item in group)
                {
                    var frameItem = Instantiate(SelectionItemPrefab, AvatarScrollContainer);
                    frameItem.Init(this, item.index, item.index == _selectedIndex, item.info);
                    _scrollItems.Add(frameItem);
                    if (_selectedIndex == item.index) _selectedItem = frameItem;
                }
            }
        }
        
        public override void MarkUnclaimedItemsAsClaimed()
        {
            var unclaimedItems = GetUnclaimedItems();
            foreach (var item in unclaimedItems)
            {
                UserProfile.MarkFrameAsClaimed(item.Index);
            }
        }

        #endregion
    }
}