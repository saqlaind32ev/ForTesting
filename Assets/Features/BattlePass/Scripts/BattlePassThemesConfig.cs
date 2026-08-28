using System;
using System.Collections.Generic;
using Features.ServerTime;
using UnityEngine;
using Sirenix.OdinInspector;

using Mindstorm.Variables;

namespace BattlePass
{
    // [CreateAssetMenu(fileName = "BattlePassThemesConfig", menuName = "Live Ops/Battle Pass/Themes Config")]
    public class BattlePassThemesConfig : ScriptableObject
    {
        [SerializeField] private List<BattlePassTheme> ThemesList;
        [SerializeField] private DBInt ThemeIndex;

        private int Index => ThemeIndex.GetValue();

        #region Public Methods
        
        public BattlePassTheme GetTheme()
        {
            if (Index < 0)
            {
                ThemeIndex.SetValue(GlobalTime.Now.Month - 1);
            }
            else if (Index >= ThemesList.Count)
            {
                ThemeIndex.SetValue(Mathf.Clamp(Index, 0, ThemesList.Count - 1));
            }
            
            var theme = ThemesList[Index];
            if (theme.IsNull)
            {
                theme = ThemesList[0];
            }

            return theme;
        }
        
        /*public FrameInfo GetSeasonalFrame()
        {
            return GetTheme().SeasonalFrame;
        }*/
        
        public void EventStarted()
        {
            ThemeIndex.SetValue(GlobalTime.Now.Month - 1);
        }
        
        #endregion
        
        #region Private Methods
        
        private void OnValidate()
        {
            for (int i = 0; i < ThemesList.Count; i++)
            {
                DateTime date = new DateTime(2000, i + 1, 1);
                ThemesList[i].MonthName = date.ToString("MMMM");
            }
        }
        
        #endregion
        
        [Serializable]
        public class BattlePassTheme
        {
            [Header("Info")]
            [DisplayAsString] public string MonthName;
            public GameEventTheme Theme;
            public string Name;
            public string CollectibleName;
            [PreviewField(64, ObjectFieldAlignment.Left)] public Sprite CollectibleIcon;
            public BattlePassThemeData ThemeData;
            
            public bool IsNull => string.IsNullOrEmpty(Name);
        }

        [Serializable]
        public class BattlePassThemeData
        {
            [Header("Battle Pass Main Menu Button")]
            public GameObject MMButtonPrefab;
            public Sprite MMButtonLockedSprite;
            
            [Header("Battle Pass Invite View")]
            public Sprite InviteViewArt;

            [Header("Battle Pass End View")]
            public Sprite EndViewArt;

            [Header("Battle Pass IAP View")]
            public Sprite IAPViewArt;

            [Header("Battle Pass View")]
            public GameObject TopArtPrefab;
            public Color BgColor;
            public Color LineColor;
            public Color LineLightColor;
            public Color HeaderBgColor;
            public Color HeaderDarkLineColor;
            public Color HeaderBottomDarkLineColor;
            public Color HeaderTopDarkLineColor;
            public Color TimerBgColor;
            public Color TimerClockColor;
            public Color StepBgColor;
            public Color CollectableProgressBgColor;
            public Color PatternMaterialColor;
            public Sprite PatternTexture;
            
            [Header("Battle Pass Card")]
            public Color TierLineColor;
            public Color TierLineLightColor;
            public Color CentreProgressBgColor;
            public Color CentreProgressStepColor;

            [Header("Battle Pass Card Reward View")]
            public Color CardBgColor;
            public Color CardDropShadowColor;
            public Color CardNotchColor;
            public Color CardNotchShadowColor;
            public Color CardInnerColor;
            public Color CardBgGlowColor;

            [Header("Battle Pass Bonus Bank View")]
            public Color BankBgColor;
            public Color BankBgGlowColor;
            
            //public FrameInfo SeasonalFrame; 
        }
    }
}