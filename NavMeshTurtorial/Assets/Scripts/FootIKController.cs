using UnityEngine;
using UnityEngine.AI;
//Note
//Foot IK không chạy liên tục
//Nó chỉ chạy khi curve > 0;
/*Đầu vào
PlayerRoot bao gồm:
+ Animator với các parameter:
- Speed (float)
- BlendMove (Idle, Walk, Run) (float)
+NavMeshAgent để tính toán di chuyển
- áp dụng lên trục XZ không tác dụng lên Y
+ FootIKController để xử lý chân theo địa hình
+ Ground Detector để phát hiện mặt đất - tạo raycast từ chân xuống (bắt buộc có layer ground)
+ Model (Bắt buộc ở dạng Humanoid) - ok
*/
/*
    Cài đặt: Cài đặt Curve trong Animation clip để điều khiển Foot IK
    Bắt buộc Animmator phải bật IK Pass trong cài đặt của Animation Layer
    Mõi chân có giá trị curve riêng biệt, được cài đặt theo từng animation clip
 */
//Mục tiêu: Điều khiển chân theo địa hình sử dụng IK
//Nhân vật di chuyển trên địa hình không bằng phẳng, chân cần đặt đúng vị trí trên mặt đất, không dứng trên NavMesh, di chuyển thật nhất có thể.
//Đọc giá trị curve từ animation clip để xác định khi nào áp dụng IK cho chân
//+ Curve = 0 -> chân đang bay
//+ Curve = 1 -> chân đang chạm đất, lúc này cho phép IK điều khiển chân, không sử dụng animation nữa
[RequireComponent(typeof(Animator))]
public class FootIKController : MonoBehaviour
{
    private Animator animator;
    private NavMeshAgent agent;
    private LayerMask groundLayer;
    private float leftFootIKWeight;
    private float rightFootIKWeight;
    private float rayStartOffset = 0.01f; // Khoảng cách từ chân đến mặt đất
    private float raycastDistance = 0.5f; // Khoảng cách raycast từ chân xuống mặt đất
    private static readonly int LeftFootIK = Animator.StringToHash("LeftFootIK");
    private static readonly int RightFootIK = Animator.StringToHash("RightFootIK");
    private float footOffset = 0.02f;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
    }
    private void OnAnimatorIK(int layerIndex)
    {
        leftFootIKWeight = animator.GetFloat(LeftFootIK);
        rightFootIKWeight = animator.GetFloat(RightFootIK);
       // UpdateFootIK(AvatarIKGoal.LeftFoot, leftFootIKWeight);
       // UpdateFootIK(AvatarIKGoal.RightFoot, rightFootIKWeight);
        //animator.SetIKPositionWeight(AvatarIKGoal.LeftFoot, leftFootIKWeight);
        //animator.SetIKPositionWeight(AvatarIKGoal.RightFoot, rightFootIKWeight);
        //if(leftFootIKWeight < 0.01f && rightFootIKWeight < 0.01f)
        //    return;
        //Debug.Log($"LeftFootIKWeight: {leftFootIKWeight}, RightFootIKWeight: {rightFootIKWeight}");

    }
    void UpdateFootIK(AvatarIKGoal foot, int footWeight)
    {

    }


}
