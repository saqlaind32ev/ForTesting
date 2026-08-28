using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Loading
{
    public class LoadingProgressBar : MonoBehaviour
    {
        [SerializeField] Slider Slider;
        [SerializeField] TextMeshProUGUI ProgressText;

        public void SetFillAmount(float value)
        {
            float val = Mathf.Clamp(value, 0f, 1f);
            Slider.value = val;
            int convertedValue = (int)(val * 100);
            ProgressText.text = convertedValue.ToString() + "%";
        }
    }
}
