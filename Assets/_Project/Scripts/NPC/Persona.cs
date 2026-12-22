using UnityEngine;

namespace NPC
{
    public class Persona
    {
        public enum Role { Citizen, Police }
        
        private AppearanceManager appearance;
        private Role role;
        public Role GetRole() => role;
        
        public Persona(Role _role = Role.Citizen, AppearanceManager _appearance = null)
        {
            appearance = _appearance ?? new AppearanceManager();
            role = _role;
        }

        public void Apply(NonPlayableCharacter character)
        {
            appearance?.Apply(character);
        }
    }
}