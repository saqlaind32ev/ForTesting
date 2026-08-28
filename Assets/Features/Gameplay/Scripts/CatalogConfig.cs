using UnityEngine;
using Mindstorm.RemoteConfig;
using System;
using Mindstorm.Variables;
using String = Mindstorm.Variables.String;

namespace Gameplay
{
    //[CreateAssetMenu(fileName = "CatalogConfig", menuName = "Gameplay/CatalogConfig")]
    public class CatalogConfig : FirebaseJsonRemoteConfig<CatalogInfo>
    {
        [SerializeField] private DBBool EnableTestCatalog;
        [SerializeField] private String DevCatalogName;

        private readonly string _defaultCatalog = "LevelLoader";

        public string CurrentCatalog
        {
            get
            {
#if UNITY_EDITOR
                return DevCatalogName;
#endif
                if (EnableTestCatalog.GetValue())
                    return DevCatalogName;

                if (Data == null)
                {
                    Init();
                }

                if (Data == null)
                    return _defaultCatalog;

                return Data.CurrentCatalog;
            }
        }
    }


    [Serializable]
    public class CatalogInfo : FirebaseJsonData
    {
        public string CurrentCatalog;
    }
}
