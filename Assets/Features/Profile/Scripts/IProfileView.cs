namespace Profile
{
    public interface IProfileView
    {
        void SelectTab(ProfileEditTabButton tabButton);
        void UpdateAvatar(UserProfileSelectionItem profileItem);
        void UpdateFrame(UserProfileSelectionItem profileItem);
        bool HasNewItems(ProfileEditTabType tabType);
        void MarkUnclaimedItemsAsClaimed(ProfileEditTabType tabType);
    }
}