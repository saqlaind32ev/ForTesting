using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Mindstorm.CustomExtensions;

namespace BattlePass
{
    public class BattlePassFTUE : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject Container;
        [SerializeField] private Image Image;
        [SerializeField] private List<BattlePassFTUEStep> Steps;
        [SerializeField] private List<GameObject> StepObjects;
        
        [Header("Objects")]
        [SerializeField] private BattlePassSystem BattlePassSystem;

        private IBattlePassView _listener;
        private bool _rewardClaimed;
        
        #region Public Methods

        public void Init(IBattlePassView listener)
        {
            _listener = listener;

            var theme = BattlePassSystem.GetTheme();
            foreach (var step in Steps)
            {
                step.Init(theme.Name, theme.CollectibleName);
            }
        }

        public IEnumerator ShowFTUE()
        {
            if (Steps.Count < 3) yield break;
            
            Container.SetActive(true);
            Image.SetAlpha(0);
            
            Steps[0].Hide(false);
            Steps[1].Hide(false);
            Steps[2].Hide(false);

            Steps[0].SetAsParent(StepObjects[0]);
            
            yield return new WaitForSeconds(0.66f);
            
            yield return Image.DOFade(0.85f, 0.5f).WaitForCompletion();
            
            Steps[0].Show();

            yield return new WaitUntil(() => _rewardClaimed);
            
            Steps[0].RevertParent();
            Steps[0].Hide();
            
            yield return new WaitForSeconds(2f);
            
            Steps[1].Show();
            Steps[1].SetAsParent(StepObjects[1]);

            var infoView = _listener.GetInfoView();
            
            yield return new WaitUntil(() => infoView.activeSelf);
            
            Steps[1].RevertParent();
            Steps[1].Hide();
            
            yield return new WaitUntil(() => !infoView.activeSelf);
            
            Steps[2].Show();
            Steps[2].SetAsParent(StepObjects[2]);
            
            yield return new WaitUntil(() => BattlePassSystem.IAPView != null);
            
            Steps[2].RevertParent();
            Steps[2].Hide();
            
            yield return new WaitUntil(() => BattlePassSystem.IAPView == null);
            
            Hide();
        }
        
        public void RewardClaimed()
        {
            _rewardClaimed = true;
        }
        
        #endregion
        
        #region Private Methods

        private void Hide()
        {
            Container.SetActive(false);
        }
        
        #endregion
    }
}
