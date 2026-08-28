using System;
using System.Collections.Generic;
using Features.ServerTime;
using UnityEngine;
using Sirenix.OdinInspector;
using Mindstorm.Variables;

namespace PoolParty
{
    //[CreateAssetMenu(fileName = "PoolPartyThemesConfig", menuName = "Live Ops/Pool Party/Themes Config")]
    public class PoolPartyThemesConfig : ScriptableObject
    {
        [SerializeField] private List<PoolPartyTheme> ThemesList;
        [SerializeField] private DBInt ThemeIndex;

        private int Index => ThemeIndex.GetValue();

        #region Public Methods
        
        public PoolPartyTheme GetTheme()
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
        public class PoolPartyTheme
        {
            [Header("Info")]
            [DisplayAsString] public string MonthName;
            public GameEventTheme Theme;
            public string Name;
            public PoolPartyThemeData ThemeData;
            
            public bool IsNull => string.IsNullOrEmpty(Name);
        }

        [Serializable]
        public class PoolPartyThemeData
        {
            [Header("Pool Party Main Menu Button")]
            public GameObject MMButtonPrefab;

            [Header("Pool Party Invite View")]
            public Sprite InviteViewSprite;

            [Header("Pool Party View")] 
            public GameObject TopArtPrefab;
            public GameObject RewardPrefab;
            public Sprite TitleSprite;
        }
    }
}