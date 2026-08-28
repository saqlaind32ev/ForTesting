using System;
using System.Collections.Generic;
using UnityEngine;
using Mindstorm.RemoteConfig;
using Mindstorm.Variables;

namespace Profile
{
    // [CreateAssetMenu(fileName = "UserProfile", menuName = "Profile/UserProfile")]
    public class UserProfile : ScriptableObject
    {
        [Header("Objects")]
        [SerializeField] private UserProfileAvatars UserProfileAvatars;
        
        [Header("Variables")] 
        [SerializeField] private DBString UserProfileSaveJson;
        [SerializeField] private DBInt Level;
        
        #region Properties
        
        public string UserName => _userProfileData.Name;
        public int AvatarId => _userProfileData.AvatarId;
        public int FrameId => _userProfileData.FrameId;
        private List<int> UnlockedAvatars => _userProfileData.UnlockedAvatars;
        private List<int> UnlockedFrames => _userProfileData.UnlockedFrames;
        private List<int> SeenAvatars => _userProfileData.SeenAvatars;
        private List<int> SeenFrames => _userProfileData.SeenFrames;

        #region Private Variables

        [NonSerialized] private UserInfo _userProfileData;

        #endregion

        #endregion

        #region Public Functions

        public void Init()
        {
            LoadData();
        }

        public void SetUserName(string userName)
        {
            _userProfileData.Name = userName;
            SaveData();
        }

        public void SetUserData(string userName, int avatarId, int frameId)
        {
            _userProfileData.Name = userName;
            _userProfileData.AvatarId = avatarId;
            _userProfileData.FrameId = frameId;
            SaveData();
        }

        public bool HasUnclaimedAvatars()
        {
            for (int i = 0; i < UserProfileAvatars.Avatars.Count; i++)
            {
                var isUnclaimed = IsUnclaimedAvatar(i);
                if (isUnclaimed) return true;
            }
            return false;
        }
        
        public bool HasUnclaimedFrames()
        {
            for (int i = 0; i < UserProfileAvatars.Frames.Count; i++)
            {
                var isUnclaimed = IsUnclaimedFrame(i);
                if (isUnclaimed) return true;
            }
            return false;
        }
        
        public bool HasUnseenAvatars()
        {
            for (int i = 0; i < UserProfileAvatars.Avatars.Count; i++)
            {
                var isUnseen = IsAvatarUnseen(i);
                if (isUnseen) return true;
            }

            return false;
        }
        
        public bool HasUnseenFrames()
        {
            for (int i = 0; i < UserProfileAvatars.Frames.Count; i++)
            {
                var isUnseen = IsFrameUnseen(i);
                if (isUnseen) return true;
            }

            return false;
        }
        
        public bool IsUnclaimedAvatar(int avatarId)
        {
            return !UnlockedAvatars.Contains(avatarId) && UserProfileAvatars.HasUnlockedAvatar(avatarId);
        }
        
        public bool IsUnclaimedFrame(int frameId)
        {
            return !UnlockedFrames.Contains(frameId) && UserProfileAvatars.HasUnlockedFrame(frameId);
        }
        
        public bool IsAvatarUnseen(int avatarId)
        {
            return !SeenAvatars.Contains(avatarId) && UserProfileAvatars.HasUnlockedAvatar(avatarId);
        }
        
        public bool IsFrameUnseen(int frameId)
        {
            return !SeenFrames.Contains(frameId) && UserProfileAvatars.HasUnlockedFrame(frameId);
        }

        public void MarkAvatarAsClaimed(int avatarId)
        {
            _userProfileData.MarkAvatarUnlocked(avatarId);
            SaveData();
        }
        
        public void MarkFrameAsClaimed(int frameId)
        {
            _userProfileData.MarkFrameUnlocked(frameId);
            SaveData();
        }
        
        public List<ProfileInfo> GetUnseenProfileItems()
        {
            var newProfileItems = new List<ProfileInfo>();
            
            for (int i = 0; i < UserProfileAvatars.Avatars.Count; i++)
            {
                var avatar = UserProfileAvatars.Avatars[i];
                if (IsAvatarUnseen(i)) newProfileItems.Add(avatar);
            }
            
            for (int i = 0; i < UserProfileAvatars.Frames.Count; i++)
            {
                var frame = UserProfileAvatars.Frames[i];
                if (IsFrameUnseen(i)) newProfileItems.Add(frame);
            }
            
            return newProfileItems;
        }

        public void MarkProfileItemAsSeen(List<ProfileInfo> profileItems)
        {            
            foreach (var profileItem in profileItems)
            {
                switch (profileItem.ProfileInfoType)
                {
                    case InfoType.Avatar:
                        var avatarId = UserProfileAvatars.Avatars.IndexOf(profileItem as AvatarInfo);
                        if (avatarId != -1) _userProfileData.MarkSeenAvatar(avatarId);
                        break;
                    case InfoType.Frame:
                        var frameId = UserProfileAvatars.Frames.IndexOf(profileItem as FrameInfo);
                        if (frameId != -1) _userProfileData.MarkSeenFrame(frameId);
                        break;
                }
            }
            SaveData();
        }

        #endregion

        #region Private Functions

        private void SaveData()
        {
            UserProfileSaveJson.SetValue(JsonUtility.ToJson(_userProfileData));
        }

        private void LoadData()
        {
            var json = UserProfileSaveJson.GetValue();
            if (string.IsNullOrEmpty(json))
            {
                _userProfileData = new UserInfo();
                _userProfileData.Init(GetDefaultAvatars(), GetDefaultFrames());
            }
            else
            {
                _userProfileData = JsonUtility.FromJson<UserInfo>(json);
            }
        }

        private List<int> GetDefaultAvatars()
        {
            var avatars = new List<int>();
            for (int i = 0; i < UserProfileAvatars.Avatars.Count; i++)
            {
                var avatar = UserProfileAvatars.Avatars[i];
                if (avatar.UnlockingType == UnlockType.Level && avatar.UnlockLevel <= 1)
                    avatars.Add(i);
            }
            return avatars;
        }
        
        private List<int> GetDefaultFrames()
        {
            var frames = new List<int>();
            for (int i = 0; i < UserProfileAvatars.Frames.Count; i++)
            {
                var frame = UserProfileAvatars.Frames[i];
                if (frame.UnlockingType == UnlockType.Level && frame.UnlockLevel <= 1)
                    frames.Add(i);
            }
            return frames;
        }

        #endregion
    }
    
    [Serializable]
    public class UserInfo
    {
        public const string DefaultUserName = "UserId7661";
        public string Name = "UserId7661";
        public int AvatarId = 0;
        public int FrameId = 0;

        #region Private Variables

        public List<int> UnlockedAvatars;
        public List<int> UnlockedFrames;
        public List<int> SeenAvatars;
        public List<int> SeenFrames;

        #endregion

        #region Public Functions

        public void Init(List<int> defaultAvatars, List<int> defaultFrames)
        {
            Name = DefaultUserName;
            AvatarId = UnityEngine.Random.Range(0, 4);
            FrameId = 0;
            AddDefaultProfileItems(defaultAvatars, defaultFrames);
        }

        public void MarkAvatarUnlocked(int avatarId)
        {
            if (!UnlockedAvatars.Contains(avatarId))
                UnlockedAvatars.Add(avatarId);
        }
        
        public void MarkFrameUnlocked(int frameId)
        {
            if (!UnlockedFrames.Contains(frameId)) 
                UnlockedFrames.Add(frameId);
        }
        
        public void MarkSeenAvatar(int avatarId)
        {
            if (!SeenAvatars.Contains(avatarId))
                SeenAvatars.Add(avatarId);
        }
        
        public void MarkSeenFrame(int frameId)
        {
            if (!SeenFrames.Contains(frameId))
                SeenFrames.Add(frameId);
        }

        #endregion

        #region Private Functions

        private void AddDefaultProfileItems(List<int> defaultAvatars, List<int> defaultFrames)
        {
            UnlockedAvatars = new List<int>();
            UnlockedAvatars.AddRange(defaultAvatars);
            
            UnlockedFrames = new List<int>();
            UnlockedFrames.AddRange(defaultFrames);
            
            SeenAvatars = new List<int>();
            SeenAvatars.AddRange(defaultAvatars);
            
            SeenFrames = new List<int>();
            SeenFrames.AddRange(defaultFrames);
        }

        #endregion
    }
}