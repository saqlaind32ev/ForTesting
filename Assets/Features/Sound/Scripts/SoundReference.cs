using System;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Sounds
{
    [Serializable][InlineProperty]
    public struct SoundReference
    {
        [LabelWidth(5)][HideLabel]
        [FilePath(ParentFolder = "Assets/Features/Sound/Resources/")][SerializeField] private string AudioClip;

        public string Clip => AudioClip.Split(".")[0];

        public static implicit operator string(SoundReference soundReference)
        {
            return soundReference.Clip;
        }
    }
}