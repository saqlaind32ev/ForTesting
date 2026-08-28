using System;
using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

using MainMenu;
using Core.Utils;
using Mindstorm.CustomExtensions;
using Monetization;

namespace LiveOps
{
    public class GameEventButtonBase : MonoBehaviour, IGameEventButton
    {
        [SerializeField] private RectTransform LockRect;
        [SerializeField] private Material GrayscaleMaterial;
        [SerializeField] protected List<Image> TargetImages;
        [SerializeField] protected List<GameObject> LockedObjectsToDisable;
        [SerializeField] protected Animator Animator;
        [SerializeField] protected Animator LockAnimator;
        [SerializeField] protected RectTransform EventBubbleHolder;

        private Tween _lockPunchTween;
        private Tween _delayedPostSetupTween;
        private Coroutine _unlockAnimCoroutine;

        protected int _unlockLevel = 0;
        protected bool _canClick = true;
        protected bool _isLocked = false;
        protected bool _isRightSideItem = false;
        protected Feature _feature;
        //protected GameEventType _eventType;
        protected GameEventTheme _theme = GameEventTheme.Default;
        //protected IMainMenuEventButton _mainMenuEventButtonHandler;

        private static readonly int LOCK_PUNCH_VIBRATO = 10;
        private static readonly float LOCK_PUNCH_DURATION = 0.5f;
        private static readonly float LOCK_PUNCH_ELASTICITY = 1f;
        private static readonly Vector3 LOCK_PUNCH = new Vector3(0f, 0f, 25f);
        protected static readonly int IDLE_ANIM = Animator.StringToHash("Idle");
        protected static readonly int LOCK_UNLOCK_ANIM = Animator.StringToHash("Unlock");
        protected static readonly int CLICK_LOCKED_ANIM = Animator.StringToHash("ClickLockedState");

        #region Properties

        //public GameEventType Type => _eventType;

        #endregion

        #region Mono Methods

        private void OnEnable()
        {
            HandleEnable();
        }

        private void OnDisable()
        {
            HandleDisable();
            StopUnlockAnimationCoroutine();
            _lockPunchTween?.Kill();
            _delayedPostSetupTween?.Kill();
        }

        #endregion

        #region Public Methods

        public void SetEventInfo(Feature feature, bool isRightSide)//, IMainMenuEventButton handler)
        {
           // _eventType = type;
            _feature = feature;
            _isRightSideItem = isRightSide;
            //_mainMenuEventButtonHandler = handler;
        }

        public RectTransform GetEventBubbleHolder()
        {
            return EventBubbleHolder;
        }

        public bool IsRightSideItem()
        {
            return _isRightSideItem;
        }

        public int GetUnlockLevel()
        {
            return _unlockLevel;
        }

        public Feature GetFeature()
        {
            return _feature;
        }

        public GameEventTheme GetTheme()
        {
            return _theme;
        }

        public virtual string GetFeatureName()
        {
            return GetFeature().ToSpacedString();
        }

        #endregion

        #region Protected Methods

        protected virtual void HandleEnable()
        {
            SetupButton();
            PostButtonSetup();
        }
        
        protected virtual void HandleDisable()
        {
            
        }

        protected virtual void SetupButton()
        {
            _isLocked = false;
        }
        
        protected virtual void PostButtonSetup()
        {
            if (!_isLocked)
            {
                PlayAnimatorAnim(IDLE_ANIM);
            }
        }

        protected virtual void SetupLockedState(bool canClick)
        {
            _isLocked = true;
            _canClick = canClick;

            if (LockRect != null)
            {
                LockRect.gameObject.SetActive(true);
                Vector3 position = LockRect.anchoredPosition;
                position.x = _isRightSideItem ? Mathf.Abs(position.x) : -Mathf.Abs(position.x);
                LockRect.anchoredPosition = position;

                Vector3 scale = LockRect.localScale;
                scale.x *= _isRightSideItem ? 1f : -1f;
                LockRect.localScale = scale;
            }

            if (EventBubbleHolder != null)
            {
                Vector3 position = EventBubbleHolder.anchoredPosition;
                position.x = _isRightSideItem ? -Mathf.Abs(position.x) : Mathf.Abs(position.x);
                EventBubbleHolder.anchoredPosition = position;
            }

            SetTargetImagesMaterial(GrayscaleMaterial);
            SetLockedObjectsStatus(false);
        }

        protected bool IsAnimationPlaying(Animator animator, int stateHash)
        {
            if (animator == null)
            {
                return false;
            }

            AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
            return stateInfo.shortNameHash == stateHash && stateInfo.normalizedTime < 1f;
        }

        protected void PlayAnimatorAnim(int animationHash)
        {
            if (Animator != null && Animator.isActiveAndEnabled)
            {
                Animator.Play(animationHash);
            }
        }

        #endregion

        #region Private Methods

        private void SetTargetImagesMaterial(Material mat)
        {
            if (GrayscaleMaterial != null && TargetImages != null && TargetImages.Count > 0)
            {
                for (int i = 0; i < TargetImages.Count; i++)
                {
                    if (TargetImages[i] != null)
                    {
                        TargetImages[i].material = mat;
                    }
                }
            }
        }

        private void SetLockedObjectsStatus(bool status)
        {
            if (LockedObjectsToDisable != null && LockedObjectsToDisable.Count > 0)
            {
                for (int i = 0; i < LockedObjectsToDisable.Count; i++)
                {
                    if (LockedObjectsToDisable[i] != null)
                    {
                        LockedObjectsToDisable[i].SetActive(status);
                    }
                }
            }
        }

        private void AnimateLock()
        {
            if (LockRect != null)
            {
                _lockPunchTween?.Kill();
                LockRect.localRotation = Quaternion.Euler(Vector3.zero);
                _lockPunchTween = LockRect.DOPunchRotation(
                    LOCK_PUNCH,
                    LOCK_PUNCH_DURATION,
                    LOCK_PUNCH_VIBRATO,
                    LOCK_PUNCH_ELASTICITY);
            }
        }

        private void StopUnlockAnimationCoroutine()
        {
            if (_unlockAnimCoroutine == null)
            {
                return;
            }

            StopCoroutine(_unlockAnimCoroutine);
            _unlockAnimCoroutine = null;
        }

        #endregion

        #region Button Callbacks

        protected virtual void OnLockedItemClick()
        {
            if (!_isLocked)
            {
                return;
            }

            //Feedbacks.Instance.LockShake.PlayFeedbacks();

            AnimateLock();

            if (Animator != null)
            {
                if (!IsAnimationPlaying(Animator, CLICK_LOCKED_ANIM))
                {
                    PlayAnimatorAnim(CLICK_LOCKED_ANIM);
                }
            }

            if (EventBubbleHolder != null)
            {
                //_mainMenuEventButtonHandler?.ShowBubble(this);
            }
            else
            {
                //Debug.LogError($"[ERR][GameEventButtonBase] EventBubbleHolder is not assigned for event type: {_eventType}");
            }
        }

        #endregion

        #region IEnumerators

        protected virtual IEnumerator PlayUnlockAnimation(Action callback)
        {
            if (LockAnimator == null || !_isLocked)
            {
                callback?.Invoke();
            }
            else
            {
                LockAnimator.Play(LOCK_UNLOCK_ANIM);

                yield return new WaitForSeconds(0.8f);

                //Feedbacks.Instance.LockUnlock.PlayFeedbacks();

                yield return new WaitForSeconds(1.2f);

                SetTargetImagesMaterial(null);
                SetLockedObjectsStatus(true);
                SetupButton();

                yield return new WaitUntil(() => !IsAnimationPlaying(LockAnimator, LOCK_UNLOCK_ANIM));
                LockRect.gameObject.SetActive(false);

                // After lock unlock animation, play click locked one time
                PlayAnimatorAnim(CLICK_LOCKED_ANIM);

                yield return new WaitUntil(() => !IsAnimationPlaying(Animator, CLICK_LOCKED_ANIM));
                callback?.Invoke();
                _delayedPostSetupTween?.Kill();

                bool canAddDelay = Animator != null && Animator.HasState(0, CLICK_LOCKED_ANIM);

                if (canAddDelay)
                {
                    _delayedPostSetupTween = DOVirtual.DelayedCall(2f, PostButtonSetup);
                }
                else
                {
                    PostButtonSetup();
                }
            }

            _canClick = true;
            _unlockAnimCoroutine = null;
        }

        #endregion

        #region IGameEventButton

        void IGameEventButton.PlayUnlockAnimation(Action onComplete)
        {
            if (_unlockAnimCoroutine != null)
            {
                return;
            }

            _unlockAnimCoroutine = StartCoroutine(PlayUnlockAnimation(onComplete));
        }

        #endregion
    }
}