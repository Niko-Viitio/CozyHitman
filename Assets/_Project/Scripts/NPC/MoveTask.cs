using UnityEngine;

namespace NPC
{
    public class MoveTask : Task
    {
        private Vector3 TargetMovementPoint;
        private float AcceptableRadius;

        public MoveTask(Vector3 pointOfInterest, float radius)
        {
            TargetMovementPoint = pointOfInterest;
            AcceptableRadius = radius;
        }

        public override Vector3? GetMovementPoint()
        {
            return TargetMovementPoint;
        }

        public override bool CanBeCompleted(NonPlayableCharacter character)
        {
            return (character.transform.position - TargetMovementPoint).magnitude <= AcceptableRadius;
        }
        
        public override string ToString()
        {
            return $"<MoveTask({TargetMovementPoint}, {AcceptableRadius})>";
        }
    }
}