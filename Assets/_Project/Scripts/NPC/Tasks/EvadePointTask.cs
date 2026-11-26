// Task used for evading specific point in space

using UnityEngine;

namespace NPC
{
    public class EvadePointTask : EvadeTask
    {
        private Vector3 EvasionPoint;
        
        public EvadePointTask(Vector3 evasionPoint, float minimumEvasionDistance)
        {
            EvasionPoint = evasionPoint;
            MinimumEvasionDistance = minimumEvasionDistance;
        }

        protected override Vector3? GetEvasionPoint()
        {
            return EvasionPoint;
        }

        public override string ToString()
        {
            return $"<EvadePointTask({GetEvasionPoint()}, {MinimumEvasionDistance})>";
        }
    }
}