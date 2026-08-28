using System;
using UnityEngine;

namespace Monetization
{
    // [CreateAssetMenu(fileName = "StoreConfig", menuName = "Store/StoreConfig")]
    [Serializable]
    public class StoreConfig : ScriptableObject
    {
        [SerializeField] private StoreData StoreData;

        #region Properties

        public StoreData ShopData => StoreData;

        #endregion
    }
}