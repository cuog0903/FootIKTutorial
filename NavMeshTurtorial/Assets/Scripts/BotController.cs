using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
//Bài toán
//Làm cho Enemy tự di chuyển từ vị trí hiện tại đến một điểm đích hợp lệ trên NavMesh
//input
/*
 * Position hiện tại của Enemy (Vector3 currentPosition)
 * Destination Position (Vector3 destinationPosition): Vị trí đích
 * NavMesh
 */
//Output
/*
 * Enemy di chuyển -> tranform thay đổi
 * Di chuyển đúng NavMesh không xuyên, không bay
 * Có path hợp lệ agent.hasPath = true
 */

//Logic xử lý (flow tư duy)
//Enemy spwn trên NavMesh
//Nhận một destination position hợp lệ trên NavMesh
//gửi destination position cho NavMeshAgent
//Agent tự động tính toán đường đi và di chuyển đến đích
//Update ngày 11/01/2026 Patrol system
//Mục tiêu bài toán:
//Di chuyển liên tục trên NavMesh
//Di qua nhiều điểm
//Không rung, không kẹt, không spam path
/*
 Định nghĩa bài toán: Enemy cần đi tuần tra theo một tập các điểm được định sẵn
Input:
- Tập các điểm tuần tra (List<Transform> patrolPoints)-Dánh ách waypoint được designer đặt trong game haowcj là một điều kiện nào đó như: tuần tra trong bán kính nào đó quanh vị trí spawn...
- Vị trí hiện tại của Enemy (Vector3 currentPosition)
- NavMesh data (Bake trước)
Output:
- Enemy di chuyển liên tục giữa các điểm tuần tra
- Đến waypoint dừng lại một khoảng thời gian (nếu cần)-> chuyển đến waypoint tiếp theo->loop tuần tra
-Di chuyển trên NavMesh không xuyên vật cản, mượt, không rung
Logic xử lý (flow tư duy):
Waypoits[];
currentIndex;
Start
->SetDestination(waypoints[0])
Update
Nếu đã tới waypoint hiện tại
có thể lựa chọn dừng lại một khoảng thời gian hoặc chọn waypoint tiếp theo ngay ->SetDestination(waypoints[nextIndex])
Flow chi tiết:
Awake ->Cache agent
Start:
Validate waypoints
->currentIndex = 0
MoveToCurrentWaypoint()
Update:
->if(!agent.hasPath) return
->if(Arrived): Nếu tới nơi
->SelectNextWaypoint()
->MoveToCurrentWaypoint()
 */
/*
 Bài 2.1 Detect Player
 Mục tiêu bài toán:
+ Enemy biết Player có tồn tại
+ Phát hiện Player có điều kiện
+ Sãn sàng chuyển trạng thái từ Patrol sang Chase
 Tư duy cốt lõi: ENEMY KHÔNG NÊN BIẾT PLAYER MỌI LÚC
AI "thật" luông dựa trên nhận thức (Perception) -> quyết định -> hành động
Định nghĩa bài toán:
Khi nao Enemy phát hiện Player?
LV1: Distance-based detection: Nếu distance(Enemy, Player) < detectionRange ->phát hiện
LV2: Field of View (FOV): Enemy chỉ phát hiện Player nếu Player nằm trong góc nhìn của Enemy: Distance < detectionRange && Angle(Enemy.forward, directionToPlayer) < FOVAngle/2
LV3: Line of Sight (LOS): Che khuất: FOV ok And raycast không bị vật cản che khuất
 Input:
- Vị trí Enemy (Vector3 enemyPosition)
- Vị trí Player (Vector3 playerPosition)
- Detection Range (float detectionRange)
- FOV Angle (float fovAngle)
- NavMesh data
    Output:
- Enemy phát hiện Player (bool isPlayerDetected)
target = Player: Lưu làm mục tiêu để chuyển trạng thái
Tách logic xử lý (flow tư duy):
BotController
->Patrol
->Detect Player (tách riêng khỏi logic Patrol)
 
 */
/*
 Bài 2.2 Chase Player
Mục tiêu bài toán:
Enemy khi phát hiện Player sẽ chuyển trạng thái từ Patrol sang Chase
Đuổi theo Player mượt
Khong spam SetDestination
Chuẩn bị cho State Machine hoàn chỉnh
Tư duy cốt lõi:
Chase # SetDestination(Player.position) mỗi khung hình -> spam, lag, rung
NavMeshAgent có thể theo mục tiêu động nhưng chỉ cần update đích khi cần
->Enemy "thật" thấy player -> quyết định đuổi theo -> theo player (có kiểm soát)
 Định nghĩa Bài toán
Khia nào Enemy theo Player?
->KHi enemy đã phát hiện Player: isPlayerDetected = true else ->Patrol
Vậy để chase Player cần gì?
dữ liệu:
playerPosition
chaseUpdateRate: tần số cập nhật đích khi chase
stopChaseDistance: khoảng cách để dừng đuổi-không dính sát player
 
 */
/*
 Bài 2.3 Lose target
 Mục tiêu bài toán:
Enemy không mất player ngay lập tức
Có thời gian ghi nhớ
Tìm kiếm tại vị trí cuối cùng thấy player
sau đó quay lại Patrol
Tư duy cốt lõi:
AI không nên có “omniscience” (toàn tri)
 Enemy "Thật"
Thấy Player -> quyết định đuổi theo -> đuổi theo->Player biến mất -> Enemy nghi ngờ-> tìm kiếm-> không thấy -> bỏ cuộc -> quay lại patrol
 Định nghĩa bài toán:
Khi nào Enemy mất Player?
->Khi distance(Enemy, Player) > detectRange-> quá xa
Không còn Line of Sight (nếu có) - bị che
TimeSinceLastSeen > memoryDuration ->quên
FLow logic tổng thể
Detect Player
=> nếu thấy thì lưu vị trí cuối cùng thấy Player
=> lastSeenPosition = player.position
 → timeSinceLastSeen = 0
Chase Player
-->Nếu không thấy Player nữa
-->timeSinceLastSeen += deltaTime
if (timeSinceLastSeen >= memoryDuration) -> SwitchToSearch()
 */


/*
 Bai 2.4: Attack Range & Combat decision (Nâng cao)
Mục tiêu bài toán:
Enemy biết:
+ Khi nào nên đánh
+ Khi nào nên duổi
+ Không spam attack
Không đứng đơ khi  lại gấn Player
Tư duy cốt lõi:
Enemy không đánh chỉ vì thấy Player
Enemy đánh vì:
Player trong attack range
and
Enemy sãn sàng đánh (không trong trạng thái cooldown)
and
Enemy đang ở trạng thái phú hợp
Đây gọi là Combat Decision Making
 Định nghĩa bài toán:
Input:
- Vị trí Enemy (Vector3 enemyPosition)
- Vị trí Player (Vector3 playerPosition)
- Attack Range (float attackRange)
- Attack Cooldown (float attackCooldown)
Output:
- Enemy quyết định tấn công Player (bool shouldAttack)
- Gây sát thương (damage) cho Player
- reset cooldown
 Điều kiện chuyển state chase -> attack
Khỏang cách (Enemy, Player) <= attackRange

 
 */
enum EnemyState
{
    Patrol, Chase, Search, Attack

}
public class BotController : MonoBehaviour
{
    [Header("Reference")]
    NavMeshAgent agent;
    // Animator animator;
    [Header("Move Target")]
    [SerializeField] private Transform moveTarget;//điểm đích di chuyển
    [Header("Arrive Setting")]
    [SerializeField] private float arriveThreshold = 0.5f;//ngưỡng khoảng cách để coi như đã đến đích
    [Header("Patrol Settings")]
    [SerializeField] private Transform[] patrolPoints;//Danh sách các điểm mà Enemy sẽ đến trong quá trình Patrol
    [SerializeField] private float patrolRadius = 10f;
    private int currentPatrolIndex = 0;//Chỉ số điểm hiện tại trong danh sách patrolPoints
    private float waitTime = 5f; // Thời gian delay, dùng lại tại ví trí patrol trước khi di chuyển sang điểm khác

    [Header("Detect Player")]
    private float detectRange = 5f;
    [SerializeField] private float fovAngle = 120f;//Góc nhìn
    private bool isPlayerDetected = false;

    [Header("Chase Player")]
    [SerializeField] private float chaseUpdateRate = 0.5f; //Tần số cập nhật đích khi chase
    [SerializeField] private float stopChaseDistance = 1f; //Khoảng cách để dừng đuổi
    private float chaseTimer = 0f;

    [Header("Lose Target Settings")]
    [SerializeField] private float memoryTime = 3f; //Thời gian ghi nhớ
    [SerializeField] private float searchDuration = 5f; //Thời gian tìm kiếm
    [SerializeField] private float searchRadius = 7f; //Bán kính tìm kiếm

    [Header("Attack Settings")]
    [SerializeField] private float attackRange = 2f; //Khoảng cách tấn công
    [SerializeField] private float attackCooldown = 2f; //Thời gian hồi chiêu
    private float attackTimer = 0f;//Thời gian đã hồi chiêu
    private float searchTimer;//Thời gian đã tìm kiếm
    private float timeSinceLastSeen = 0f;//Thời gian kể từ lần cuối thấy player
    private Vector3 lastSeenPosition; //Vị trí cuối cùng thấy player

    private EnemyState currentState = EnemyState.Patrol;
    SpawnPatrolPoint spawnPatrolPoint;
    private Vector3 currentPatrolPoint;
    private float waitTimer = 0f;
    private bool isWaiting = false; //Trạng thái đang đợi
    Vector3 startPos;
    enum patholType
    {
        Loop,
        PingPong,
        Random
    };

    private void Awake()
    {
        // animator = GetComponentInChildren<Animator>();
        agent = GetComponent<NavMeshAgent>();

        spawnPatrolPoint = new SpawnPatrolPoint();//Khỏi tạo 1 Obj cuỷa class SpawnPatrolPoint

    }
    void Start()
    {
        startPos = transform.position;
        MoveToNextPatrolPoint();
    }
    void Update()
    {
        DetectPlayer();
        Debug.Log($"State={currentState} | SeenTime={timeSinceLastSeen:F1}");
        switch (currentState)
        {
            case EnemyState.Patrol:
                UpdatePatrol();
                if (isPlayerDetected)
                {
                    SwitchToChase();
                }
                break;
            case EnemyState.Chase:
                UpdateChase();
                if (!isPlayerDetected)
                {
                    SwitchToPatrol();
                }
                break;
                case EnemyState.Search:
                UpdateSearch();
                if (isPlayerDetected) SwitchToChase();
                break;
                case EnemyState.Attack:
                AttackUpdate();
                if(!InAttackRange())
                {
                    SwitchToChase();
                }
                break;
        }
        
    }
    private void UpdatePatrol()
    {
        //Logic di chuyển giữa các điểm patrol, khi đến điểm patrol thì dừng lại một khoảng thời gian rồi di chuyển tiếp
        if (isWaiting)
        {
            Debug.Log(
    $"Waiting={isWaiting} | " +
    $"Remaining={agent.remainingDistance}"
);
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                isWaiting = false;
                MoveToNextPatrolPoint();
            }
            return;
        }
        Debug.Log("Lần đầu chạy vào đây");
        if (!agent.hasPath) return;
        if (agent.remainingDistance <= arriveThreshold)//Đã đến điểm patrol
        {
            agent.ResetPath();
            isWaiting = true;
            waitTimer = 0f;
        }
    }
    private void SwitchToChase()
    {
        currentState = EnemyState.Chase;
        Debug.Log("Switching to Chase State");
        agent.ResetPath();
        chaseTimer = 0f;
    }
    private void UpdateChase()
    {
        if (moveTarget == null) return;
        if (InAttackRange())
        {
            SwitchToAttack();
            return;
        }
        if (isPlayerDetected)
        {
            chaseTimer += Time.deltaTime;
            if (chaseTimer >= chaseUpdateRate)
            {
                agent.SetDestination(moveTarget.position);
                chaseTimer = 0f;
            }
            return;
        }
        timeSinceLastSeen += Time.deltaTime;
        if (timeSinceLastSeen >= memoryTime)
        {
            SwitchToSearch();
        }

    }
    private bool InAttackRange()
    {
        if (moveTarget == null) return false;
        float distanceToPlayer = Vector3.Distance(transform.position, moveTarget.position);
        return distanceToPlayer <= attackRange;
    }
    private void SwitchToAttack()
    {
        currentState = EnemyState.Attack;
        Debug.Log("Switching to Attack State");
        agent.ResetPath();
        attackTimer = attackCooldown; //Đảm bảo có thể tấn công ngay

    }
    private void AttackUpdate()
    {
        if(moveTarget == null)
        {
            SwitchToPatrol();
            return;
        }
        //Xoay mặt về phái Player
        Vector3 directionToPlayer = (moveTarget.position - transform.position).normalized;
        directionToPlayer.y = 0f; //Giữ nguyên trục y
        if(directionToPlayer != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                Time.deltaTime * 10f
            );
        }
        float distanceToPlayer = Vector3.Distance(transform.position, moveTarget.position);
        //Player cách quá xa
        if(distanceToPlayer > attackRange + 0.5f)
        {
            SwitchToChase();
            return;
        }
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackCooldown)
        {
            //Thực hiện tấn công
            Debug.Log("Attacking the Player!");
            attackTimer = 0f;
            PerformAttack();
        }
    }
    private void PerformAttack()
    {
        Debug.Log("Enemy Attack!");
        //TUYỆT ĐỐI KHÔNG gây damage trực tiếp trong Update
    }
    private void SwitchToSearch()
    {
        currentState = EnemyState.Search;
        Debug.Log("Switching to Search State");
        agent.ResetPath();
        agent.SetDestination(lastSeenPosition);
        searchTimer = 0f;
    }
    private void UpdateSearch()
    {
        if (!agent.hasPath) return;
        searchTimer += Time.deltaTime;
        if (agent.remainingDistance <= arriveThreshold)
        {
            
            if (searchTimer >= searchDuration)
            {
                SwitchToPatrol();
                return;
            }
            if (!agent.hasPath)
            {
                if (spawnPatrolPoint.TryGetRandonPoint(lastSeenPosition, searchRadius, out Vector3 randomPoint))
                {
                    agent.SetDestination(randomPoint);
                }
            }
        }
    }
    private void SwitchToPatrol()
    {
        currentState = EnemyState.Patrol;
        Debug.Log("Switching to Patrol State");
        agent.ResetPath();
        MoveToNextPatrolPoint();
    }
    private void DetectPlayer()
    {
        if (moveTarget == null) return;
        float distanceToPlayer = Vector3.Distance(transform.position, moveTarget.position);
        if (distanceToPlayer > detectRange)
        {
            isPlayerDetected = false;
            return;
        }
        Vector3 directionToPlayer = (moveTarget.position - transform.position).normalized; //Hướng từ Enemy đến Player
        float angleToPlayer = Vector3.Angle(transform.forward, directionToPlayer); //Tính góc giữa hướng nhìn và hướng đến player
        if(angleToPlayer > fovAngle / 2f)
        {
            isPlayerDetected = false;
            return;
        }
        //LOS
        if(Physics.Raycast(transform.position + Vector3.up, directionToPlayer, out RaycastHit hit, detectRange))
        {
            if(hit.transform == moveTarget)
            {
                isPlayerDetected = true;
                lastSeenPosition = moveTarget.position;
                timeSinceLastSeen = 0f;
                return;
            }
        }
        isPlayerDetected = false;
    }
    private void MoveToNextPatrolPoint()
    {
        if (spawnPatrolPoint.TryGetRandonPoint(startPos, patrolRadius, out currentPatrolPoint))
        {
            Debug.DrawLine(
    transform.position,
    currentPatrolPoint,
    Color.green,
    1f
);
            agent.SetDestination(currentPatrolPoint);
        }
        else
        {
            Debug.LogWarning("Failed to find a valid patrol point on the NavMesh.");

        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRange);
    }




}
