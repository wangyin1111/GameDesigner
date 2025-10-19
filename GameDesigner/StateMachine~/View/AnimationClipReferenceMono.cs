using System.Collections.Generic;
using UnityEngine;

namespace GameDesigner
{
    public class AnimationClipReferenceMono : MonoBehaviour, IAnimationClipReference
    {
        [SerializeField] private List<string> clipNames;
        public List<string> ClipNames { get => clipNames; set => clipNames = value; }
    }
}