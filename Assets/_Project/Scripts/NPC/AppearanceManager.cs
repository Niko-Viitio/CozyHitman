using System.Collections.Generic;
using UnityEngine;

namespace NPC
{
    public class AppearanceManager
    {
        private AppearancePreset preset;

        public AppearancePreset Preset
        {
            get => preset;
            set
            {
                if (preset != value)
                {
                    preset = value;
                    Generate(preset);
                }
            }
        }
        private Color color; // test property, should be replaced with real appearance options
        private List<GameObject> models;
        
        public AppearanceManager(AppearancePreset preset = null)
        {
            Preset = preset;
        }
        
        private void Generate(AppearancePreset preset)
        {
            color = new Color(Random.value, Random.value, Random.value);
            models = Preset.GetModels();
        }

        public void Apply(NonPlayableCharacter character)
        {
            // Set random color
            if (character?.GetComponent<Renderer>())
            {
                character.GetComponent<Renderer>().material.color = color;
            }
            
            // Set body models
            if (character?.AppearanceParent == null) return;
            // Destroy children
            for (int i = character.AppearanceParent.childCount - 1; i >= 0; i--)
            {
                GameObject.Destroy(character.AppearanceParent.GetChild(i).gameObject);
            }
            // Add children
            foreach (GameObject model in models)
            {
                GameObject child = GameObject.Instantiate(model, character.AppearanceParent, false);
                child.transform.localPosition = Vector3.zero;
            }
        }
    }
}