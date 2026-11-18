using UnityEngine;

namespace NPC
{
    public class PointOfInterest : MonoBehaviour
    {
        [SerializeField] private float radius;
        
        public Vector3 GetPoint()
        {
            return transform.position;
        }

        public float GetRadius()
        {
            return radius;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.DrawWireSphere(GetPoint(), GetRadius());
        }
    }
}
