using UnityEngine;
using TMPro;
using DG.Tweening;
using Mindstorm.CustomExtensions;

namespace PoolParty
{
    #region Enums

    public enum FloaterViewReason
    {
        None,
        StartPoint,
        Players,
        Waypoint,
        Reward
    }

    public enum FloaterNotchPosition
    {
        Center,
        Left,
        Right,
        InvertCenter
    }

    #endregion
    
    public class PoolPartyFloater : MonoBehaviour
    {
        [Header("Container Offsets")]
        [SerializeField] private float TopOffset;
        [SerializeField] private float LeftOffset;
        [SerializeField] private float RightOffset;
        [SerializeField] private float BottomOffset;

        [Header("Notch Positions")]
        [SerializeField] private Vector3 NotchLeftPosition;
        [SerializeField] private Vector3 NotchRightPosition;
        [SerializeField] private Vector3 NotchCenterPosition;
        [SerializeField] private Vector3 NotchInvertCenterPosition;

        [Header("RectTransforms")]
        [SerializeField] private RectTransform NotchRect;
        [SerializeField] private RectTransform ContainerRect;
        
        [Header("TextFields")]
        [SerializeField] private TextMeshProUGUI FloaterText;

        [Header("Objects")] 
        [SerializeField] private PoolPartySystem PoolPartySystem; 
        [SerializeField] private PoolPartyAnimationConfig PoolPartyAnimationConfig;

        private RectTransform _currentShowRect;

        #region Public Methods

        public void Show(FloaterViewReason reason, RectTransform transform, FloaterNotchPosition notchPosition)
        {
            if (_currentShowRect == transform ||
                PoolPartySystem.CurrentEventMacroState != PoolPartyMacroState.Active)
            {
                Hide();
                return;
            }
            Haptics.HapticsSystem.PlaySelectionHaptic();
            Feedbacks.Instance.ButtonClick.PlayFeedbacks();
            _currentShowRect = transform;

            ContainerRect.SetScale(0);

            SetupUI(notchPosition);
            SetupText(reason);

            gameObject.SetActive(true);
            ContainerRect.DOScale(Vector3.one, PoolPartyAnimationConfig.FloaterScaleUpDuration)
                .SetEase(PoolPartyAnimationConfig.FloaterShowEase);
        }

        public void Hide()
        {
            _currentShowRect = null;
            gameObject.SetActive(false);
        }

        #endregion

        #region Private Methods

        private void SetupUI(FloaterNotchPosition notchPosition)
        {
            Quaternion notchRotation = NotchRect.localRotation;
            notchRotation.z = notchPosition == FloaterNotchPosition.InvertCenter ? 180f : 0f;

            Vector3 notchPos;
            Vector3 containerPos = _currentShowRect.localPosition;

            switch (notchPosition)
            {
                case FloaterNotchPosition.Left:
                    notchPos = NotchLeftPosition;
                    containerPos.x += LeftOffset;
                    containerPos.y += BottomOffset;
                    break;
                case FloaterNotchPosition.Right:
                    notchPos = NotchRightPosition;
                    containerPos.x += RightOffset;
                    containerPos.y += BottomOffset;
                    break;
                case FloaterNotchPosition.InvertCenter:
                    notchPos = NotchInvertCenterPosition;
                    containerPos.y += TopOffset;
                    break;
                case FloaterNotchPosition.Center:
                default:
                    notchPos = NotchCenterPosition;
                    containerPos.y += BottomOffset;
                    break;
            }

            NotchRect.localPosition = notchPos;
            NotchRect.localRotation = notchRotation;
            ContainerRect.localPosition = containerPos;
        }

        private void SetupText(FloaterViewReason reason)
        {
            switch (reason)
            {
                case FloaterViewReason.StartPoint:
                    FloaterText.text = $"There are {PoolPartySystem.UserCount} players in the challenge!";
                    break;
                case FloaterViewReason.Players:
                    FloaterText.text = $"{PoolPartySystem.UserCount} players left!";
                    break;
                case FloaterViewReason.Waypoint:
                    FloaterText.text = "Beat levels on your first try to advance to the next steps!";
                    break;
                case FloaterViewReason.Reward:
                    FloaterText.text = "The grand prize will be shared equally between winners!";
                    break;
                case FloaterViewReason.None:
                default:
                    FloaterText.text = "No valid floater reason found!";
                    break;
            }
        }

        #endregion
    }
}