using System;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class FootIKV2 : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float raycastDistance = 1.0f; // Chiều dài tia raycast
    [SerializeField] private float footOffset = 0.06f; // Khoảng cách từ chân đến mặt đất
    [SerializeField] private float rayStartOffset = 0.3f; // Khoảng cách từ vị trí chân đến điểm bắt đầu raycast

    [Header("Pelvis")]
    [SerializeField, Range(0, 1)] private float pelvisAdjustSpeed = 10f; // Tốc độ điều chỉnh khung chậu

    [Header("IK Smooth")]
    [SerializeField] private float ikSmoothSpeed = 10f; // Tốc độ mượt mà của IK


    private Animator animator;
    //Pre-IK cached data
    //private float basePelvisY; // Vị trí Y ban đầu của khung chậu
    private float leftFootAnimY;// Vị trí Y của chân trái theo hoạt ảnh
    private float rightFootAnimY; // Vị trí Y của chân phải theo hoạt ảnh
    private float leftFootIKY;// Vị trí Y IK của chân trái
    private float rightFootIKY; // Vị trí Y IK của chân phải
    //Runtime IK data
    private float leftFootIKWeight; // Trọng số IK cho chân trái
    private float rightFootIKWeight; // Trọng số IK cho chân phải



    private void Awake()
    {
        animator = GetComponent<Animator>();
        //basePelvisY = animator.bodyPosition.y;//Chiều cao pelvis theo animation gốc (Idle, T-Pose)

    }
    private void OnAnimatorIK(int layerIndex)
    {
        if (animator == null) return; // Kiểm tra animator có tồn tại không

        if (animator.IsInTransition(0)) return;// Nếu đang chuyển đổi trạng thái, không áp dụng IK
        float currentPelvisY = animator.bodyPosition.y;
        //CacheAnimationPose();
        HandleFootIK(
            AvatarIKGoal.LeftFoot,
            HumanBodyBones.LeftFoot,
            "LeftFootIK",
            ref leftFootIKWeight,
            leftFootAnimY
        );

        HandleFootIK(
            AvatarIKGoal.RightFoot,
            HumanBodyBones.RightFoot,
            "RightFootIK",
            ref rightFootIKWeight,
            rightFootAnimY
        );

        AdjustPelvis();

    }
    //void CacheAnimationPose()
    //{
    //    basePelvisY = animator.bodyPosition.y;// Lưu vị trí Y ban đầu của khung chậu
    //    leftFootAnimY = animator.GetBoneTransform(HumanBodyBones.LeftFoot).position.y;// Lưu vị trí Y của chân trái theo hoạt ảnh
    //    rightFootAnimY = animator.GetBoneTransform(HumanBodyBones.RightFoot).position.y;// Lưu vị trí Y của chân phải theo hoạt ảnh
    //}

    //FOOT IK
    void HandleFootIK(AvatarIKGoal foot, HumanBodyBones bone, string curveName, ref float currentWeight, float animFootY)
    {
        float targetWeight = animator.GetFloat(curveName);// Trọng số mục tiêu từ hoạt ảnh
        float stanceWeight = targetWeight > 0.5f ? targetWeight : 0f;
        currentWeight = Mathf.Lerp(currentWeight, stanceWeight, Time.deltaTime * ikSmoothSpeed);
        animator.SetIKPositionWeight(foot, currentWeight);
        animator.SetIKRotationWeight(foot, currentWeight);
        if (currentWeight < 0.01f) return; // Nếu trọng số IK quá nhỏ, không áp dụng IK
        Vector3 rootPos = animator.rootPosition;
        Vector3 footLocal = animator.GetBoneTransform(bone).localPosition;
        Transform footBone = animator.GetBoneTransform(bone);

        Vector3 rayOrigin = new Vector3(
    footBone.position.x,
    animator.bodyPosition.y + rayStartOffset,
    footBone.position.z
);
        if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, raycastDistance, groundLayer))
        {
            return;
        }
        Vector3 ikPos = hit.point + Vector3.up * footOffset; // Vị trí IK mục tiêu
        animator.SetIKPosition(foot, ikPos);
        Quaternion ikRot = Quaternion.FromToRotation(
            Vector3.up,
            hit.normal
        ) * transform.rotation; // Tính toán xoay IK dựa trên pháp tuyến mặt đất
        animator.SetIKRotation(foot, ikRot);
        // Tính toán độ lệch khung chậu dựa trên vị trí chân
        //float offset = animFootY - hit.point.y;
        //pelvisOffset = Mathf.Max(pelvisOffset, offset);
        float footIKY = hit.point.y + footOffset; // Vị trí Y IK của chân
        if (foot == AvatarIKGoal.LeftFoot)
        {
            leftFootIKY = footIKY;
        }
        else if (foot == AvatarIKGoal.RightFoot)
        {
            rightFootIKY = footIKY;
        }
    }
    //PELVIS ADJUSTMENT
    void AdjustPelvis()
    {
        if (leftFootIKWeight < 0.9f || rightFootIKWeight < 0.9f)
            return;

        float currentPelvisY = animator.bodyPosition.y;
        float lowestFootY = Mathf.Min(leftFootIKY, rightFootIKY);

        // khoảng cách pelvis → ground hiện tại
        float targetPelvisY = lowestFootY + (currentPelvisY - lowestFootY);

        // CHỈ nâng lên, KHÔNG bao giờ hạ xuống
        targetPelvisY = Mathf.Max(currentPelvisY, targetPelvisY);

        Vector3 pelvisPos = animator.bodyPosition;
        pelvisPos.y = Mathf.Lerp(
            pelvisPos.y,
            targetPelvisY,
            Time.deltaTime * pelvisAdjustSpeed
        );

        animator.bodyPosition = pelvisPos;
    }


}
