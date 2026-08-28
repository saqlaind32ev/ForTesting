using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Mindstorm.CustomExtensions;
using UI;

namespace PoolParty
{
    public class PoolPartyMatchMakingView : PoolPartyPopup
    {
        [Header("GameObjects")] 
        [SerializeField] private GameObject CloseButtonGameObject;
        [SerializeField] private GameObject CollectionParticlesGameObject;

        [Header("Buttons")]
        [SerializeField] private Button CloseButton;

        [Header("Images")]
        [SerializeField] private Image TitleImage;

        [Header("RectTransforms")]
        [SerializeField] private RectTransform RewardContainer;
        [SerializeField] private RectTransform[] ObjectsToScale;

        [Header("TextFields")]
        [SerializeField] private TextMeshProUGUI PlayersCountText;

        [Header("Cards")]
        [SerializeField] private PoolPartyUserCard[] UserCards;

        private static PoolPartyMatchMakingView _loadedPrefab;

        private Tween _textTween;
        private Tween _cardScaleTween;
        private Tween _objectScaleTween;
        private Action _viewCloseCallback;
        private Coroutine _viewAnimationCoroutine;
        private MainMenu.IMainMenuView _mainMenuListener;
        private GameObject _rewardObject;

        #region Public Methods

        public static PoolPartyMatchMakingView Create(MainMenu.IMainMenuView listener, Action viewCloseCallback)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<PoolPartyMatchMakingView>("PoolPartyMatchMakingView");
            }

            var view = Instantiate(_loadedPrefab);
            view.Init(listener, viewCloseCallback);
            listener?.ViewOpened(view);

            return view;
        }

        #endregion

        #region Protected Methods

        protected override void PopupOnEnable()
        {
            base.PopupOnEnable();
            CloseButton.onClick.AddListener(OnCloseButtonPressed);
        }
        
        protected override void PopupOnDisable()
        {
            base.PopupOnDisable();
            CloseButton.onClick.RemoveListener(OnCloseButtonPressed);
            _textTween?.Kill();
            _cardScaleTween?.Kill();
            _objectScaleTween?.Kill();
        }

        protected override void SetupView()
        {
            base.SetupView();

            for (int i = 0; i < ObjectsToScale.Length; i++)
            {
                ObjectsToScale[i].SetScale(0);
            }

            ApplyTheme();
            InitializePlayersCards();
            StartViewAnimationCoroutine();
        }

        public override void OnCloseButtonPressed()
        {
            base.OnCloseButtonPressed();
            _mainMenuListener?.ViewClosed();
            _viewCloseCallback?.Invoke();
            GlobalView.UpdateGlobalView(GlobalViewState.Previous, GlobalViewAnimationType.None);
        }

        protected override void StopCoroutines()
        {
            base.StopCoroutines();
            StopViewAnimationCoroutine();
        }

        #endregion

        #region Private Methods

        private void Init(MainMenu.IMainMenuView listener, Action viewCloseCallback)
        {
            _mainMenuListener = listener;
            _viewCloseCallback = viewCloseCallback;
            
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
        }

        private void ApplyTheme()
        {
            var theme = PoolPartySystem.GetTheme();

            TitleImage.sprite = theme.ThemeData.TitleSprite;

            if (_rewardObject == null)
            {
                _rewardObject = Instantiate(theme.ThemeData.RewardPrefab, RewardContainer);
            }
        }

        private void InitializePlayersCards()
        {
            for (var i = UserCards.Length - 2; i >= 0; i--)
            {
                if (i >= PoolPartySystem.Entities.Count) break;

                PoolPartyEntityData entity = PoolPartySystem.Entities[i];

                UserCards[i].SetupCard(entity.AvatarID, entity.FrameID, false, "", entity.UnlockedFrameIds);
                UserCards[i].transform.localScale = PoolPartyAnimationConfig.UserCardMinScale;
            }

            UserCards[UserCards.Length - 1].SetupCard(true);
            UserCards[UserCards.Length - 1].transform.localScale = PoolPartyAnimationConfig.UserCardMinScale;
        }
        
        private void StartViewAnimationCoroutine()
        {
            if (_viewAnimationCoroutine != null) return;

            _viewAnimationCoroutine = StartCoroutine(ViewAnimation());
        }

        private void StopViewAnimationCoroutine()
        {
            if (_viewAnimationCoroutine == null) return;

            StopCoroutine(_viewAnimationCoroutine);
            _viewAnimationCoroutine = null;
        }

        private void PlayPlayersCountTextAnimation()
        {
            if (PlayersCountText == null) return;
            
            var playersCount = 1;

            _textTween = DOVirtual.Int(playersCount, PoolPartySystem.MaxUsers,
                PoolPartyAnimationConfig.UsersTextCounterDuration,
                UpdatePlayerCountText)
                .OnComplete(() =>
                {
                    PoolPartySounds.PlaySparklePopSound();
                    CollectionParticlesGameObject.SetActive(true);
                });
        }

        private void UpdatePlayerCountText(int val)
        {
            PlayersCountText.text = $"{val} / {PoolPartySystem.MaxUsers}";
        }

        #endregion

        #region IEnumerators

        private IEnumerator ViewAnimation()
        {
            CloseButtonGameObject.SetActive(false);

            yield return ScaleAnimation();
            
            PlayPlayersCountTextAnimation();

            DOVirtual.DelayedCall(PoolPartyAnimationConfig.ContinueButtonShowDelay, () =>
            {
                CloseButtonGameObject.SetActive(true);
            });
            
            yield return PlayPlayersSpawningAnimation();

            _viewAnimationCoroutine = null;

            yield return null;
        }

        private IEnumerator ScaleAnimation()
        {
            yield return new WaitForSeconds(PoolPartyAnimationConfig.ObjectsScaleInitialDelay);

            float duration = PoolPartyAnimationConfig.ObjectsScaleDuration;
            WaitForSeconds waitSeconds = new WaitForSeconds(duration);

            for (int i = 0; i < ObjectsToScale.Length; i++)
            {
                _objectScaleTween = ObjectsToScale[i].DOScale(Vector3.one, duration)
                    .SetEase(PoolPartyAnimationConfig.ObjectsScaleEase);

                PoolPartySounds.PlayUIAppearSound();

                yield return waitSeconds;
            }

            yield break;
        }
        
        private IEnumerator PlayPlayersSpawningAnimation()
        {
            var individualScaleDuration =
                PoolPartyAnimationConfig.UserCardScaleDuration / UserCards.Length;

            var waitSeconds = new WaitForSeconds(individualScaleDuration);
            
            for (int i = UserCards.Length - 1; i >= 0; i--)
            {
                _cardScaleTween = UserCards[i].transform.DOScale(PoolPartyAnimationConfig.UserCardMaxScale,
                    individualScaleDuration)
                    .SetEase(PoolPartyAnimationConfig.UserCardScaleEase);

                PoolPartySounds.PlayCardPopSound();

                yield return waitSeconds;
            }
        }

        #endregion
    }
}