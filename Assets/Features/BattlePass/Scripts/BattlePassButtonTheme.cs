using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;
using AssetKits.ParticleImage;

namespace BattlePass
{
    public class BattlePassButtonTheme : MonoBehaviour
    {
        public Animator Animator;
        public List<Image> ThemeImages;
        public List<ParticleImage> Particles;
        public List<GameObject> LockedObjectsToDisable;
    }
}