// A base component that can be extended with custom classes that require pointing to somewhere in the space.
// Was created for NPC navigation system, though functionality is pretty common,
// Therefore it was moved to Core scripts.

using UnityEngine;

public class PositionPointer : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    
    public Vector3 GetPoint()
    {
        return transform.position + offset;
    }
}