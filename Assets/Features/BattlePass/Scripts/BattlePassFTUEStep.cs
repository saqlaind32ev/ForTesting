using UnityEngine;
using TMPro;
using DG.Tweening;
using Mindstorm.CustomExtensions;

namespace BattlePass
{
    public class BattlePassFTUEStep : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private GameObject Container;
        [SerializeField] private RectTransform TextContainerRect;
        [SerializeField] private CanvasGroup ArrowCanvasGroup;
        [SerializeField] private TextMeshProUGUI BattlePassNameText;
        [SerializeField] private TextMeshProUGUI BattlePassCollectibleText;
        
        private GameObject _obj;
        private Transform _objParent;
        private Sequence _sequence;
        
        #region Mono Methods

        private void OnDisable()
        {
            _sequence?.Kill();
        }

        #endregion
        
        #region Public Methods

        public void Init(string battlePassName, string battlePassCollectible)
        {
            if (BattlePassNameText != null)
            {
                BattlePassNameText.text = battlePassName;
            }

            if (BattlePassCollectibleText != null)
            {
                BattlePassCollectibleText.text = $"Beat the levels and collect the {battlePassCollectible} to unlock rewards. Tap to learn how to collect them!";
            }
        }
        
        public void Show()
        {
            Container.SetActive(true);
            
            TextContainerRect.SetScale(0.3f);
            ArrowCanvasGroup.SetAlpha(0);
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Append(TextContainerRect.DOScale(1f, 0.3f).SetEase(Ease.OutBack));
            _sequence.Join(ArrowCanvasGroup.DOFade(1, 0.5f).SetDelay(0.3f));
            _sequence.Play();
        }
        
        public void Hide(bool animate = true)
        {
            if (!animate)
            {
                Container.SetActive(false);
                return;
            }
            
            _sequence?.Kill();
            _sequence = DOTween.Sequence();
            _sequence.Append(ArrowCanvasGroup.DOFade(0, 0.2f).SetDelay(0.2f));
            _sequence.Join(TextContainerRect.DOScale(0, 0.2f).SetEase(Ease.InBack)
                .OnComplete(() =>
                {
                    Container.SetActive(false);
                }));
            _sequence.Play();
        }

        public void SetAsParent(GameObject obj)
        {
            _obj = obj;
            _objParent = obj.transform.parent;
            
            obj.transform.SetParent(transform);
        }

        public void RevertParent()
        {
            _obj.transform.SetParent(_objParent);
            
            _obj = null;
            _objParent = null;
        }

        #endregion
    }   
}
