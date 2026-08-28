using System;
using Catalog;
using UnityEngine;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "CatalogSystem", menuName = "Catalog/CatalogSystem")]
    public class CatalogSystem : ScriptableObject
    {
        public static readonly string CATALOGUES_PATH = "Catalogues";
        [SerializeField] private CatalogConfig CatalogConfig;
        [SerializeField] private LevelLoader DefaultCatalog;
        
        [NonSerialized] private LevelLoader _lastLoadedCatalog;
        
        public LevelLoader GetCurrentCatalog()
        {
            if (_lastLoadedCatalog != null && _lastLoadedCatalog.name == CatalogConfig.CurrentCatalog)
            {
                return _lastLoadedCatalog;
            }

            _lastLoadedCatalog = LoadCurrentCatalog();
            return _lastLoadedCatalog;
        }
        
        private LevelLoader LoadCurrentCatalog()
        {
            var catalogName = CatalogConfig.CurrentCatalog;
            if (string.IsNullOrEmpty(catalogName))
            {
                return DefaultCatalog;
            }

            var catalog = Resources.Load<LevelLoader>($"{CATALOGUES_PATH}/{catalogName}");
            return catalog != null ? catalog : DefaultCatalog;
        }
    }
}
