using System.Collections.Generic;
using UnityEngine;

namespace NPC
{
    [CreateAssetMenu(fileName = "AppearancePreset", menuName = "CozyHitman/NPC/AppearancePreset")]
    public class AppearancePreset : ScriptableObject
    {
        public AppearancePresetEntry entry;

        public List<GameObject> GetModels()
        {
            if (entry == null) return new List<GameObject>();
            return entry.Get();
        }
    }
}