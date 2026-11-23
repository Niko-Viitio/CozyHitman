using UnityEngine;

namespace NPC
{
    public class EvadeTask : Task
    {
        protected float MinimumEvasionDistance;

        protected virtual Vector3? GetEvasionPoint()
        {
            return null;
        }
        
        public override Vector3? GetMovementPoint(NonPlayableCharacter character)
        {
            if (GetEvasionPoint() == null) return null;
            return character.transform.position + (character.transform.position - GetEvasionPoint());
        }

        public override bool CanBeCompleted(NonPlayableCharacter character)
        {
            return (character.transform.position - GetMovementPoint(character) ?? Vector3.zero).magnitude >= MinimumEvasionDistance;
        }

        public override string ToString()
        {
            return $"<EvadeTask({GetEvasionPoint()})>";
        }
    }
}