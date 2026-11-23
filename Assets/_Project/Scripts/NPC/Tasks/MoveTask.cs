// Task for moving to a selected point.

using UnityEngine;

namespace NPC
{
    public class MoveTask : Task
    {
        private Vector3 TargetMovementPoint;
        private float AcceptableRadius;

        public MoveTask(Vector3 point, float radius)
        {
            TargetMovementPoint = point;
            AcceptableRadius = radius;
        }

        public MoveTask(PointOfInterest pointOfInterest)
        {
            TargetMovementPoint = pointOfInterest.GetPoint();
            AcceptableRadius = pointOfInterest.GetRadius();
        }

        public override Vector3? GetMovementPoint(NonPlayableCharacter character)
        {
            return TargetMovementPoint;
        }

        public override bool CanBeCompleted(NonPlayableCharacter character)
        {
            return (character.transform.position - GetMovementPoint(character) ?? TargetMovementPoint).magnitude <= AcceptableRadius;
        }
        
        public override string ToString()
        {
            return $"<MoveTask({TargetMovementPoint}, {AcceptableRadius})>";
        }
    }
}