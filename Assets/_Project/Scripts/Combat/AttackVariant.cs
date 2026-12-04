// A data-driven class that provides calling AttackManager methods with pre-filled arguments.

using System;
using UnityEngine;

[Serializable]
public class AttackVariant
{
    [SerializeField] protected float baseDamage;
    [SerializeField] protected float distance;
    [SerializeField] protected float consequentHitPowerCoefficient;

    public AttackVariant(float baseDamage, float distance, float consequentHitPowerCoefficient)
    {
        this.baseDamage = baseDamage;
        this.distance = distance;
        this.consequentHitPowerCoefficient = consequentHitPowerCoefficient;
    }

    public virtual AttackResults Attack(Vector3 origin, Vector3 direction, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        return AttackManager.Attack(baseDamage, origin, direction, distance, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }
}