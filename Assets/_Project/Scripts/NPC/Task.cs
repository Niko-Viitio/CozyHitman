using UnityEngine;

namespace NPC
{
    public class Task
    {
        private bool shouldAvoidOthers;

        public virtual bool CanBeCompleted(NonPlayableCharacter character)
        {
            return true;
        }
        
        public virtual Vector3? GetMovementPoint()
        {
            return null;
        }
    }
}