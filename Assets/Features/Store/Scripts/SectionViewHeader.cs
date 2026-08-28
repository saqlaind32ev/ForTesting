using System.Collections;

using TMPro;
using UnityEngine;
using Sirenix.OdinInspector;

using Mindstorm.CustomExtensions;

namespace Monetization
{
    public class SectionViewHeader : MonoBehaviour
    {
        [SerializeField] private SectionView SectionView;
        [SerializeField] private CanvasGroup CanvasGroup;
        [SerializeField] private TextMeshProUGUI TitleTxt;
        [SerializeField] private RectTransform LeftDividerRect;
        [SerializeField] private RectTransform RightDividerRect;

        #region Private Static Variables

        private static readonly int DEFAULT_MAX_WIDTH = 450;
        private static readonly float WIDTH_PER_CHARACTER = 16.7f;

        #endregion

        #region Monocalls

        private IEnumerator Start()
        {
            CanvasGroup.alpha = 0;

            yield return null;

            if (!SectionView.CanShowHeader)
            {
                gameObject.SetActive(false);
                yield break;
            }

            gameObject.SetActive(true);
            Calculate();
            CanvasGroup.alpha = 1;
        }

        #endregion

        #region Private Functions

        [Button]
        private void Calculate()
        {
            var sectionTitle = SectionView.Title;
            var newWidth = DEFAULT_MAX_WIDTH - (WIDTH_PER_CHARACTER * sectionTitle.Length);
            
            LeftDividerRect.SetWidth(newWidth);
            RightDividerRect.SetWidth(newWidth);
        }

        #endregion
    }
}