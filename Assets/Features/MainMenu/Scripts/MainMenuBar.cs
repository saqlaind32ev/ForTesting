using UnityEngine;
using System.Collections.Generic;
using System.Linq;

using Lives;
using Monetization;
using UI;

namespace MainMenu
{
    public class MainMenuBar : MonoBehaviour, IMainMenuBar, IGlobalView
    {
        [Header("Nav Bar Buttons")]
        [SerializeField] private List<NavBarButton> NavBarButtons = new List<NavBarButton>();
        
        [Header("Objects")]
        [SerializeField] private StoreSystem StoreSystem;

        #region Private Variables

        private IMainMenuView _listener;
        private NavBarButton _selectedButton;

        #endregion

        #region Public Functions

        public void Init(IMainMenuView listener)
        {
            _listener = listener;
            GlobalView.GlobalViewListener = this;

            foreach(var button in NavBarButtons)
            {
                button.Init(this);
            }
            _selectedButton = NavBarButtons.FirstOrDefault(button => button.NavBarItem == NavBarButtonType.Home);
        }

        #endregion

        #region Private Functions

        private void SlideMainMenuView(bool isEntering)
        {
            if (isEntering) _listener.SlideIn(false);
            else _listener.SlideOut(false);
        }

        private void SelectNavBarButton(NavBarButton button)
        {
            if (button == null || button == _selectedButton) return;
            
            if (_selectedButton != null) _selectedButton.AnimateButton(false);
            button.AnimateButton(true);
            
            _selectedButton = button;
            
            _listener?.SelectNavBarButton(_selectedButton.NavBarItem);
            SlideMainMenuView(_selectedButton.NavBarItem == NavBarButtonType.Home);
        }

        #endregion

        #region IMainMenuBar Implementation

        void IMainMenuBar.SelectNavBarButton(NavBarButton button)
        {
            SelectNavBarButton(button);
        }

        #endregion

        #region IGlobalView Implementation

        void IGlobalView.CoinsTapped()
        {
            if (!_listener.CanOpenView()) return;
            
            var shopButton = NavBarButtons.FirstOrDefault(button => button.NavBarItem == NavBarButtonType.Shop);
            SelectNavBarButton(shopButton);
        }

        void IGlobalView.LivesTapped()
        {
            if (!_listener.CanOpenView()) return;
            
            var view = RefillLivesView.Create(null, _listener, (flag) =>
            {
                GlobalView.SetButtonStatus(true);
            });
            _listener.ViewOpened(view);
            GlobalView.SetButtonStatus(false);
        }

        void IGlobalView.OpenStore(StoreOpenSource source)
        {
            var shopButton = NavBarButtons.FirstOrDefault(button => button.NavBarItem == NavBarButtonType.Shop);
            SelectNavBarButton(shopButton);
            StoreSystem.SetStoreOpenSource(source);
        }

        #endregion
    }
}