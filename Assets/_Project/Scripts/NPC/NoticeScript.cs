using UnityEditor;
using UnityEngine;

public class NoticeScript : MonoBehaviour
{
    [Range(0, 360)] public float visionAngle = 90f;
    public float visionLength = 20f;
    private Transform parentBody;

    [SerializeField] private GameObject indicator;

    public bool SeesThePlayer;

    private void Awake()
    {
        parentBody = transform.parent;
    }

    private void Update()
    {
        SeesThePlayer = false;
        Collider[] targetsInFOV = Physics.OverlapSphere(transform.position, visionLength);

        foreach (Collider target in targetsInFOV)
        {
            if (Physics.Raycast(transform.position, (target.transform.position - transform.position).normalized, out RaycastHit hit, visionLength))
            {
                if (hit.collider.CompareTag("Player"))
                {
                    float angle = Vector3.Angle(transform.forward, target.transform.position - transform.position);
                    SeesThePlayer = Mathf.Abs(angle) < visionAngle / 2;
                    break;
                }
            }
        }

        HoldNoticeIndicator(SeesThePlayer);
    }

    private void HoldNoticeIndicator(bool seesThePlayer)
    {
        indicator.SetActive(seesThePlayer);

        //if (seesThePlayer)
        //    Debug.Log("Sees the player");
    }

    private void OnDrawGizmosSelected()
    {
        OnSceneGui();
    }

    private void OnSceneGui()
    {
        Handles.color = Color.red;
        Handles.DrawSolidArc(
            transform.position,
            transform.up,
            Quaternion.AngleAxis(-visionAngle / 2f, transform.up) * transform.forward,
            visionAngle,
            visionLength
            );
    }
}
