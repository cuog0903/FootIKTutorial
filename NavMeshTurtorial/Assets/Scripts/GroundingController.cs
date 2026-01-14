using UnityEngine;
using UnityEngine.AI;

public class GroundingController : MonoBehaviour
{
    [Header("Grounding")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float raycastDistance = 2.0f; // Chiều dài tia raycast
    [SerializeField] private float groundingSpeed = 15.0f; // Tốc độ hạ xuống mặt đất
    [SerializeField] private float raycastStartHeight = 0.5f; // Chiều cao bắt đầu raycast từ vị trí nhân vật
    [SerializeField] private float maxSlopeAngle = 45f; // Góc dốc tối đa để nhân vật có thể đứng
    private CapsuleCollider capsuleCollider;
    private NavMeshAgent navMeshAgent;
    
    private float capsuleBottomOffset;
    private void Awake()
    {
        capsuleCollider = GetComponent<CapsuleCollider>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        capsuleBottomOffset = capsuleCollider.center.y - capsuleCollider.height / 2;
        if (navMeshAgent != null)
        {
            navMeshAgent.updatePosition = false;
        }
    }

    private void FixedUpdate()
    {
        HandleGrounding();
    }
    void HandleGrounding()
    {
        Vector3 origin = transform.position + Vector3.up * raycastStartHeight;

        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, raycastDistance, groundLayer))
            return;

        // Check slope
        float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
        if (slopeAngle > maxSlopeAngle)
            return;

        float desiredY = hit.point.y - capsuleBottomOffset;

        Vector3 pos = transform.position;
        pos.y = Mathf.Lerp(pos.y, desiredY, Time.fixedDeltaTime * groundingSpeed);
        transform.position = pos;

        // Sync lại NavMeshAgent để tránh snap
        if (navMeshAgent != null)
        {
            navMeshAgent.nextPosition = transform.position;
        }
    }
}
