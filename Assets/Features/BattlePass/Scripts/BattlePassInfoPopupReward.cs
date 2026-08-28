using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace BattlePass
{
    public class BattlePassInfoPopupReward : MonoBehaviour
    {
        [SerializeField] private Image Icon;
        [SerializeField] private TextMeshProUGUI AmountText;

        public void Init(Sprite icon, string amountText)
        {
            Icon.sprite = icon;
            AmountText.text = amountText;
            gameObject.SetActive(true);
        }
    }
}