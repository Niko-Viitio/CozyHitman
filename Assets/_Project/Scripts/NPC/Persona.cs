using UnityEngine;

namespace NPC
{
    public class Persona
    {
        public enum Role { Citizen }
        
        private AppearanceManager appearance;
        private Role role;

        public Persona(Role _role = Role.Citizen)
        {
            role = _role;
        }
        
        public Persona(NonPlayableCharacter character, Role _role = Role.Citizen, AppearanceManager _appearance = null)
        {
            if (_appearance == null)
            {
                appearance = new AppearanceManager(character);
            }
            role = _role;
        }
        
        public void Generate(NonPlayableCharacter character)
        {
            appearance.Generate(character);
        }

        public void Apply(NonPlayableCharacter character)
        {
            appearance.Apply(character);
        }
    }
}