using System;
using System.Collections;
using ApplicationFlow;
using Catalog;
using UnityEngine;
using UI;
using Analytics;
using Mindstorm.Variables;

namespace Gameplay
{
    public class GameLoop : MonoBehaviour
    {
        [Header("Scene References")]
        [SerializeField] private GameState GameState;
        [SerializeField] private GameView GameView;
        [SerializeField] private DBInt Level;
        
        [Header("Objects")]
        [SerializeField] private CatalogSystem CatalogSystem;
        [SerializeField] private AnalyticsTracker AnalyticsTracker;
        
        [NonSerialized] private IGameLoop _listener;

        #region Mono

        private void Start()
        {
            GameStarted();
            GameStateStarted(GameState);
        }
        private void OnApplicationFocus(bool focus)
        {
            if (focus)
            {
                _listener?.AppOpen();
            }
            else
            {
                _listener?.AppQuit();
            }
        }

        private void OnApplicationQuit()
        {
            _listener?.AppQuit();
        }

        #endregion

        #region Private Methods

        private void GameStarted()
        {
          
        }

        #endregion
        
        #region Public Methods/Properties

        public void GameStateExited()
        {
            
        }

        private LevelConfig _levelConfig;
        public void GameStateStarted(IGameLoop gameLoop)
        {
            _listener = gameLoop;
            var levelLoader = CatalogSystem.GetCurrentCatalog();
            _levelConfig = levelLoader.GetCurrentLevelConfig();
            _listener?.LevelStarted(false);
        }

        public void ShowGameHudViewLevelStart(bool firstTime)
        {
            GameView.Init(_listener, _levelConfig);
        }

        public IEnumerator Cleanup()
        {
            yield break;
        }
        
        public void Restart()
        {
            _listener?.Restart();
        }

        public void Complete()
        {
            _listener?.Complete(1);
        }

        public void Fail()
        {
            _listener?.Fail();
        }
        
        public void HideHud()
        {
            GameView.HudAnimation(false);
        }

        public DifficultyLevel GetLevelDifficulty()
        {
            return _levelConfig.DifficultyLevel;
        }
        
        #endregion
    }
}