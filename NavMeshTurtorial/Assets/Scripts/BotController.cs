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
enum EnemyState
{
    Patrol, Chase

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
    private EnemyState currentState = EnemyState.Patrol;
    SpawnPatrolPoint spawnPatrolPoint;
    private Vector3 currentPatrolPoint;
    private float waitTimer = 0f;
    private bool isWaiting = false;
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
        }
        
    }
    private void UpdatePatrol()
    {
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
        if (agent.remainingDistance <= arriveThreshold)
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
        float distanceToPlayer = Vector3.Distance(transform.position, moveTarget.position);
        if (distanceToPlayer <= stopChaseDistance)
        {
            agent.ResetPath(); // dừng lại (sẵn sàng attack sau)
            return;
        }
        chaseTimer += Time.deltaTime;
        if (chaseTimer >= chaseUpdateRate)
        {
            chaseTimer = 0f;
            
            if (distanceToPlayer > stopChaseDistance)
            {
                agent.SetDestination(moveTarget.position);
            }
            else
            {
                agent.ResetPath();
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
        else
        {
            isPlayerDetected = true;
        }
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
