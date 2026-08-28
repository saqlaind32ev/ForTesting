using System;
using System.Collections.Generic;

namespace Monetization
{
    [Serializable]
    public class StoreData
    {
        public List<SectionData> MainMenuFullShop;
        public List<StoreViewItemData> AllItems;
    }
}
