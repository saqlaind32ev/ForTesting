using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Profile;

namespace PoolParty
{
    public class PoolPartyUserCard : MonoBehaviour
    {
        [SerializeField] private Animator Animator;

        [Header("UI Refs")]
        [SerializeField] private AvatarCard AvatarCard;

        [Header("Rect Transforms")] 
        [SerializeField] private RectTransform UserCardRect;

        [Header("Objects")]
        [SerializeField] private UserProfileAvatars UserProfileAvatars;

        private bool _isUser;
        private bool _isMarkedForFall;
        private Tween _cardMoveTween;

        #region Animator Keys

        private static readonly int Idle = Animator.StringToHash("UserCard-idle");
        private static readonly int Fall = Animator.StringToHash("UserCard-Fall1");
        private static readonly int JumpLow = Animator.StringToHash("UserCard-Jump3");
        private static readonly int JumpMid = Animator.StringToHash("UserCard-Jump1");
        private static readonly int JumpHigh = Animator.StringToHash("UserCard-Jump2");

        #endregion

        #region Mono Methods

        private void OnDisable()
        {
            _cardMoveTween?.Kill();

            if (_isMarkedForFall && gameObject.activeSelf)
                gameObject.SetActive(false);
        }

        #endregion

        #region Public Methods/Properties

        public bool IsUser => _isUser;

        public RectTransform Rect => UserCardRect;

        public bool IsMarkedForFall
        {
            get
            {
                return _isMarkedForFall;
            }
        }

        public void SetupCard(int avatarId, int frameId, bool isUser, string url, List<int> unlockedFrames)
        {
            _isUser = isUser;

            AvatarCardInfo cardInfo = new()
            {
                AvatarId = avatarId,
                FrameId = frameId,
                UnlockedFrames = unlockedFrames,
            };

            AvatarCard.Init(cardInfo);
        }

        public void SetupCard(bool isUser)
        {
            _isUser = isUser;
            AvatarCard.Init();
        }

        public void MarkCardForFall()
        {
            _isMarkedForFall = true;
            //AvatarCard.ChangeToFrameImage();
        }

        public void AdvanceToPosition(Vector3 targetPosition, float duration, Ease moveEase)
        {
            if (IsMarkedForFall) return;

            _cardMoveTween?.Kill();
            Animator.Play(JumpHigh);
            _cardMoveTween = Rect.DOAnchorPos(targetPosition, duration)
                .SetEase(moveEase)
                .OnComplete(Haptics.HapticsSystem.PlaySelectionHaptic);
        }

        public void AnimateFall(Vector3 targetPosition, float duration, Ease moveEase)
        {
            if (!IsMarkedForFall) return;

            _cardMoveTween?.Kill();
            Animator.Play(Fall);

            _cardMoveTween = Rect.DOAnchorPos(targetPosition, duration)
                .SetEase(moveEase)
                .OnComplete(Haptics.HapticsSystem.PlaySoftHaptic);
        }
        
        public void StopAllAnimations()
        {
            _cardMoveTween?.Kill();
            Animator.Play(Idle);
        }

        #endregion
    }
}