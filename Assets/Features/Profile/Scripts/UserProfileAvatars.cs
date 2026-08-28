using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Mindstorm.Variables;
using UnityEngine;

namespace Profile
{
    // [CreateAssetMenu(fileName = "UserProfileAvatars", menuName = "Profile/UserProfileAvatars")]
    public class UserProfileAvatars : ScriptableObject
    {
        [Header("Profile Items")]
        public List<AvatarInfo> Avatars;
        public List<FrameInfo> Frames;

        [Header("Variables")] 
        [SerializeField] private DBInt Level;

        #region Public Functions

        public Sprite GetAvatarSprite(int avatarId)
        {
            if (avatarId < 0 || avatarId >= Avatars.Count) avatarId = 0;
            return Avatars[avatarId].ItemSprite;
        }
        
        public Sprite GetFrameSprite(int frameId)
        {
            if (frameId < 0 || frameId >= Frames.Count) frameId = 0;
            return Frames[frameId].ItemSprite;
        }

        public bool HasUnlockedAvatar(int avatarId)
        {
            var avatar = Avatars[avatarId];
            bool isUnlocked = false;
            switch (avatar.UnlockingType)
            {
                case UnlockType.Level:
                    if (Level >= avatar.UnlockLevel) isUnlocked = true;
                    break;
                case UnlockType.SpecialUnlock:
                    isUnlocked = avatar.UnlockVariable;
                    break;
            }

            return isUnlocked;
        }

        public bool HasUnlockedFrame(int frameId)
        {
            var frame = Frames[frameId];
            bool isUnlocked = false;
            switch (frame.UnlockingType)
            {
                case UnlockType.Level:
                    if (Level >= frame.UnlockLevel) isUnlocked = true;
                    break;
                case UnlockType.SpecialUnlock:
                    isUnlocked = frame.UnlockVariable;
                    break;
            }
            
            return isUnlocked;
        }
        
        public int GetRandomAvatarId()
        {
            return Random.Range(0, Avatars.Count);
        }

        public int GetRandomFrameId()
        {
            return Random.Range(0, Frames.Count);
        }

        #endregion
    }
}