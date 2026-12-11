using System.Collections.Generic;
using UnityEngine;

public class AttackResults
{
    public readonly List<IDamageable> hitObjects;
    public readonly List<RaycastHit> raycastHits;
    public readonly Ray? ray;
    public AttackResults(List<IDamageable> hitObjects, List<RaycastHit> raycastHits, Ray? ray)
    {
        this.hitObjects = hitObjects;
        this.raycastHits = raycastHits;
        this.ray = ray;
    }

    public Vector3 GetFurthestRaycastHitFromPoint(Vector3 originPoint)
    {
        float furthestDistance = 0f;
        Vector3 furthestPoint = originPoint;
        foreach (RaycastHit hit in raycastHits)
        {
            float distance = Vector3.Distance(originPoint, hit.point);
            if (distance < furthestDistance)
            {
                furthestPoint = hit.point;
                furthestDistance = distance;
            }
        }
        return furthestPoint;
    }
}