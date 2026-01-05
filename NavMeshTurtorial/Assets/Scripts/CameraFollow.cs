using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    Camera myCammera;
    Transform playerTransform;
    Vector3 offset;
    private void Start()
    {
        myCammera = Camera.main;
        offset = playerTransform.transform.position - myCammera.transform.position;
    }
    private void LateUpdate()
    {
        if (playerTransform != null)
        {
            myCammera.transform.position = playerTransform.position - offset;
        }
    }


}
