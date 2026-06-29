using UnityEngine;

public class FaceCamera : MonoBehaviour
{
    public Transform targetCamera;

    void Start()
    {
        if (targetCamera == null)
        {
            targetCamera = Camera.main.transform;
        }
    }

    void LateUpdate()
    {
        if (targetCamera == null)
            return;

        Vector3 direction = transform.position - targetCamera.position;
        transform.rotation = Quaternion.LookRotation(direction);
    }
}