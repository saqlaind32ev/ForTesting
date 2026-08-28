using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace PoolParty
{
    public class PoolPartyFtue : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextMeshProUGUI RewardAmountText;
        [SerializeField] private RectTransform[] TutorialObjectsRect;
        [SerializeField] private RectTransform[] FloaterRects;
        [SerializeField] private RectTransform UserProfilesRect;
        [SerializeField] private RectTransform RewardRect;
        [SerializeField] private Button FullscreenButton;
        
        [Header("Objects")]
        [SerializeField] private PoolPartyFloater PoolPartyFloater;
        [SerializeField] private PoolPartySystem PoolPartySystem;

        private int _currentIndex;
        private Transform _userProfilesParent;
        private Transform _rewardParent;
        private int _userProfileIndex;
        private int _rewardIndex;

        #region Mono Methods

        private void OnEnable()
        {
            FullscreenButton.onClick.AddListener(OnFullscreenButtonPressed);
            
            _currentIndex = 0;
        }

        private void OnDisable()
        {
            FullscreenButton.onClick.RemoveListener(OnFullscreenButtonPressed);
        }

        #endregion

        #region Public Methods

        public void PlayFtue()
        {
            RewardAmountText.text = $"{PoolPartySystem.TotalRewardAmount}";
            gameObject.SetActive(true);
            OnButtonPressed();
        }

        #endregion

        #region Private Methods

        private void OnButtonPressed()
        {
            if (_currentIndex >= TutorialObjectsRect.Length)
            {
                RewardRect.SetParent(_rewardParent);
                RewardRect.SetSiblingIndex(_rewardIndex);
                FtueCompleted();
                return;
            }

            if (_currentIndex > 0)
            {
                TutorialObjectsRect[_currentIndex - 1].gameObject.SetActive(false);
            }

            if (_currentIndex == 0)
            {
                _userProfilesParent = UserProfilesRect.parent;
                _userProfileIndex = UserProfilesRect.GetSiblingIndex();
                UserProfilesRect.SetParent(TutorialObjectsRect[_currentIndex]);
            }
            else
            {
                UserProfilesRect.SetParent(_userProfilesParent);
                UserProfilesRect.SetSiblingIndex(_userProfileIndex);
            }

            if (_currentIndex == 2)
            {
                _rewardParent = RewardRect.parent;
                _rewardIndex = RewardRect.GetSiblingIndex();
                RewardRect.SetParent(TutorialObjectsRect[_currentIndex]);
            }

            TutorialObjectsRect[_currentIndex].gameObject.SetActive(true);
            ShowFloater();
            ++_currentIndex;
        }
        
        private void ShowFloater()
        {
            FloaterNotchPosition notchPosition = FloaterNotchPosition.Center;
            FloaterViewReason reason = FloaterViewReason.Waypoint;
            RectTransform rect = FloaterRects[_currentIndex];

            switch (_currentIndex)
            {
                case 0:
                    reason = FloaterViewReason.StartPoint;
                    notchPosition = FloaterNotchPosition.Right;
                    break;
                case 1:
                    transform.SetSiblingIndex(2);
                    reason = FloaterViewReason.Waypoint;
                    notchPosition = FloaterNotchPosition.Left;
                    break;
                case 2:
                    reason = FloaterViewReason.Reward;
                    notchPosition = FloaterNotchPosition.InvertCenter;
                    break;
            }

            PoolPartyFloater.Show(reason, rect, notchPosition);
        }

        private void FtueCompleted()
        {
            PoolPartyFloater.Hide();
            gameObject.SetActive(false);
        }

        #endregion
        
        #region Button Callbacks

        private void OnFullscreenButtonPressed()
        {
            OnButtonPressed();
        }
        
        #endregion
    }
}