using UnityEngine;
using UnityEngine.AI;

public class BotController : MonoBehaviour
{
    [Header("Reference")]
    NavMeshAgent aiAgent;
    Animator animator;
    Rigidbody rb;
    private float distanceToPlayer;//khoang cach den player
    private float chaseRange = 10f;//khoang cach de bat dau chase player
    private float attackRange = 2f;//khoang cach de bat dau attack player
    private float patrolRadius = 20f;//ban kinh de bot di lang thang

    private void Awake()
    {
        animator = GetComponent<Animator>();
        aiAgent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
    }
    void Start()
    {      
        
    }
    void Update()
    {
     
    }

}
