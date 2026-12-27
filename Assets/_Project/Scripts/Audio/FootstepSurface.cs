using UnityEngine;

public class FootstepSurface : MonoBehaviour
{
    public enum SurfaceType
    {
        Exterior,
        Interior
    }

    [SerializeField] private SurfaceType surface;

    public SurfaceType Surface => surface;
}