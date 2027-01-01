using UnityEngine;

public class FootstepSound : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip[] exteriorClips;
    [SerializeField] private AudioClip[] interiorClips;

    [SerializeField, Min(0.1f)] private float walkStepDistance = 1.8f;
    [SerializeField, Min(0.1f)] private float runStepDistance = 3f;
    [SerializeField, Range(0f, 1f)] private float volume = 0.5f;
    [SerializeField] private LayerMask groundMask = ~0;

    private CharacterController characterController;
    private readonly RaycastHit[] groundHits = new RaycastHit[16];

    private float travelledDistance;
    private int previousExteriorIndex = -1;
    private int previousInteriorIndex = -1;
    private float stepProgress;

    // Caches the player's collider for ground detection.
    private void Awake()
    {
        if (player != null)
        {
            characterController = player.GetComponent<CharacterController>();
        }
    }

    // Subscribes to actual grounded movement.
    private void OnEnable()
    {
        stepProgress = 0f;

        if (player != null)
        {
            player.GroundDistanceMoved += OnGroundDistanceMoved;
        }
    }

    // Removes the movement listener.
    private void OnDisable()
    {
        if (player != null)
        {
            player.GroundDistanceMoved -= OnGroundDistanceMoved;
        }

        stepProgress = 0f;
    }

    // Maintains step rhythm using separate walking and running distances.
    private void OnGroundDistanceMoved(float distance)
    {
        if (Time.timeScale == 0f || audioSource == null || player == null)
        {
            return;
        }

        float stepDistance = player.IsRunning
            ? runStepDistance
            : walkStepDistance;

        stepProgress += distance / Mathf.Max(0.1f, stepDistance);

        if (stepProgress < 1f)
        {
            return;
        }

        stepProgress %= 1f;

        if (GetSurface() == FootstepSurface.SurfaceType.Interior)
        {
            PlayVariation(interiorClips, ref previousInteriorIndex);
        }
        else
        {
            PlayVariation(exteriorClips, ref previousExteriorIndex);
        }
    }

    // Finds the nearest floor below the player, ignoring player colliders.
    private FootstepSurface.SurfaceType GetSurface()
    {
        if (characterController == null)
        {
            return FootstepSurface.SurfaceType.Exterior;
        }

        Bounds bounds = characterController.bounds;

        int hitCount = Physics.RaycastNonAlloc(
            bounds.center,
            Vector3.down,
            groundHits,
            bounds.extents.y + 0.35f,
            groundMask,
            QueryTriggerInteraction.Ignore);

        Collider nearestFloor = null;
        float nearestDistance = float.PositiveInfinity;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hitCollider = groundHits[i].collider;

            if (hitCollider.transform == player.transform ||
                hitCollider.transform.IsChildOf(player.transform))
            {
                continue;
            }

            if (groundHits[i].distance < nearestDistance)
            {
                nearestDistance = groundHits[i].distance;
                nearestFloor = hitCollider;
            }
        }

        if (nearestFloor != null)
        {
            FootstepSurface surface =
                nearestFloor.GetComponentInParent<FootstepSurface>();

            if (surface != null)
            {
                return surface.Surface;
            }
        }

        return FootstepSurface.SurfaceType.Exterior;
    }

    // Selects a variation without immediately repeating the previous index.
    private void PlayVariation(AudioClip[] clips, ref int previousIndex)
    {
        if (clips == null || clips.Length == 0)
        {
            return;
        }

        int index;

        if (clips.Length == 1)
        {
            index = 0;
        }
        else if (previousIndex < 0 || previousIndex >= clips.Length)
        {
            index = Random.Range(0, clips.Length);
        }
        else
        {
            index = Random.Range(0, clips.Length - 1);

            if (index >= previousIndex)
            {
                index++;
            }
        }

        previousIndex = index;

        if (clips[index] != null)
        {
            audioSource.PlayOneShot(clips[index], volume);
        }
    }
}