using System;
using Mindstorm.Variables;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Profile
{
    [Serializable]
    public class ProfileInfo
    {
        public InfoType ProfileInfoType;
        public UnlockType UnlockingType;
        [ShowIf("@UnlockingType == UnlockType.Level")]
        public int UnlockLevel;
        [ShowIf("@UnlockingType == UnlockType.SpecialUnlock")]
        public DBBool UnlockVariable;
        [ShowIf("@UnlockingType == UnlockType.SpecialUnlock")]
        public string UnlockVariableName;
        [PreviewField(128, ObjectFieldAlignment.Center)]
        public Sprite ItemSprite;
    }
    
    [Serializable]
    public class AvatarInfo : ProfileInfo
    {
        AvatarInfo()
        {
            ProfileInfoType = InfoType.Avatar;
        }
    }
    
    [Serializable]
    public class FrameInfo : ProfileInfo
    {
        FrameInfo()
        {
            ProfileInfoType = InfoType.Frame;
        }
    }
    
    public enum UnlockType
    {
        Level,
        SpecialUnlock,
    }
    
    public enum InfoType
    {
        None,
        Avatar,
        Frame
    }
}