using UnityEngine;

namespace NPC
{
    public class Persona
    {
        public enum Role { Citizen, Police }
        
        private AppearanceManager appearance;
        private Role role;
        public Role GetRole() => role;

        public Persona(Role _role = Role.Citizen)
        {
            role = _role;
        }
        
        public Persona(NonPlayableCharacter character, Role _role = Role.Citizen, AppearanceManager _appearance = null)
        {
            if (_appearance == null && character)
            {
                appearance = new AppearanceManager(character);
            }
            role = _role;
        }
        
        public void Generate(NonPlayableCharacter character)
        {
            if (appearance == null) appearance = new AppearanceManager(character);
            appearance.Generate(character);
        }

        public void Apply(NonPlayableCharacter character)
        {
            if (appearance == null) Generate(character);
            appearance.Apply(character);
        }
    }
}