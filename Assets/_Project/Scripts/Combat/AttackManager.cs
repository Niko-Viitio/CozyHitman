// Static class for calling attacks on IDamageable objects using raycasting.

using System;
using System.Collections.Generic;
using UnityEngine;

public static class AttackManager
{
    public static float raycastDefaultMaxDistance = 1000.0f;
    
    private static RaycastHit[] Raycast(Vector3 origin, Vector3 direction, float distance = -1f, int layerMask = Physics.DefaultRaycastLayers)
    {
        if (distance < 0) distance = raycastDefaultMaxDistance;
        Ray ray = new Ray(origin, direction);
        RaycastHit[] hits = Array.Empty<RaycastHit>();
        Physics.RaycastNonAlloc(ray, hits, distance, layerMask);
        Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance)); // closest first
        return hits;
    }

    private static List<IDamageable> RaycastAndDamage(float damage, Vector3 origin, Vector3 direction, float distance = -1f,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        List<IDamageable> hitObjects = new List<IDamageable>();
        float powerCoefficient = 1.0f;
        foreach (RaycastHit hit in Raycast(origin, direction, distance, layerMask))
        {
            IDamageable hitObject = hit.collider.gameObject.GetComponent<IDamageable>();
            if (hitObject != null && (additionalCheck?.Invoke(hitObject) ?? true))
            {
                hitObject.TakeHit(new HitData(
                    damage * powerCoefficient, hit.point, direction, hit.collider
                ));
                hitObjects.Add(hitObject);
            }
            // TODO: Add damage absorption parameter for IDamageable that will also affect power coefficient.
            // Thick walls have it high (0.8-1.0) and humans have it low (0.2-0.4).
            // powerCoefficient -= hitEntity.GetDamageAbsorption();
            powerCoefficient *= consequentHitPowerCoefficient;
            if (powerCoefficient <= 0.0) break;
        }

        return hitObjects;
    }

    public static List<IDamageable> Attack(float damage, Vector3 originPoint, Vector3 direction, float distance = -1f,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        return RaycastAndDamage(damage, originPoint, direction, distance, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }

    public static List<IDamageable> Attack(float damage, Vector3 originPoint, Vector3 targetPoint,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        Vector3 direction = (targetPoint - originPoint).normalized;
        float distance = Vector3.Distance(originPoint, targetPoint);
        return Attack(damage, originPoint, direction, distance, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }

    public static List<IDamageable> Attack(float damage, Vector3 originPoint, Transform targetObject,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        return Attack(damage, originPoint, targetObject.position, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }
    
    public static List<IDamageable> Explode(float minDamage, float maxDamage, Vector3 origin, float maxExplosionDistance = 10f,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        List<IDamageable> hitObjects = new List<IDamageable>();
        MonoBehaviour[] scripts = GameObject.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (MonoBehaviour script in scripts)
        {
            if (script is IDamageable damageable)
            {
                float distance = Vector3.Distance(script.transform.position, origin);
                if (distance <= maxExplosionDistance)
                {
                    float damage = maxDamage + (minDamage - maxDamage) * (distance / maxExplosionDistance); // damage linear falloff per distance...
                    hitObjects.AddRange(
                        Attack(damage, origin, script.transform.position, consequentHitPowerCoefficient, layerMask, (_damageable) => {
                            if (hitObjects.Contains(_damageable)) return false; // allow every object be hit with only one ray!
                            return additionalCheck?.Invoke(_damageable) ?? true;
                        })
                    );
                }
            }
        }
        return hitObjects;
    }
}
