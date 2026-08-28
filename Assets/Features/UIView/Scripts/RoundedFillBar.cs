using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace UI
{
    public class RoundedFillBar : MonoBehaviour
    {
        [SerializeField] private RectTransform RectTransform;
        [SerializeField] private float MaxWidth;
        [SerializeField] private bool CanModifyWidth;
        [SerializeField] private bool IsHorizontal;
        [SerializeField] private float MinClampValue = 0.06f;
        
        [SerializeField] [Range(0, 1)] [OnValueChanged("EditorFillAmount")]
        private float _fillPercentage = 0;

        private float _editorFillAmount = 0;

        private void OnValidate()
        {
            RectTransform = GetComponent<RectTransform>();

            if (!CanModifyWidth)
                MaxWidth = transform.parent.GetComponent<RectTransform>().sizeDelta.x;
        }

        public void EditorFillAmount(float value)
        {
            float maxWidth = MaxWidth - (MinClampValue * MaxWidth);
            _editorFillAmount = maxWidth - (maxWidth * value);
            _editorFillAmount = Mathf.Clamp(_editorFillAmount, 0, MaxWidth);
            if (value <= 0)
                _editorFillAmount = MaxWidth;
            
            if (IsHorizontal)
                RectTransform.offsetMax = new Vector2(RectTransform.offsetMax.x, -_editorFillAmount);
            else
                RectTransform.offsetMax = new Vector2(-_editorFillAmount, RectTransform.offsetMax.y);
        }

        public void SetFillAmount(float value)
        {
            float maxWidth = MaxWidth - (MinClampValue * MaxWidth);
            _fillPercentage = value;
            var fillAmount = maxWidth - (maxWidth * _fillPercentage);
            fillAmount = Mathf.Clamp(fillAmount, 0, MaxWidth);
            if (value <= 0)
                fillAmount = MaxWidth;
            
            if (IsHorizontal)
                RectTransform.offsetMax = new Vector2(RectTransform.offsetMax.x, -fillAmount);
            else
                RectTransform.offsetMax = new Vector2(-fillAmount, RectTransform.offsetMax.y);
        }

        public void AnimateFillAmount(float value)
        {
            DOTween.To(() => _fillPercentage, x => _fillPercentage = x, value, .3f)
                .OnUpdate(() =>
                {
                    float maxWidth = MaxWidth - (MinClampValue * MaxWidth);
                    if (value == 0)
                        maxWidth = MaxWidth;
                    
                    var fillAmount = maxWidth - (maxWidth * _fillPercentage);
                    fillAmount = Mathf.Clamp(fillAmount, 0, MaxWidth);
                    
                    if (IsHorizontal)
                    {
                        RectTransform.offsetMax = new Vector2(RectTransform.offsetMax.x, -fillAmount);
                    }
                    else
                    {
                        RectTransform.offsetMax = new Vector2(-fillAmount, RectTransform.offsetMax.y);
                    } 
                });
        }
        
        [Button]
        public void AnimateFillAmount(float value,float duration)
        {
            DOTween.To(() => _fillPercentage, x => _fillPercentage = x, value, duration)
                .OnUpdate(() =>
                {
                    float maxWidth = MaxWidth - (MinClampValue * MaxWidth);
                    if (value == 0)
                        maxWidth = MaxWidth;
                    
                    var fillAmount = maxWidth - (maxWidth * _fillPercentage);
                    fillAmount = Mathf.Clamp(fillAmount, 0, MaxWidth);
                    
                    if (IsHorizontal)
                    {
                        RectTransform.offsetMax = new Vector2(RectTransform.offsetMax.x, -fillAmount);
                    }
                    else
                    {
                        RectTransform.offsetMax = new Vector2(-fillAmount, RectTransform.offsetMax.y);
                    } 
                });
        }

        public Tween TweenAnimateFillAmount(float value, float duration)
        {
            return DOTween.To(() => _fillPercentage, x => _fillPercentage = x, value, duration).SetEase(Ease.Linear)
                .OnUpdate(() =>
                {
                    float maxWidth = MaxWidth - (MinClampValue * MaxWidth);
                    if (value == 0)
                        maxWidth = MaxWidth;

                    var fillAmount = maxWidth - (maxWidth * _fillPercentage);
                    fillAmount = Mathf.Clamp(fillAmount, 0, MaxWidth);

                    if (IsHorizontal)
                    {
                        RectTransform.offsetMax = new Vector2(RectTransform.offsetMax.x, -fillAmount);
                    }
                    else
                    {
                        RectTransform.offsetMax = new Vector2(-fillAmount, RectTransform.offsetMax.y);
                    }
                });
        }

        public float GetFillAmount()
        {
            return _fillPercentage;
        }
    }
}