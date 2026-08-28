using DG.Tweening;
using Gameplay;
using UnityEngine;

namespace UI
{
    public class LevelDifficultyView : UIView
    {
        [Header("Difficulty View GameObjects")]
        [SerializeField] private GameObject HardDifficultyView;
        [SerializeField] private GameObject SuperHardDifficultyView;

        #region Private Variables

        private static LevelDifficultyView _loadedPrefab;

        #endregion
        
        #region Public Functions

        public static LevelDifficultyView Create(IGameLoop listener, bool isHardLevel, bool isSuperHardLevel)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<LevelDifficultyView>("LevelDifficultyView");
            }
            
            var levelDifficultyView = Instantiate(_loadedPrefab);
            levelDifficultyView.Initialize(listener, isHardLevel, isSuperHardLevel);

            return levelDifficultyView;
        } 

        #endregion

        #region Private Functions

        private void Initialize(IGameLoop listener, bool isHardLevel, bool isSuperHardLevel)
        {
            base.Init(listener);

            if (isHardLevel)
                HardDifficultyView.SetActive(isHardLevel);
            else if (isSuperHardLevel)
                SuperHardDifficultyView.SetActive(isSuperHardLevel);
            else return;
            
            DOVirtual.DelayedCall(2.2f, () => Hide());
        }

        #endregion
    }
}