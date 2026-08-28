using UnityEngine;
using DG.Tweening;

namespace UI
{
    public class PopUp : MonoBehaviour
    {
        [SerializeField] private RectTransform ContainerRect;
        
        private Tween _containerAnimation;
        private Sequence _sequence;
        
        #region Mono Methods
        
        private void OnEnable()
        {
            PopupView();
        }

        private void OnDisable()
        {
            _containerAnimation?.Kill();
            _sequence?.Kill();
        }

        #endregion
        
        #region Private Methods
        
        private void PopupView()
        {
            if (ContainerRect == null) return;
            
            _containerAnimation?.Kill();
            ContainerRect.localScale = Vector3.zero;
            _containerAnimation = ContainerRect.DOScale(1, .4f).SetEase(Ease.OutBack);
        }
        
        #endregion
    }
}