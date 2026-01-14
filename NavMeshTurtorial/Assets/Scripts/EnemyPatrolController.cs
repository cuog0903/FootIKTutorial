using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolController : MonoBehaviour
{
    [Header("Patrol Settings")]
    private Transform[] patrolPoints;
    private float waitTimeAtPoint = 2f;
    private int currentPatrolIndex = 0;
    private NavMeshAgent agent;
    enum PatrolType
    {
        Loop,
        PingPong,
        Random
    }
}
