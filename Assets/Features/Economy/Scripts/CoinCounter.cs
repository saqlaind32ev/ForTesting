using DG.Tweening;
using TMPro;
using UI;
using UnityEngine;
using UnityEngine.UI;

namespace Economy
{
    public class CoinCounter : MonoBehaviour
    {
        [Header( "UI Refs")]
        [SerializeField] private RectTransform RectTransform;
        [SerializeField] private TextMeshProUGUI AmountText;
        [SerializeField] private Button CoinCounterButton;
        [SerializeField] private GameObject PlusIcon;
        [SerializeField] private GameObject CoinContainer;
        
        [Header("Backgrounds")]
        [SerializeField] private Image SandBgImage;
        [SerializeField] private Image NeutralBgImage;
        [SerializeField] private Image ShopBgImage;
        
        [Header( "Objects")]
        [SerializeField] private Coin Coin;
        [SerializeField] private CoinCounterProductionConfig AnimationConfig;

        #region Private Variables

        private int _previousCount;
        private int _collectedCoins;
        private bool _isInteractable;
        private Sequence _sequence;
        private Sequence _switchSequence;
        private Vector3 _startPosition;
        
        private const float HorizontalOffset = -151f;

        #endregion

        #region Monocalls

        private void Start()
        {
            _startPosition = RectTransform.anchoredPosition;
        }

        private void OnEnable()
        {
            Coin.CoinUpdated += CoinsUpdated;
            AmountText.text = $"{Coin.GetValue()}";
            EconomyAnimationEvents.PlayCoinCounterJumpAnim += CounterJumpAnimation;
            EconomyAnimationEvents.PlayCoinTextAnim += PlayTextAnimation;
            EconomyAnimationEvents.PlayCoinTextUpdateAnim += UpdateCounter;
            
            CoinCounterButton.onClick.AddListener(OnCoinCounterButtonPressed);
        }

        private void OnDisable()
        {
            Coin.CoinUpdated -= CoinsUpdated;
            EconomyAnimationEvents.PlayCoinCounterJumpAnim -= CounterJumpAnimation;
            EconomyAnimationEvents.PlayCoinTextAnim -= PlayTextAnimation;
            EconomyAnimationEvents.PlayCoinTextUpdateAnim -= UpdateCounter;
            
            CoinCounterButton.onClick.RemoveListener(OnCoinCounterButtonPressed);
            
            _sequence.Kill();
            _switchSequence?.Kill();
        }
        
        #endregion

        #region Private Functions
        
        private void UpdateCounter()
        {
            var targetValue = Coin.GetValue();
            var startingValue = _previousCount;
            DOTween.To(() => startingValue, x => startingValue = x, targetValue, 1f).SetDelay(0.4f)
                .OnUpdate(() =>
                {
                    AmountText.text = $"{startingValue}";

                });
        }
        
        private void CounterJumpAnimation()
        {
            RectTransform.DOJumpAnchorPos(RectTransform.anchoredPosition, AnimationConfig.JumpPower, AnimationConfig.NumberOfJumps, AnimationConfig.JumpDuration)
                .OnKill(() => RectTransform.anchoredPosition = _startPosition);
        }
        
        private void PlayTextAnimation()
        {
            _collectedCoins = Coin.GetValue() - _previousCount;
            UpdateCounter();
   
            _sequence = DOTween.Sequence();
            _sequence.AppendInterval(AnimationConfig.TextAnimStartDelay * 0.6f);
            _sequence.AppendInterval(AnimationConfig.Interval);
            _sequence.Play();
        }

        private void CoinsUpdated(int coinAmountUpdated,bool coinRemoved)
        {
            _previousCount = Coin.GetValue() - (coinAmountUpdated);
            if (coinRemoved) UpdateCounter();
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
            CoinContainer.SetActive(state);
            var targetPositionX = isSingleCounter ? 0 : HorizontalOffset;
            RectTransform.anchoredPosition = new Vector2(targetPositionX, RectTransform.anchoredPosition.y);
        }

        public void SetUIState(bool isInteractable, bool isInStore)
        {
            _isInteractable = isInteractable;
            PlusIcon.SetActive(isInteractable);
            UpdateBackground(isInStore);
        }

        public void UpdateBackground(bool isInStore)
        {
            SwitchBgImage(_isInteractable, isInStore);
        }

        #endregion
        
        #region Button Callbacks

        private void OnCoinCounterButtonPressed()
        {
            GlobalView.GlobalViewListener.CoinsTapped();
        }
        
        #endregion
    }
}