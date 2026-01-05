using UnityEngine;
using UnityEngine.AI;

public class DoorController : MonoBehaviour
{
    public NavMeshObstacle navMeshObstacle;
    public Animator animator;
    public void OenDoor()
    {
        animator.SetTrigger("isOpen");
        navMeshObstacle.enabled = false;
    }
    public void CloseDoor()
    {
        animator.SetTrigger("isClose");
        navMeshObstacle.enabled = true;
    }

}
