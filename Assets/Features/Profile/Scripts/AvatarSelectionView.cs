using System.Linq;

namespace Profile
{
    public class AvatarSelectionView : ProfileItemSelectionView
    {
        #region Override Functions

        protected override void UpdateUserProfileView(UserProfileSelectionItem profileItem)
        {
            _listener?.UpdateAvatar(profileItem);
        }
        
        protected override void SetupSelectionItems()
        {
            var groupedAvatars = UserProfileAvatars.Avatars
                .Select((info, index) => new { info, index })
                .GroupBy(x => x.info.UnlockingType);
            
            foreach (var group in groupedAvatars)
            {
                foreach (var item in group)
                {
                    var avatarItem = Instantiate(SelectionItemPrefab, AvatarScrollContainer);
                    avatarItem.Init(this, item.index, item.index == _selectedIndex, item.info);
                    _scrollItems.Add(avatarItem);
                    if (_selectedIndex == item.index) _selectedItem = avatarItem;
                }
            }
        }
        
        public override void MarkUnclaimedItemsAsClaimed()
        {
            var unclaimedItems = GetUnclaimedItems();
            foreach (var item in unclaimedItems)
            {
                UserProfile.MarkAvatarAsClaimed(item.Index);
            }
        }

        #endregion
    }
}