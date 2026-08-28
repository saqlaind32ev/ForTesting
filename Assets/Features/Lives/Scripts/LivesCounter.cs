using System;
using UnityEngine;
using UnityEngine.UI;

using TMPro;
using DG.Tweening;

using Core.Utils;
using Economy;
using UI;

namespace Lives
{
    public class LivesCounter : MonoBehaviour
    {
        [Header("UI Refs")] 
        [SerializeField] private RectTransform RectTransform;
        [SerializeField] private TextMeshProUGUI RemainingTimeText;
        [SerializeField] private TextMeshProUGUI LivesCountText;
        [SerializeField] private GameObject LivesInfinityState;
        [SerializeField] private GameObject AddIcon;
        [SerializeField] private Button LiveCounterButton;
        [SerializeField] private GameObject LivesContainer;
        
        [Header("Backgrounds")]
        [SerializeField] private Image SandBgImage;
        [SerializeField] private Image NeutralBgImage;
        [SerializeField] private Image ShopBgImage;

        [Header("Prefabs")]
        [SerializeField] private RectTransform LoseLifePrefab;
        
        [Header("Objects")]
        [SerializeField] private LifeSystem LifeSystem;

        #region Private Variables

        private int _currentLives;
        private bool _isInteractable;
        private Vector3 _startPosition;
        private Sequence _loseLifeSequence;
        private Sequence _switchSequence;
        private GameObject _loseLifeObject;

        private const float HorizontalOffset = 167.5f;

        #endregion

        #region Properties

        private string RemainingTime => CustomUtilities.TimeFromSecondsDoubleLetter(LifeSystem.GetRemainingTime());
        private int MaxLivesCount => LifeSystem.MaxLivesCount;
        private int CurrentLivesCount => LifeSystem.GetLivesCount();

        #endregion

        #region Mono Methods

        private void Start()
        {
            _startPosition = RectTransform.anchoredPosition;
        }

        private void OnEnable()
        {
            LiveCounterButton.onClick.AddListener(OnLivesCounterButtonPressed);
            EconomyAnimationEvents.PlayLivesCounterJumpAnim += CounterJumpAnimation;
            EconomyAnimationEvents.PlayLivesCounterLoseAnim += CounterLoseAnimation;
        }

        private void OnDisable()
        {
            LiveCounterButton.onClick.RemoveListener(OnLivesCounterButtonPressed);
            EconomyAnimationEvents.PlayLivesCounterJumpAnim -= CounterJumpAnimation;
            EconomyAnimationEvents.PlayLivesCounterLoseAnim -= CounterLoseAnimation;
            
            _switchSequence?.Kill();
            _loseLifeSequence?.Kill();
        }

        #endregion

        #region Private Functions

        private void Update()
        {
            _currentLives = CurrentLivesCount;
            if (LifeSystem.IsInfiniteLivesBoosterActive)
            {
                LivesInfinityState.SetActive(true);
                LivesCountText.gameObject.SetActive(false);
                AddIcon.SetActive(false);
                RemainingTimeText.text = $"{RemainingTime}";
            }
            else if (_currentLives == MaxLivesCount)
            {
                LivesInfinityState.SetActive(false);
                RemainingTimeText.gameObject.SetActive(true);
                LivesCountText.gameObject.SetActive(true);
                RemainingTimeText.text = "FULL";
                LivesCountText.text = Mathf.Clamp(_currentLives, 0, MaxLivesCount).ToString();
                AddIcon.SetActive(false);
            }
            else
            {
                LivesInfinityState.SetActive(false);
                RemainingTimeText.gameObject.SetActive(true);
                LivesCountText.gameObject.SetActive(true);
                LivesCountText.text = Mathf.Clamp(_currentLives, 0, MaxLivesCount).ToString();
                RemainingTimeText.text = RemainingTime;
            }
        }
        
        private void CounterJumpAnimation()
        {
            RectTransform.DOKill();
            RectTransform.DOJumpAnchorPos(RectTransform.anchoredPosition, 10, 1, 0.1f)
                .OnKill(() => RectTransform.anchoredPosition = _startPosition);
        }

        private void CounterLoseAnimation()
        {
            var startScale = RectTransform.localScale;
            RectTransform.DOKill();
            RectTransform.DOPunchScale(new Vector3(0.2f, 0.2f, 0.2f), 0.5f, 7, 0.5f)
                .OnKill(() => RectTransform.localScale = startScale);
        }
        
        private void CounterLoseFloaterAnimation()
        {
            if (_loseLifeObject != null)
                Destroy(_loseLifeObject);
            
            var loseLife = Instantiate(LoseLifePrefab, GlobalView.GlobalViewTransform);
            _loseLifeObject = loseLife.gameObject;
            loseLife.position = RectTransform.position;
            var startPos = loseLife.localPosition;
            
            _loseLifeSequence?.Kill();
            _loseLifeSequence = DOTween.Sequence();
            _loseLifeSequence.Append(loseLife.DOLocalMoveY(startPos.y + 200, 1.5f))
                .SetEase(Ease.InQuad)
                .OnComplete(() => Destroy(loseLife.gameObject));
            
            _loseLifeSequence.Play();
        }

        private void SwitchBgImage(bool isInteractable, bool isInStore)
        {
            _switchSequence?.Kill();
            _switchSequence = DOTween.Sequence();
            
            var sandBgTargetFade = isInteractable ? 1 : 0;
            var neutralBgTargetFade = !isInteractable && !isInStore ? 1 : 0;
            var shopBgTargetFade = !isInteractable && isInStore ? 1 : 0;
            
            _switchSequence.Append(SandBgImage.DOFade(sandBgTargetFade, 0.05f));
            _switchSequence.Join(NeutralBgImage.DOFade(neutralBgTargetFade, 0.05f));
            _switchSequence.Append(ShopBgImage.DOFade(shopBgTargetFade, 0.05f));
            
            _switchSequence.OnKill(() =>
            {
                var sandBgColor = SandBgImage.color;
                sandBgColor.a = sandBgTargetFade;
                SandBgImage.color = sandBgColor;
                
                var neutralBgColor = NeutralBgImage.color;
                neutralBgColor.a = neutralBgTargetFade;
                NeutralBgImage.color = neutralBgColor;
            });
            
            _switchSequence.Play();
        }

        #endregion
        
        #region Public Functions
        
        public void SetState(bool state, bool isSingleCounter = false)
        {
            LivesContainer.SetActive(state);
            var targetPositionX = isSingleCounter ? 0 : HorizontalOffset;
            RectTransform.anchoredPosition = new Vector2(targetPositionX, RectTransform.anchoredPosition.y);
        }

        public void SetUIState(bool isInteractable, bool isInStore)
        {
            _isInteractable = isInteractable;
            AddIcon.SetActive(isInteractable);
            UpdateBackground(isInStore);
        }
        
        public void UpdateBackground(bool isInStore)
        {
            SwitchBgImage(_isInteractable, isInStore);
        }
        
        #endregion
        
        #region Button Callbacks

        private void OnLivesCounterButtonPressed()
        {
            GlobalView.GlobalViewListener.LivesTapped();
        }
        
        #endregion
    }
}