using System.Collections.Generic;
using Mindstorm.Variables;
using UnityEngine;

namespace Catalog
{
    [CreateAssetMenu(fileName = "LevelLoader", menuName = "Catalog/LevelLoader")]
    public class LevelLoader : ScriptableObject
    {
        [SerializeField] private List<LevelConfig> Levels;
        [SerializeField] private DBInt Level;
        
        #region Public Methods

        public LevelConfig GetCurrentLevelConfig()
        {
            var levelIndex = Level.GetValue() - 1;
            
            return GetSpecificLevelConfig(levelIndex);
        }

        public LevelConfig GetSpecificLevelConfig(int levelIndex)
        {
            if (levelIndex < Levels.Count)
            {
                return Levels[levelIndex];
            }
            
            return Levels[0];
        }
        
        #endregion
    }
}