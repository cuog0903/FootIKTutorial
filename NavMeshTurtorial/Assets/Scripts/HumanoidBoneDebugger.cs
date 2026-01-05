using UnityEngine;

public class HumanoidBoneDebugger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Animator animator = GetComponent<Animator>();
        foreach  (HumanBodyBones bone in System.Enum.GetValues(typeof(HumanBodyBones)))
        {
            if(bone == HumanBodyBones.LastBone)  continue;
            Transform boneTransform = animator.GetBoneTransform(bone);
            if(boneTransform != null)
            {
                Debug.Log($"{bone}: {boneTransform.name}");
            }
            else
            {
                Debug.Log($"{bone}: null");
            }

        }



    }


}
