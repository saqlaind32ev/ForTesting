using System;
using System.Collections.Generic;

using Sirenix.OdinInspector;

namespace Monetization 
{
    [Serializable]
    public class SectionData 
    {
        public string Title;
        public bool ShowTitle;
        public SectionType Type;
        [ValueDropdown("AllItemIdsForEditor")]
        public List<string> ItemIds;

        [NonSerialized] public bool HasTime;
        [NonSerialized] public int RemainingTime;
        [NonSerialized] public List<StoreIAPItem> Items;

        #region Properties

        protected virtual IEnumerable<string> AllItemIdsForEditor => StoreSystem.AllItemIdsForEditor;

        #endregion

        #region Constructors

        public SectionData(string title, bool showTitle, SectionType type, List<StoreIAPItem> items, bool hasTime, int remainingTime)
        {
            HasTime = hasTime;
            RemainingTime = remainingTime;
            
            Title = title;
            ShowTitle = showTitle;
            Type = type;
            Items = items;
        }

        public SectionData(string title, bool showTitle, SectionType type, List<StoreIAPItem> items)
        {
            Title = title;
            ShowTitle = showTitle;
            Type = type;
            HasTime = false;
            RemainingTime = 0;
            Items = items;
        }

        public SectionData(string title, bool showTitle, SectionType type, List<string> items)
        {
            Title = title;
            ShowTitle = showTitle;
            Type = type;
            ItemIds = items;
        }

        #endregion
    }
}
