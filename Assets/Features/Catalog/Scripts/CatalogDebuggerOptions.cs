using System;
using System.Collections.Generic;
using Catalog;
using Sirenix.OdinInspector;
using UnityEngine;
using String = Mindstorm.Variables.String;

namespace Gameplay
{
    [CreateAssetMenu(fileName = "CatalogDebuggerOption", menuName = "Catalog/CatalogDebuggerOption")]
    public class CatalogDebuggerOptions : ScriptableObject
    {
        public String DevCatalogName;
        private int _activeCatalogId;

        public int ActiveCatalogId
        {
            get
            {
                _activeCatalogId = AllAvailableCatalogsNames.IndexOf(DevCatalogName);
                return _activeCatalogId;
            }
            set
            {
                if (value < AllAvailableCatalogsNames.Count)
                {
                    _activeCatalogId = value;
                    SetDevCatalog();
                }
            }
        }
        
        [NonSerialized] private List<string> _allCatalogNames;
        private List<string> AllAvailableCatalogsNames
        {
            get
            {
                if (_allCatalogNames == null || _allCatalogNames.Count == 0)
                {
                    var allCatalogs = Resources.LoadAll<LevelLoader>(CatalogSystem.CATALOGUES_PATH);
                    _allCatalogNames = new List<string>();
                    foreach (var item in allCatalogs)
                    {
                        _allCatalogNames.Add(item.name);
                    }
                    
                    _activeCatalogId = AllAvailableCatalogsNames.IndexOf(DevCatalogName);
                }

                return _allCatalogNames;
            }
        }

        private void SetDevCatalog()
        {
            DevCatalogName.SetValue(AllAvailableCatalogsNames[_activeCatalogId]);
        }

        [Button]
        private void UpdateCatalogList()
        {
            _allCatalogNames?.Clear();
            var allCatalogs = Resources.LoadAll<LevelLoader>(CatalogSystem.CATALOGUES_PATH);
            _allCatalogNames = new List<string>();
            foreach (var item in allCatalogs)
            {
                _allCatalogNames.Add(item.name);
            }
                    
            _activeCatalogId = AllAvailableCatalogsNames.IndexOf(DevCatalogName);
        }
    }
}