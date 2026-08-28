using System.Collections;
using System.Collections.Generic;
using Catalog;
using Mindstorm.CustomExtensions;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace UI
{
    public class LevelNumberText : MonoBehaviour
    {
        [SerializeField] private float NormalLevelNumberY;
        [SerializeField] private float HardLevelNumberY;
        [SerializeField] private float HardTextSize = 16;
        [SerializeField] private float NormalTextSize = 18;
        [SerializeField] private SpriteRenderer LevelNumberSprite;
        [SerializeField] private TextMeshProUGUI DifficultyLevelText;
        [SerializeField] private TextMeshProUGUI Text;
        
        [SerializeField] private List<Sprite> LevelSprites;

        public void Init(int levelNumber, DifficultyLevel difficultyLevel)
        {
            LevelNumberSprite.sprite = LevelSprites[(int)difficultyLevel];
            Text.text = $"LEVEL {levelNumber}";
            SetupDifficultyLevel(difficultyLevel);
        }
        
        private void SetupDifficultyLevel(DifficultyLevel difficultyLevel)
        {
            DifficultyLevelText.gameObject.SetActive(difficultyLevel != DifficultyLevel.Normal);
            switch (difficultyLevel)
            {
                case DifficultyLevel.Normal:
                    Text.fontSize = NormalTextSize;
                    Text.rectTransform.SetLocalPositionY(NormalLevelNumberY);
                    break;
                
                case DifficultyLevel.SuperHard:
                case DifficultyLevel.Hard:
                    Text.fontSize = HardTextSize;
                    Text.rectTransform.SetLocalPositionY(HardLevelNumberY);
                    DifficultyLevelText.text = difficultyLevel == DifficultyLevel.Hard ? "HARD" : "SUPER HARD";
                    break;
            }
        }
    }
}