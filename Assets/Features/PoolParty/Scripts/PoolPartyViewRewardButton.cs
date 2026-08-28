using UnityEngine;
using UnityEngine.UI;

namespace PoolParty
{
    public class PoolPartyViewRewardButton : MonoBehaviour
    {
        [SerializeField] private RectTransform Rect;
        [SerializeField] private Button RewardButton;
        [SerializeField] private PoolPartyFloater PoolPartyFloater;
        [SerializeField] private FloaterNotchPosition FloaterNotchPosition;

        #region Mono Methods

        private void OnEnable()
        {
            RewardButton.onClick.AddListener(OnRewardButtonPressed);
        }

        private void OnDisable()
        {
            RewardButton.onClick.RemoveListener(OnRewardButtonPressed);
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnRewardButtonPressed()
        {
            FloaterViewReason reason = FloaterViewReason.Reward;
            PoolPartyFloater.Show(reason, Rect, FloaterNotchPosition);
        }
        
        #endregion
    }
}

