using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.UI;

namespace PoolParty
{
    public class PoolPartyWayPoint : MonoBehaviour
    {
        [SerializeField] private bool IsStartingPoint;
        [ShowIf("@!IsStartingPoint")][SerializeField] private Animator StoneAnimator;
        [SerializeField] private RectTransform WayPointRect;
        [SerializeField] private RectTransform[] NearFallPoints;
        [SerializeField] private Button WaypointButton; 
        [SerializeField] private PoolPartyFloater PoolPartyFloater;
        [SerializeField] private FloaterNotchPosition FloaterNotchPosition;

        private bool _hasPlayers;
        private bool _canShowFloater = true;

        private static readonly int STONE_DROWNING = Animator.StringToHash("CloudQuestStone-GoingDown");

        #region Mono Methods

        private void OnEnable()
        {
            WaypointButton.onClick.AddListener(OnWaypointButtonPressed);
        }

        private void OnDisable()
        {
            WaypointButton.onClick.RemoveListener(OnWaypointButtonPressed);
        }

        #endregion
        
        #region Public Methods/Properties

        public RectTransform Rect
        {
            get
            {
                return WayPointRect;
            }
        }

        public RectTransform[] FallPoints
        {
            get
            {
                return NearFallPoints;
            }
        }

        public bool HasPlayers
        {
            get
            {
                return _hasPlayers;
            }

            set
            {
                _hasPlayers = value;
            }
        }

        public bool IsStartPoint
        {
            get
            {
                return IsStartingPoint;
            }
        }

        public void Hide()
        {
            if (!IsStartingPoint)
                StoneAnimator.gameObject.SetActive(false);

            gameObject.SetActive(false);
        }

        public void MarkToHideFloater()
        {
            _canShowFloater = false;
        }

        public void PlayDrowningAnimation()
        {
            if (IsStartingPoint) return;

            StoneAnimator.Play(STONE_DROWNING);
        }
        
        #endregion
        
        #region Button Callbacks
        
        private void OnWaypointButtonPressed()
        {
            if (!_canShowFloater) return;

            FloaterViewReason reason = IsStartingPoint ? FloaterViewReason.StartPoint : (HasPlayers ? FloaterViewReason.Players : FloaterViewReason.Waypoint);

            PoolPartyFloater.Show(reason, Rect, FloaterNotchPosition);
        }
        
        #endregion
    }
}