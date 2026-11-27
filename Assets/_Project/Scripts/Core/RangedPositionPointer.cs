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

    public Vector3 GetRandomLocalPointWithinSphere()
    {
        return Random.insideUnitSphere * (Mathf.Sqrt(Random.value) * GetRadius());
    }

    public Vector3 GetRandomPointWithinSphere()
    {
        return GetPoint() + GetRandomLocalPointWithinSphere();
    }
    
    private void OnDrawGizmosSelected()
    {
        //base.OnDrawGizmosSelected();
        Gizmos.DrawWireSphere(GetPoint(), GetRadius());
    }
}