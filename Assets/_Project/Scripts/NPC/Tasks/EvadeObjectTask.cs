// Task used for evading specific GameObject

using UnityEngine;

namespace NPC
{
    public class EvadeObjectTask : EvadeTask
    {
        private Transform EvasionTarget;
        
        public EvadeObjectTask(Transform evasionTarget, float minimumEvasionDistance)
        {
            EvasionTarget = evasionTarget;
            MinimumEvasionDistance = minimumEvasionDistance;
        }

        protected override Vector3? GetEvasionPoint()
        {
            return EvasionTarget.position;
        }

        public override string ToString()
        {
            return $"<EvadeObjectTask({EvasionTarget}, {GetEvasionPoint()}, {MinimumEvasionDistance})>";
        }
    }
}