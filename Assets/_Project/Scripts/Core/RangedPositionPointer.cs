// Extension of PositionPointer.
// Adds a radius in which this point can be influential.

using UnityEngine;

public class RangedPositionPointer : PositionPointer
{
    [SerializeField] private float radius;

    public float GetRadius()
    {
        return radius;
    }

    private void OnDrawGizmosSelected()
    {
        //base.OnDrawGizmosSelected();
        Gizmos.DrawWireSphere(GetPoint(), GetRadius());
    }
}