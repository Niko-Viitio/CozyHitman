// Static class for calling attacks on IDamageable objects using raycasting.

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public static class AttackManager
{
    public static float raycastDefaultMaxDistance = 1000.0f;

    private class RaycastResults
    {
        public readonly Ray ray;
        public readonly RaycastHit[] hits;
        public RaycastResults(Ray ray, RaycastHit[] hits)
        {
            this.ray = ray;
            this.hits = hits;
        }
    }
    
    private static RaycastResults Raycast(Vector3 origin, Vector3 direction, float distance = -1f, int layerMask = Physics.DefaultRaycastLayers)
    {
        if (distance <= 0) distance = raycastDefaultMaxDistance;
        Ray ray = new Ray(origin, direction);
        RaycastHit[] hits = Physics.RaycastAll(ray, distance, layerMask);
        Array.Sort(hits, (x, y) => x.distance.CompareTo(y.distance)); // closest first
        return new RaycastResults(ray, hits);
    }

    private static AttackResults RaycastAndDamage(float damage, Vector3 origin, Vector3 direction, float distance = -1f,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        List<IDamageable> hitObjects = new List<IDamageable>();
        float powerCoefficient = 1.0f;
        RaycastResults raycast = Raycast(origin, direction, distance, layerMask);
        foreach (RaycastHit hit in raycast.hits)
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

        return new AttackResults(hitObjects, new List<RaycastHit>(raycast.hits), raycast.ray);
    }

    public static AttackResults Attack(float damage, Vector3 originPoint, Vector3 direction, float distance = -1f,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        return RaycastAndDamage(damage, originPoint, direction, distance, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }

    public static AttackResults Attack(float damage, Vector3 originPoint, Vector3 targetPoint,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        Vector3 direction = (targetPoint - originPoint).normalized;
        float distance = Vector3.Distance(originPoint, targetPoint);
        return Attack(damage, originPoint, direction, distance, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }

    public static AttackResults Attack(float damage, Vector3 originPoint, Transform targetObject,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        return Attack(damage, originPoint, targetObject.position, consequentHitPowerCoefficient, layerMask, additionalCheck);
    }
    
    public static AttackResults Explode(float minDamage, float maxDamage, Vector3 origin, float maxExplosionDistance = 10f,
        float consequentHitPowerCoefficient = 0.0f, int layerMask = Physics.DefaultRaycastLayers, Predicate<IDamageable> additionalCheck = null)
    {
        List<IDamageable> hitObjects = new List<IDamageable>();
        List<RaycastHit> raycastHits = new List<RaycastHit>();
        MonoBehaviour[] scripts = GameObject.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
        foreach (MonoBehaviour script in scripts)
        {
            if (script is IDamageable damageable)
            {
                float distance = Vector3.Distance(script.transform.position, origin);
                if (distance <= maxExplosionDistance)
                {
                    float damage = maxDamage + (minDamage - maxDamage) * (distance / maxExplosionDistance); // damage linear falloff per distance...
                    AttackResults attack = Attack(damage, origin, script.transform.position,
                        consequentHitPowerCoefficient, layerMask, (_damageable) =>
                        {
                            if (_damageable != damageable)
                                return false; // every damageable has its own attack!
                                              // Do not allow multiple hitting of the same object
                            return additionalCheck?.Invoke(_damageable) ?? true;
                        }
                    );
                    hitObjects.AddRange(attack.hitObjects);
                    raycastHits.AddRange(attack.raycastHits);
                }
            }
        }
        return new AttackResults(hitObjects, raycastHits, null);
    }
}