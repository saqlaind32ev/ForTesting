using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Mindstorm.CustomExtensions;
using Mindstorm.Variables;
using Profile;
using UI;

namespace PoolParty
{
    public class PoolPartyView : PoolPartyPopup
    {
        [Header("Jump Positions")]
        [SerializeField] private PoolPartyWayPoint[] WayPoints;

        [Header("GameObjects")]
        [SerializeField] private GameObject TimerGameObject;
        [SerializeField] private GameObject HeaderGameObject;
        [SerializeField] private GameObject FailTextGameObject;
        [SerializeField] private GameObject ConfettiGameObject;

        [Header("Buttons")]
        [SerializeField] private Button InfoButton;
        [SerializeField] private Button SkipAnimationButton;
        [SerializeField] private Button CloseViewButton;
        
        [Header("TextFields")]
        [SerializeField] private TextMeshProUGUI LevelsCountText;
        [SerializeField] private TextMeshProUGUI PlayersCountText;

        [Header("Images")]
        [SerializeField] private Image TitleImage;

        [Header("RectTransforms")]
        [SerializeField] private RectTransform TopArtContainer;
        [SerializeField] private RectTransform RewardContainer;
        [SerializeField] private RectTransform LevelsCountRect;
        [SerializeField] private RectTransform CardsParentRect;
        [SerializeField] private RectTransform PlayersCountRect;
        [SerializeField] private RectTransform SkipButtonTextRect;
        [SerializeField] private RectTransform EconomyAnimationParticlesRect;

        [Header("Prefabs")]
        [SerializeField] private PoolPartyUserCard UserCardPrefab;

        [Header("Ftue")]
        [SerializeField] private PoolPartyFtue PoolPartyFtue;

        [Header("Objects")]
        [SerializeField] private UserProfile UserProfile;

        [Header("Variables")]
        [SerializeField] private DBBool PoolPartyFtueShown;

        [Header("Config")]
        [SerializeField, Range(0f, 1f)] private float DecayRateOfIncrease;
        [SerializeField] private int CircleRadius;
        [SerializeField] private int CircleRadiusOffset;
        [SerializeField] private int CardPositionYOffset;
        
        private int _oldUsersCount;
        private int _newUsersCount;
        private int _currentStreakCount;
        private bool _isAnimationPlaying;
        private bool _canCloseView = true;
        private Action _viewCloseCallback;
        private Tween _skipTextTween;
        private Tween _cardJumpSoundTween;
        private Tween _cardFallSoundTween;
        private Tween _givingRewardsTween;
        private List<int> _cardsToFallIndexes;
        private Sequence _viewAnimationSequence;
        private PoolPartyUserCard _userCard;
        private Coroutine _advancePlayersCoroutine;
        private EventViewOpenReason _viewOpenReason;
        private PoolPartyWayPoint _cardsSpawnWayPoint;
        private List<PoolPartyUserCard> _spawnedCards;
        private MainMenu.IMainMenuView _mainMenuViewListener;
        private PoolPartyInfoView _poolPartyInfoView;
        private GameObject _artObject;
        private GameObject _rewardObject;

        private const int MIN_CARDS_TO_FALL = 1;
        private const int MAX_CARDS_TO_FALL = 3;
        private const int MIN_CARDS_TO_SPAWN = 1;
        private const int MAX_CARDS_TO_SPAWN = 11;
        private const float USER_CARD_SCALE = 0.55f;

        private static PoolPartyView _loadedPrefab;

        #region Public Methods/Properties

        public static PoolPartyView Create(MainMenu.IMainMenuView listener,
            Action viewCloseCallback, int reason, int oldUsers, int newUsers)
        {
            if (!_loadedPrefab)
            {
                _loadedPrefab = Resources.Load<PoolPartyView>("PoolPartyView");
            }

            var poolPartyView = Instantiate(_loadedPrefab);
            poolPartyView.Init(listener, viewCloseCallback, reason, oldUsers, newUsers);
            listener?.ViewOpened(poolPartyView);

            return poolPartyView;
        }
        
        public void OnInfoButtonPressed()
        {
            if (_poolPartyInfoView) return;
            
            PoolPartySounds.PlayButtonClickSound();
            _poolPartyInfoView = PoolPartyInfoView.Create(ShowPlayersAndHeader);
            HidePlayersAndHeader();
        }

        public void OnSkipAnimationButtonPressed()
        {
            SkipAnimation();
        }

        public override void OnCloseButtonPressed()
        {
            if (!_canCloseView) return;

            base.OnCloseButtonPressed();

            _mainMenuViewListener?.ViewClosed();
            _mainMenuViewListener?.RefreshOfferButtons();
            _viewCloseCallback?.Invoke();
            GlobalView.UpdateGlobalView(GlobalViewState.CoinsAndLives, GlobalViewAnimationType.None);
        }

        #endregion

        #region Protected Methods/Properties

        protected override void PopupOnEnable()
        {
            base.PopupOnEnable();
            CloseViewButton.onClick.AddListener(OnCloseButtonPressed);
            InfoButton.onClick.AddListener(OnInfoButtonPressed);
            SkipAnimationButton.onClick.AddListener(OnSkipAnimationButtonPressed);
        }
        
        protected override void PopupOnDisable()
        {
            base.PopupOnDisable();
            _skipTextTween?.Kill();
            _cardJumpSoundTween?.Kill();
            _cardFallSoundTween?.Kill();
            _givingRewardsTween?.Kill();
            _viewAnimationSequence?.Kill();
            PoolPartySounds.StopSoundsAndMusic();
            
            CloseViewButton.onClick.RemoveListener(OnCloseButtonPressed);
            InfoButton.onClick.RemoveListener(OnInfoButtonPressed);
            SkipAnimationButton.onClick.RemoveListener(OnSkipAnimationButtonPressed);
        }

        protected override void Init()
        {
            Show();

            if (PoolPartySystem.IsEventFailed)
            {
                LogUIInteraction(GetUIName(), UIViewAction.open.ToString(), "pool_party_failed_view", "popup", null);
            }
            else
            {
                LogUIInteraction(GetUIName(), UIViewAction.open.ToString(), GetUIName(), "popup", null);
            }
            
        }

        protected override void SetupView()
        {
            base.SetupView();

            _currentStreakCount = PoolPartySystem.CompletedLevels;

            PoolPartySounds.PlayBackgroundMusic();

            TryChangingState();
            SetupUI();

            bool canPlayAnimation = PoolPartySystem.IsCurrentStreakGreaterThanLastSeenStreak;

            MarkWaypointsToHideFloater();
            HandleCardsSpawn(canPlayAnimation);
            HidePreviousSteps();
            PoolPartySystem.UpdateLastSeenStreakCount();
            TryShowingFtue();

            if (canPlayAnimation || IsLevelFail)
            {
                HandleCardFall();
                _isAnimationPlaying = true;
                InfoButton.gameObject.SetActive(false);
                CloseViewButton.gameObject.SetActive(false);
                PlayAdvancePlayersAnimation();
            }
            else
            {
                TryGivingRewards();
            }
        }

        protected override void UpdateDescription()
        {
            base.UpdateDescription();

            if (IsLevelFail || IsEventOver)
            {
                DescriptionText.gameObject.SetActive(false);
                FailTextGameObject.SetActive(true);
            }
        }

        protected override void StopCoroutines()
        {
            base.StopCoroutines();
            StopAdvancePlayersAnimation();
        }

        #endregion

        #region Private Methods/Properties

        private bool IsLevelComplete => _viewOpenReason == EventViewOpenReason.LevelComplete;

        private bool IsLevelFail => _viewOpenReason == EventViewOpenReason.LevelFail;

        private bool IsEventOver => _viewOpenReason == EventViewOpenReason.EventOver;

        private bool IsEventComplete => _viewOpenReason == EventViewOpenReason.EventCompleted;

        private PoolPartyWayPoint CurrentWayPoint => WayPoints[_currentStreakCount];

        private PoolPartyWayPoint NextWayPoint => WayPoints[_currentStreakCount + 1];

        private PoolPartyWayPoint PreviousWayPoint => WayPoints[_currentStreakCount - 1];

        private bool HasFtueShown
        {
            get
            {
                return PoolPartyFtueShown.GetValue();
            }

            set
            {
                PoolPartyFtueShown.SetValue(value);
            }
        }

        private void Init(MainMenu.IMainMenuView listener, Action viewCloseCallback,
            int reason, int oldUsers, int newUsers) 
        {
            _mainMenuViewListener = listener;
            _viewCloseCallback = viewCloseCallback;

            _viewOpenReason = (EventViewOpenReason)reason;
            _oldUsersCount = oldUsers;
            _newUsersCount = newUsers;
            
            GlobalView.UpdateGlobalView(GlobalViewState.None, GlobalViewAnimationType.None);
        }

        private void SetupUI()
        {
            SetViewObjectsState();
            UpdateLevelCountText();
            UpdatePlayersCountText();
            ApplyTheme();

            if (IsLevelFail || IsEventOver)
            {
                DescriptionText.gameObject.SetActive(false);
                FailTextGameObject.SetActive(true);
            }
        }

        private void ApplyTheme()
        {
            var theme = PoolPartySystem.GetTheme();

            TitleImage.sprite = theme.ThemeData.TitleSprite;
            
            if (_artObject == null)
            {
                _artObject = Instantiate(theme.ThemeData.TopArtPrefab, TopArtContainer);
            }

            if (_rewardObject == null)
            {
                _rewardObject = Instantiate(theme.ThemeData.RewardPrefab, RewardContainer);
            }
        }

        private void SetViewObjectsState()
        {
            if (InfoButton != null)
                InfoButton.gameObject.SetActive(!IsLevelFail);
            
            if (CloseViewButton != null)
                CloseViewButton.gameObject.SetActive(!IsLevelFail);

            if (TimerGameObject != null)
                TimerGameObject.SetActive(!IsLevelFail && !IsEventOver);

            if (LevelsCountRect != null)
                LevelsCountRect.gameObject.SetActive(!IsLevelFail && !IsEventOver);

            if (PlayersCountRect != null)
                PlayersCountRect.gameObject.SetActive(!IsLevelFail && !IsEventOver);
        }

        private void UpdateLevelCountText()
        {
            if (IsLevelFail || IsEventOver) return;

            LevelsCountText.text = PoolPartySystem.IsCurrentStreakGreaterThanLastSeenStreak ? 
                $"{Mathf.Clamp(PoolPartySystem.CompletedLevels - 1, 0, PoolPartySystem.MaxLevelsToComplete)}/{PoolPartySystem.MaxLevelsToComplete}" 
                : $"{PoolPartySystem.CompletedLevels}/{PoolPartySystem.MaxLevelsToComplete}";
        }

        private void UpdatePlayersCountText()
        {
            if (IsLevelFail || IsEventOver) return;

            PlayersCountText.text = $"{_oldUsersCount}/{PoolPartySystem.MaxUsers}";
        }

        private void TryChangingState()
        {
            if (IsLevelFail || IsEventOver)
            {
                PoolPartySystem.EventFailed();
                PoolPartySystem.ChangeToCooldown();
            }
        }

        private void TryGivingRewards()
        {
            if ((IsEventComplete || IsLevelComplete) && PoolPartySystem.HasPendingRewards)
            {
                _canCloseView = false;

                ConfettiGameObject.SetActive(true);
                _givingRewardsTween = DOVirtual.DelayedCall(0.2f, () =>
                {
                    HidePlayersAndHeader();
                    PoolPartyRewardView.Create(
                        () =>
                        {
                            _canCloseView = true;
                            OnCloseButtonPressed();
                        },
                        ShowPlayersAndHeader);
                });
            }
        }

        private void TryShowingFtue()
        {
            if (HasFtueShown) return;

            HasFtueShown = true;
            PoolPartyFtue.PlayFtue();
        }

        private int GetCardsToFallCount()
        {
            return Mathf.Clamp(_oldUsersCount - _newUsersCount, MIN_CARDS_TO_FALL, MAX_CARDS_TO_FALL);
        }

        private void HandleCardsSpawn(bool canPlayAnimation)
        {
            int cardsToFallCount = canPlayAnimation || IsLevelFail ? GetCardsToFallCount() : 0;
            int cardsToSpawnCount = Mathf.Clamp(_newUsersCount + cardsToFallCount, MIN_CARDS_TO_SPAWN, MAX_CARDS_TO_SPAWN);
            _cardsSpawnWayPoint = canPlayAnimation ? PreviousWayPoint : CurrentWayPoint;

            SpawnCardsInCircle(cardsToSpawnCount, _cardsSpawnWayPoint);
        }

        private void HandleCardFall()
        {
            int cardsToFallCount = GetCardsToFallCount();
            int cardsToSpawnCount = Mathf.Clamp(_newUsersCount + cardsToFallCount, MIN_CARDS_TO_SPAWN, MAX_CARDS_TO_SPAWN);

            MarkCardsToFall(IsLevelFail ? cardsToFallCount - 1 : cardsToFallCount, cardsToSpawnCount);
            PoolPartySystem.RemoveEntitiesAtIndexes(_cardsToFallIndexes);
            PoolPartySystem.RemoveEntities(_oldUsersCount - _newUsersCount - cardsToFallCount);
        }

        private void MarkCardsToFall(int cardsToFallCount, int cardsCount)
        {
            _cardsToFallIndexes = new List<int>();

            if (IsLevelFail)
                _userCard.MarkCardForFall();
            
            while (_cardsToFallIndexes.Count < cardsToFallCount)
            {
                int num = UnityEngine.Random.Range(0, cardsCount);

                if (_cardsToFallIndexes.Contains(num) ||
                    _spawnedCards[num].IsMarkedForFall ||
                    _spawnedCards[num] == _userCard) continue;
                
                _cardsToFallIndexes.Add(num);
                _spawnedCards[num].MarkCardForFall();
            }
        }

        private void SpawnCardsInCircle(int cardsToSpawnCount, PoolPartyWayPoint spawnWayPoint)
        {
            if (spawnWayPoint == null || spawnWayPoint.Rect == null
                || UserCardPrefab == null || CardsParentRect == null)
                return;

            Vector3 spawnPosition = spawnWayPoint.Rect.anchoredPosition;
            spawnPosition.y += CardPositionYOffset;

            _spawnedCards = new List<PoolPartyUserCard>();

            for (int i = 0; i < cardsToSpawnCount; i++)
            {
                Vector3 offset = GetCircleOffset(i, CircleRadiusOffset);

                PoolPartyUserCard card = Instantiate(UserCardPrefab, CardsParentRect);

                if (card == null || card.Rect == null)
                    continue;

                card.Rect.anchoredPosition3D = spawnPosition + offset;
                _spawnedCards.Add(card);
            }

            List<PoolPartyUserCard> orderedList = _spawnedCards.OrderByDescending(x => x.Rect?.anchoredPosition3D.z ?? 0).ToList();

            if (orderedList.Count <= 0)
                return;

            for (int i = 0; i < orderedList.Count; i++)
            {
                if (orderedList[i] != null)
                    orderedList[i].transform.SetSiblingIndex(i);
            }

            for (int i = 0; i < orderedList.Count - 1; i++)
            {
                if (i >= PoolPartySystem.Entities.Count)
                {
                    break;
                }

                PoolPartyEntityData entityData = PoolPartySystem.Entities[i];

                if (orderedList[i] != null)
                {
                    orderedList[i].SetupCard(entityData.AvatarID, entityData.FrameID, false, "", entityData.UnlockedFrameIds);
                }
            }

            _userCard = orderedList[orderedList.Count - 1];

            if (_userCard != null)
            {
                _userCard.SetupCard(true);
                _userCard.name = "PlayerCard";
                _userCard.Rect?.SetAnchoredPositionX(spawnPosition.x);
                _userCard.Rect?.SetScale(USER_CARD_SCALE);
            }
            

            spawnWayPoint.HasPlayers = true;
        }

        private Vector3 GetCircleOffset(int elementIndex, float radiusOffset)
        {
            float theta = elementIndex * 2 * Mathf.PI / MAX_CARDS_TO_SPAWN;
            Vector3 pos = new Vector3();
            pos.x = Mathf.Cos(theta) * (CircleRadius + radiusOffset);
            pos.z = Mathf.Sin(theta) * (CircleRadius + radiusOffset);
            float zDifference = pos.z / CircleRadius;
            pos.y = Mathf.Clamp(60 * zDifference, -20f, 60f);
            return pos;
        }

        private float DecayFunction(int timeStep)
        {
            return PoolPartyAnimationConfig.UserCardMoveInBetweenDelay *
                Mathf.Pow((1 - DecayRateOfIncrease), timeStep);
        }

        private void HidePlayersAndHeader()
        {
            HeaderGameObject.SetActive(false);
            CardsParentRect.gameObject.SetActive(false);
        }

        private void ShowPlayersAndHeader()
        {
            HeaderGameObject.SetActive(true);
            CardsParentRect.gameObject.SetActive(true);
        }

        private void MarkWaypointsToHideFloater()
        {
            for (int i = _currentStreakCount - 1; i >= 0; i--)
            {
                WayPoints[i].MarkToHideFloater();
            }
        }

        private void HidePreviousSteps()
        {
            if (_cardsSpawnWayPoint.IsStartPoint) return;

            for (int i = 1; i < WayPoints.Length; i++)
            {
                if (WayPoints[i] == _cardsSpawnWayPoint)
                    break;

                WayPoints[i].Hide();
            }
        }

        #endregion

        #region Animation Methods

        private void PlayViewTextAnimation()
        {
            _viewAnimationSequence?.Kill();
            _viewAnimationSequence = DOTween.Sequence();

            AppendLevelTextAnimationTween(_viewAnimationSequence);
            AppendPlayersTextAnimationTween(_viewAnimationSequence);

            _viewAnimationSequence.OnComplete(OnAnimationComplete);
            _viewAnimationSequence?.Play();
        }

        private void OnAnimationComplete()
        {
            _isAnimationPlaying = false;
            InfoButton.gameObject.SetActive(true);
            CloseViewButton.gameObject.SetActive(true);
            TryGivingRewards();
        }

        private void AppendLevelTextAnimationTween(Sequence animationSequence)
        {
            animationSequence.Append(LevelsCountText.rectTransform
                .DOScale(PoolPartyAnimationConfig.CounterScaleSize, PoolPartyAnimationConfig.CounterScaleDuration)
                .SetEase(PoolPartyAnimationConfig.CounterScaleEase)
                .OnComplete(UpdateLevelTextAndPosition));

            animationSequence.AppendInterval(PoolPartyAnimationConfig.CounterDelayBetweenScale);

            animationSequence.Append(LevelsCountText.rectTransform
                .DOScale(Vector3.one, PoolPartyAnimationConfig.CounterScaleDuration)
                .SetEase(PoolPartyAnimationConfig.CounterScaleEase)
                .OnStart(PlayLevelScaleDownEffects));
        }

        private void UpdateLevelTextAndPosition()
        {
            EconomyAnimationParticlesRect.gameObject.SetActive(false);
            LevelsCountText.text = $"{PoolPartySystem.CompletedLevels}/{PoolPartySystem.MaxLevelsToComplete}";
            var pos = EconomyAnimationParticlesRect.anchoredPosition;
            EconomyAnimationParticlesRect.anchoredPosition = new Vector2(LevelsCountRect.anchoredPosition.x, pos.y + 25f);
        }

        private void PlayLevelScaleDownEffects()
        {
            DOVirtual.DelayedCall(PoolPartyAnimationConfig.CollectionParticlesDelay, () =>
            {
                PoolPartySounds.PlaySparklePopSound();
                EconomyAnimationParticlesRect.gameObject.SetActive(true);
            });
        }

        private void AppendPlayersTextAnimationTween(Sequence animationSequence)
        {
            int diff = _oldUsersCount - _newUsersCount;
            float duration = CalculateAnimationDuration(diff);

            animationSequence.Append(PlayersCountText.rectTransform
                .DOScale(PoolPartyAnimationConfig.CounterScaleSize, PoolPartyAnimationConfig.CounterScaleDuration)
                .SetEase(PoolPartyAnimationConfig.CounterScaleEase));

            animationSequence.Append(DOVirtual.Int(_oldUsersCount, _newUsersCount, duration, UpdatePlayerCountText));

            animationSequence.AppendInterval(PoolPartyAnimationConfig.CounterDelayBetweenScale);

            animationSequence.Append(PlayersCountText.rectTransform
                .DOScale(Vector3.one, PoolPartyAnimationConfig.CounterScaleDuration)
                .SetEase(PoolPartyAnimationConfig.CounterScaleEase)
                .OnStart(PlayPlayerScaleDownEffects));
        }

        private float CalculateAnimationDuration(int difference)
        {
            float duration = (difference / (float)_oldUsersCount) * PoolPartyAnimationConfig.CounterTextUpdateDuration;
            return Mathf.Clamp(duration, 0.1f, PoolPartyAnimationConfig.CounterTextUpdateDuration);
        }

        private void UpdatePlayerCountText(int val)
        {
            PlayersCountText.text = $"{val}/{PoolPartySystem.MaxUsers}";
        }

        private void PlayPlayerScaleDownEffects()
        {
            EconomyAnimationParticlesRect.gameObject.SetActive(false);
            var pos = EconomyAnimationParticlesRect.anchoredPosition;
            EconomyAnimationParticlesRect.anchoredPosition = new Vector2(PlayersCountRect.anchoredPosition.x, pos.y + 25f);

            DOVirtual.DelayedCall(PoolPartyAnimationConfig.CollectionParticlesDelay, () =>
            {
                PoolPartySounds.PlaySparklePopSound();
                EconomyAnimationParticlesRect.gameObject.SetActive(true);
            });
        }

        private void PlayAdvancePlayersAnimation()
        {
            if (_advancePlayersCoroutine != null) return;

            _advancePlayersCoroutine = StartCoroutine(AdvancePlayers());
        }

        private void StopAdvancePlayersAnimation()
        {
            if (_advancePlayersCoroutine == null) return;

            StopCoroutine(_advancePlayersCoroutine);
            _advancePlayersCoroutine = null;
        }

        private IEnumerator AdvancePlayers()
        {
            yield return new WaitForSeconds(PoolPartyAnimationConfig.UserCardMoveInitialDelay);

            if (PoolPartySystem.HasPendingRewards)
            {
                SkipButtonTextRect.gameObject.SetActive(false);
                _canCloseView = false;
                CloseViewButton.gameObject.SetActive(false);
            }
            else
            {
                SkipButtonTextRect.gameObject.SetActive(true);
                PlaySkipTextAnimation();
            }
            
            PoolPartyWayPoint waypoint = IsLevelFail ? NextWayPoint : CurrentWayPoint;
            Vector3 targetPosition = GetTargetPosition(waypoint);

            _cardsSpawnWayPoint.HasPlayers = false;
            waypoint.HasPlayers = true;

            if (!_userCard.IsMarkedForFall)
            {
                AdvanceUserCard(targetPosition);
                yield return new WaitForSeconds(PoolPartyAnimationConfig.UserCardMoveDuration * 0.7f);
            }

            for (int i = _spawnedCards.Count - 1; i >= 0; i--)
            {
                if (_spawnedCards[i] == _userCard || _spawnedCards[i].IsMarkedForFall) continue;

                yield return new WaitForSeconds(DecayFunction(i + 1));
                AdvanceCard(_spawnedCards[i], targetPosition, i);
            }

            yield return new WaitForSeconds(PoolPartyAnimationConfig.UserCardMoveDuration);
            yield return EliminatePlayers();

            if (!IsLevelFail)
            {
                PlayViewTextAnimation();
            }

            _userCard.transform.SetAsLastSibling();
            _advancePlayersCoroutine = null;
        }

        private Vector3 GetTargetPosition(PoolPartyWayPoint waypoint)
        {
            Vector3 targetPosition = waypoint.Rect.anchoredPosition3D;
            targetPosition.y += CardPositionYOffset;
            return targetPosition;
        }

        private void AdvanceUserCard(Vector3 targetPosition)
        {
            Vector3 offset = GetCircleOffset(_spawnedCards.IndexOf(_userCard), 0);
            offset.x = 0;

            _userCard.AdvanceToPosition(
                targetPosition + offset,
                PoolPartyAnimationConfig.UserCardMoveDuration,
                PoolPartyAnimationConfig.UserCardMoveEase
            );

            _cardJumpSoundTween = DOVirtual.DelayedCall(
                PoolPartyAnimationConfig.UserCardJumpSoundDelay,
                PoolPartySounds.PlayCardJumpSound
            );
        }

        private void AdvanceCard(PoolPartyUserCard card, Vector3 targetPosition, int index)
        {
            Vector3 offset = GetCircleOffset(index, CircleRadiusOffset);

            card.AdvanceToPosition(
                targetPosition + offset,
                PoolPartyAnimationConfig.UserCardMoveDuration,
                PoolPartyAnimationConfig.UserCardMoveEase
            );

            _cardJumpSoundTween = DOVirtual.DelayedCall(
                PoolPartyAnimationConfig.UserCardJumpSoundDelay,
                PoolPartySounds.PlayCardJumpSound
            );
        }

        private IEnumerator EliminatePlayers()
        {
            _cardsSpawnWayPoint.PlayDrowningAnimation();

            yield return new WaitForSeconds(PoolPartyAnimationConfig.UserCardFallInitialDelay);

            Vector3 targetPosition;
            Ease moveEase = PoolPartyAnimationConfig.UserCardFallEase;
            float duration = PoolPartyAnimationConfig.UserCardFallDuration;

            if (_userCard.IsMarkedForFall)
            {
                targetPosition = GetFallTargetPosition(_cardsSpawnWayPoint.FallPoints.Count() - 1);
                _userCard.AnimateFall(targetPosition, duration, moveEase);
            }

            for (int i = 0; i < _cardsToFallIndexes.Count; i++)
            {
                int cardIndex = _cardsToFallIndexes[i];
                targetPosition = GetFallTargetPosition(i);

                _spawnedCards[cardIndex].AnimateFall(targetPosition, duration, moveEase);
            }

            _cardFallSoundTween = DOVirtual.DelayedCall(
                PoolPartyAnimationConfig.UserCardFallSoundDelay,
                PoolPartySounds.PlayCardFallSound);

            yield return new WaitForSeconds(duration);
        }

        private Vector3 GetFallTargetPosition(int index)
        {
            return _cardsSpawnWayPoint.FallPoints[index].anchoredPosition3D;
        }
        
        private void HideSteps()
        {
            if (_cardsSpawnWayPoint.IsStartPoint) return;

            PoolPartyWayPoint CurrentPoints = IsLevelFail ? NextWayPoint : CurrentWayPoint;
            
            for (int i = 1; i < WayPoints.Length; i++)
            {
                if (WayPoints[i] == CurrentPoints)
                    break;

                WayPoints[i].Hide();
            }
        }
        
        private void SkipAnimation()
        {
            if (!_isAnimationPlaying)
            {
                OnCloseButtonPressed();
                return;
            }

            _isAnimationPlaying = false;
            
            _viewAnimationSequence?.Kill();
            _cardJumpSoundTween?.Kill();
            _cardFallSoundTween?.Kill();
            if (_advancePlayersCoroutine != null)
            {
                StopCoroutine(_advancePlayersCoroutine);
            }
            
            HideSteps();
            MoveCardsToNextWaypoint();
            
            UpdateLevelTextAndPosition();
            UpdatePlayerCountText(_newUsersCount);
            
            OnAnimationComplete();
            
            OnCloseButtonPressed();
        }
        
        private void MoveCardsToNextWaypoint()
        {
            PoolPartyWayPoint targetWaypoint = IsLevelFail ? NextWayPoint : CurrentWayPoint;
            Vector3 targetPosition = GetTargetPosition(targetWaypoint);
            
            if (_userCard.IsMarkedForFall)
            {
                _userCard.gameObject.SetActive(false);
            }
            else
            {
                _userCard.StopAllAnimations();
                Vector3 offset = GetCircleOffset(_spawnedCards.IndexOf(_userCard), 0);
                offset.x = 0;
                _userCard.Rect.anchoredPosition3D = offset + targetPosition;
            }

            for (int i = 0; i < _spawnedCards.Count; i++)
            {
                if (_spawnedCards[i] == _userCard) continue;

                if (_spawnedCards[i].IsMarkedForFall)
                {
                    _spawnedCards[i].gameObject.SetActive(false);
                }
                else
                {
                    _spawnedCards[i].StopAllAnimations();
                    Vector3 offset = GetCircleOffset(i, CircleRadiusOffset);
                    _spawnedCards[i].Rect.anchoredPosition3D = offset + targetPosition;
                }
            }
        }

        private void PlaySkipTextAnimation()
        {
            SkipButtonTextRect.localScale = Vector3.zero;
            SkipAnimationButton.gameObject.SetActive(true);
            
            _skipTextTween = SkipButtonTextRect
                .DOScale(Vector3.one, PoolPartyAnimationConfig.SkipTextScaleDuration)
                .SetEase(PoolPartyAnimationConfig.SkipTextScaleEase)
                .SetDelay(2f);
        }
        
        #endregion
    }
}