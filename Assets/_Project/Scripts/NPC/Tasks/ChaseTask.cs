// Task for moving towards a selected object.

using UnityEngine;

namespace NPC
{
    public class ChaseTask : Task
    {
        private Transform ChaseTarget;
        private float AcceptableRadius;

        public ChaseTask(Transform target, float radius)
        {
            ChaseTarget = target;
            AcceptableRadius = radius;
        }

        public override Vector3? GetMovementPoint(NonPlayableCharacter character)
        {
            return ChaseTarget.position;
        }

        public override bool CanBeCompleted(NonPlayableCharacter character)
        {
            return (character.transform.position - GetMovementPoint(character) ?? ChaseTarget.position).magnitude <= AcceptableRadius;
        }
        
        public override string ToString()
        {
            return $"<ChaseTask({ChaseTarget}, {AcceptableRadius})>";
        }
    }
}