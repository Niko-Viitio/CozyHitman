using UnityEngine;

namespace NPC
{
    public class AppearanceManager
    {
        public Color color; // test property, should be replaced with real appearance options
        
        public AppearanceManager(NonPlayableCharacter character, bool dontGenerateRandom = false)
        {
            if (!dontGenerateRandom)
            {
                Generate(character);
                Apply(character);
            }
        }
        
        public void Generate(NonPlayableCharacter character)
        {
            color = new Color(Random.value, Random.value, Random.value);
        }

        public void Apply(NonPlayableCharacter character)
        {
            character.GetComponent<Renderer>().material.color = color;
        }
    }
}