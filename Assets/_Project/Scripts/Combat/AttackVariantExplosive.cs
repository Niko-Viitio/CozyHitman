// A data-driven class that provides calling AttackManager methods with pre-filled arguments. Used for explosive attacks.

using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class AttackVariantExplosive : AttackVariant
{
    [SerializeField] protected float lowestDamage;

    public AttackVariantExplosive(float highestDamage, float lowestDamage, float distance, float consequentHitPowerCoefficient)
        : base(highestDamage, distance, consequentHitPowerCoefficient)
    {
        this.lowestDamage = lowestDamage;
    }
    
    public override AttackResults Attack(Vector3 origin, Vector3 direction, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        return AttackManager.Explode(lowestDamage, baseDamage, origin, distance, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }
    
    public AttackResults Attack(Vector3 origin, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        return AttackManager.Explode(lowestDamage, baseDamage, origin, distance, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }
}