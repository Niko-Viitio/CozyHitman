using System.Collections.Generic;
using UnityEngine;

namespace NPC
{
    [CreateAssetMenu(fileName = "AppearancePresetEntry", menuName = "CozyHitman/NPC/AppearancePresetEntry")]
    public class AppearancePresetEntry : ScriptableObject
    {
        public float weight;
        public GameObject model;
        public AnimationCurve appendEntriesFromList = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        public List<AppearancePresetEntry> entries = new List<AppearancePresetEntry>();

        public List<GameObject> Get()
        {
            List<GameObject> models = new List<GameObject>();
            if (model != null) models.Add(model);
            if (entries.Count <= 0) return models;
            
            int entriesPickedAmount = (int)appendEntriesFromList.Evaluate(Random.value);
            float cumulativeWeight = 0f;
            foreach (AppearancePresetEntry entry in entries)
            {
                if (entry) cumulativeWeight += entry.weight;
            }
            for (int i = 0; i < entriesPickedAmount; i++)
            {
                float randomWeight = Random.value * cumulativeWeight;
                foreach (AppearancePresetEntry entry in entries)
                {
                    if (!entry) continue;
                    randomWeight -= entry.weight;
                    if (randomWeight <= 0f)
                    {
                        models.AddRange(entry.Get());
                    };
                }
            }
            return models;
        }
    }
}