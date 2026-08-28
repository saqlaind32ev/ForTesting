using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Profile
{
    public class AvatarCard : MonoBehaviour
    {
        [Header("Images")]
        [SerializeField] private Image FrameImage;
        [SerializeField] private Image AvatarImage;
        
        [Header("GameObjects")]
        [SerializeField] private GameObject YouObject;
        
        [Header("Transforms")]
        [SerializeField] private RectTransform FrameContainer;

        [Header("Objects")]
        [SerializeField] private UserProfile UserProfile;
        [SerializeField] private UserProfileAvatars UserProfileAvatars;
        
        private bool _isUser = false;

        #region Public Methods

        public void Init()
        {
            _isUser = true;
            SetupCard(UserProfile.AvatarId, UserProfile.FrameId);
        }

        public void Init(AvatarCardInfo cardInfo)
        {
            _isUser = cardInfo.IsUser;
            SetupCard(cardInfo.AvatarId, cardInfo.FrameId);
        }

        #endregion

        #region Private Methods

        private void SetupCard(int avatarId, int frameId)
        {
            try
            {
                SetAvatar(avatarId);
                SetFrame(frameId);
                YouObject.SetActive(_isUser);
            }
            catch (Exception e)
            {
                Debug.LogError($"[ERR][AvatarCard] ErrorMessage: {e.Message} | StackTrace: {e.StackTrace}");
            }
        }
        
        private void SetAvatar(int avatarId)
        {
            if (AvatarImage != null)
            {
                AvatarImage.enabled = true;
                AvatarImage.sprite = UserProfileAvatars.GetAvatarSprite(avatarId);
            }
        }
        
        private void SetFrame(int frameID)
        {
            if (FrameImage != null)
            {
                FrameImage.enabled = true;
                FrameImage.sprite = UserProfileAvatars.GetFrameSprite(frameID);
            }
        }

        #endregion
    }
}