using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Mindstorm.Store
{
    [CreateAssetMenu(fileName = "IAPRewardType", menuName = "Store/IAP Reward Type")]
    public class IAPRewardType : ScriptableObject
    {
        public static IEnumerable<string> IAPRewardNames;
        
        [Header("Variables")]
        [SerializeField] public bool IsTimeBasedReward;
        [SerializeField] public IAPRewardCategory Category;
        
        [PreviewField]
        [SerializeField] private Sprite Icon;

        #region Public Properties/Methods

        public bool IsCardPack => Category == IAPRewardCategory.CardPacks;
        public bool IsCoins => Category == IAPRewardCategory.Coins;
        public bool IsBooster => Category == IAPRewardCategory.Boosters;
        public bool IsLives =>  Category == IAPRewardCategory.Lives;
        public bool IsPlayOn =>Category == IAPRewardCategory.PlayOn;
        public Sprite GetIcon => Icon;
        public string Name => name;

        #endregion

        #region Private Methods

        private void OnValidate()
        {
            List<string> rewardNames = new List<string>();
#if UNITY_EDITOR
            var guids = AssetDatabase.FindAssets("t:IAPRewardType");

            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                rewardNames.Add(AssetDatabase.LoadAssetAtPath<IAPRewardType>(path)?.Name);
            }
#endif
            IAPRewardNames = rewardNames;
        }

        #endregion
    }

    #region Enum

    public enum IAPRewardCategory
    {
        Others,
        Coins,
        Boosters,
        BattlePass,
        CardPacks,
        Lives,
        PlayOn
    }

    #endregion
   
}

