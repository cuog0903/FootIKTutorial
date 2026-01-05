using System;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class FootIK : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float raycastDistance = 1.0f; // Chiều dài tia raycast
    [SerializeField] private float footOffset = 0.02f; // Khoảng cách từ chân đến mặt đất
    [SerializeField] private float rayStartOffset = 0.3f; // Khoảng cách từ vị trí chân đến điểm bắt đầu raycast

    [Header("Pelvis")]
    [SerializeField, Range(0, 1)] private float pelvisAdjustSpeed = 10f; // Tốc độ điều chỉnh khung chậu
    [SerializeField] private float maxPelvisOffset = 0.15f; // Độ lệch tối đa của khung chậu

    [Header("IK Smooth")]
    [SerializeField] private float ikSmoothSpeed = 10f; // Tốc độ mượt mà của IK


    private Animator animator;
    //Pre-IK cached data
    private float basePelvisY; // Vị trí Y ban đầu của khung chậu
    private float leftFootAnimY;// Vị trí Y của chân trái theo hoạt ảnh
    private float rightFootAnimY; // Vị trí Y của chân phải theo hoạt ảnh
    //Runtime IK data
    private float leftIKWeight; // Trọng số IK cho chân trái
    private float rightIKWeight; // Trọng số IK cho chân phải
    private float pelvisOffset;// Độ lệch khung chậu hiện tại
    private float pelvisOffsetVelocity;// Vận tốc thay đổi độ lệch khung chậu
    private void Awake()
    {
        animator = GetComponent<Animator>();

    }
    private void OnAnimatorIK(int layerIndex)
    {
        if (animator == null) return; // Kiểm tra animator có tồn tại không

        if (animator.IsInTransition(0)) return;// Nếu đang chuyển đổi trạng thái, không áp dụng IK

        CacheAnimationPose();
        HandleFootIK(
            AvatarIKGoal.LeftFoot,
            HumanBodyBones.LeftFoot,
            "LeftFootIK",
            ref leftIKWeight,
            leftFootAnimY
        );

        HandleFootIK(
            AvatarIKGoal.RightFoot,
            HumanBodyBones.RightFoot,
            "RightFootIK",
            ref rightIKWeight,
            rightFootAnimY
        );

        AdjustPelvis();

    }
    void CacheAnimationPose()
    {
        basePelvisY = animator.bodyPosition.y;// Lưu vị trí Y ban đầu của khung chậu
        leftFootAnimY = animator.GetBoneTransform(HumanBodyBones.LeftFoot).position.y;// Lưu vị trí Y của chân trái theo hoạt ảnh
        rightFootAnimY = animator.GetBoneTransform(HumanBodyBones.RightFoot).position.y;// Lưu vị trí Y của chân phải theo hoạt ảnh
    }

    //FOOT IK
    void HandleFootIK(AvatarIKGoal foot, HumanBodyBones bone, string curveName, ref float currentWeight, float animFootY)
    {
        float targetWeight = animator.GetFloat(curveName);// Trọng số mục tiêu từ hoạt ảnh
        currentWeight = Mathf.Lerp(currentWeight, targetWeight, Time.deltaTime * ikSmoothSpeed); // Mượt mà trọng số IK
        animator.SetIKPositionWeight(foot, currentWeight);
        animator.SetIKRotationWeight(foot, currentWeight);
        if(currentWeight < 0.01f) return; // Nếu trọng số IK quá nhỏ, không áp dụng IK
        Transform footBone = animator.GetBoneTransform(bone);// Lấy Transform của chân
        Vector3 rayOrigin = footBone.position + Vector3.up * rayStartOffset; // Điểm bắt đầu raycast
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
        float offset = animFootY - hit.point.y;
        pelvisOffset = Mathf.Max(pelvisOffset, offset);
    }
    //PELVIS ADJUSTMENT
    void AdjustPelvis()
    {
     float targetOffset = Mathf.Clamp(pelvisOffset, 0, maxPelvisOffset);// Giới hạn độ lệch khung chậu
        float newOffset = Mathf.SmoothDamp(
           0f,
            targetOffset,
            ref pelvisOffsetVelocity,
            1f / pelvisAdjustSpeed
        ); // Mượt mà điều chỉnh độ lệch khung chậu
        Vector3 bodyPos = animator.bodyPosition; // Lấy vị trí khung chậu hiện tại
        bodyPos.y = basePelvisY - newOffset;// Cập nhật vị trí Y của khung chậu
        animator.bodyPosition = bodyPos;// Áp dụng vị trí mới cho khung chậu

        pelvisOffset = 0f; // reset mỗi frame
    }


}
