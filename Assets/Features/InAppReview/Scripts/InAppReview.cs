using System.Collections;

using UnityEngine;
#if UNITY_EDITOR || UNITY_ANDROID
using Google.Play.Review;
#endif
#if UNITY_IOS
using UnityEngine.iOS;
#endif

using Mindstorm.Variables;

namespace Utilities
{
    //[CreateAssetMenu(fileName = "AndroidInAppReview", menuName = "Utilities/AndroidInAppReview")]
    public class InAppReview : ScriptableObject
    {
        [Header("Variables")] 
        [SerializeField] private Int GameLevel;
        [SerializeField] private Int LevelToReview;

        #region Public Functions
        
        public void LoadRequestInfo()
        {
#if UNITY_EDITOR || UNITY_ANDROID
            if(!CanLoadRating()) return;
            if (_playReviewInfo != null) return;

            _reviewManager = new ReviewManager();
            Feedbacks.Instance.StartCoroutine(RequestInfoCoroutine());
#endif
        }

        public void TriggerInAppRatingFlow()
        {
#if UNITY_EDITOR || UNITY_ANDROID
            if (GameLevel.GetValue() == LevelToReview.GetValue())
            {
                Debug.Log(
                    $"Requesting Rating :: ReviewManager {_reviewManager == null} || PlayReview :: {_playReviewInfo == null}");
                if (_reviewManager == null || _playReviewInfo == null)
                {
                    Debug.Log($"Requesting Rating :: ReviewManager || PlayReview :: NULL");
                    OpenAppURL();
                    return;
                }

                Feedbacks.Instance.StartCoroutine(InAppReviewCoroutine());
            }
#endif

#if UNITY_IOS

            if (GameLevel.GetValue() == LevelToReview.GetValue())
            {
                Device.RequestStoreReview();
            }
#endif
        }

        #endregion
        
        #region Private Functions

#if UNITY_EDITOR || UNITY_ANDROID

        private ReviewManager _reviewManager = null;
        private PlayReviewInfo _playReviewInfo = null;
        private bool CanLoadRating()
        {
            var level = GameLevel.GetValue();
            var levelToReview = LevelToReview.GetValue();
            return (level == levelToReview - 1) || (level == levelToReview);
        }

        private IEnumerator RequestInfoCoroutine()
        {
            var requestFlowOperation = _reviewManager.RequestReviewFlow();
            yield return requestFlowOperation;
            if (requestFlowOperation.Error != ReviewErrorCode.NoError)
            {
                Debug.Log($"****************GoogleInApp Review : RequestingInAppReviewFlow() : SUCCESSS");
                yield break;
            }
            else
            {
                Debug.Log(
                    $"****************GoogleInApp Review : RequestingInAppReviewFlow() : {requestFlowOperation.Error}");
            }

            _playReviewInfo = requestFlowOperation.GetResult();
        }

        private IEnumerator InAppReviewCoroutine()
        {
#if UNITY_ANDROID
            var launchFlowOperation = _reviewManager.LaunchReviewFlow(_playReviewInfo);
            yield return launchFlowOperation;
            _playReviewInfo = null; // Reset the object
            if (launchFlowOperation.Error != ReviewErrorCode.NoError)
            {
                Debug.Log(
                    $"****************GoogleInApp Review : LaunchingInAppReviewFlow() : {launchFlowOperation.Error}");
                yield break;
            }
            else
            {
                Debug.Log(
                    $"****************GoogleInApp Review : LaunchingInAppReviewFlow() : {launchFlowOperation.Error}");
                //OpenAppURL();
            }
#elif UNITY_IOS
            Device.RequestStoreReview();
            yield break;
#endif
        }

        private void OpenAppURL()
        {
            Application.OpenURL(
                "https://play.google.com/store/apps/details?id=com.mindstorm.sandflow");
        }
#endif

        #endregion
    }
}