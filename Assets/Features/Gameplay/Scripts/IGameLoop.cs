using System;
using ApplicationFlow;
using Monetization;
using UI;

namespace Gameplay
{
    public interface IGameLoop
    {
        bool CanSave();

        void AppOpen();
        
        void AppQuit();

        void LevelStarted(bool isResume);

        void Complete(int score);

        void Fail();
        
        void OutOfSlots();

        bool Restart();

        void GameplayQuit(int score);

        void Revive();

        void LevelRestart();
        
        void GoToMainMenu(bool abandon = false);

        void AddView(UIView view);
        
        void CloseView(UIView view, bool resumeGameplay);
        
        bool IsAnyViewOpened();

        void OpenInGameSettingsView();
        
        void OpenRefillLivesView(Action<bool> callback = null);
        
        void CloseRefillLivesView(ViewCloseReason reason);

        void OpenStore(StoreOpenSource source, Action callback = null);

        void OpenLoseLifeView(bool isRestart);

        void LevelCompleteNextButton();
    }
}