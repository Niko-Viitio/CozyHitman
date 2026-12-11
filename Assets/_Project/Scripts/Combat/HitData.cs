// Data that is supposed to be transferred to IDamageable on TakeHit. 

using JetBrains.Annotations;
using UnityEngine;

public class HitData
{
    public float inflictedDamage;
    public Vector3 hitPoint;
    public Vector3 hitDirection;
    [CanBeNull] public Collider hitCollider;

    public HitData(float _inflictedDamage, Vector3 _hitPoint, Vector3 _hitDirection, [CanBeNull] Collider _hitCollider)
    {
        inflictedDamage = _inflictedDamage;
        hitPoint = _hitPoint;
        hitDirection = _hitDirection;
        hitCollider = _hitCollider;
    }
}
