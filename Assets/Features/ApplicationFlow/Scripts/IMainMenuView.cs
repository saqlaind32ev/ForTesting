using UI;

namespace MainMenu
{
    public interface IMainMenuView
    {
        void ViewOpened(UIView view);
        void ViewClosed();
        void SlideOut(bool isLeft);
        void SlideIn(bool isLeft);
        void SelectNavBarButton(NavBarButtonType buttonType);
        void OpenRemoveAdsFsp();
        void RefreshOfferButtons();
        bool CanOpenView();
        void UpdateProfileButton();
        void HideMainMenu();
        void ShowMainMenu();
        void PlayProfileButtonImpact();
        void CheckForNewProfileItems();
    }
}