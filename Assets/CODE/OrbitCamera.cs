using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 7f;
    public float minDistance = 3f;
    public float maxDistance = 14f;
    public float sensitivity = 3f;
    public float height = 1.5f;

    float yaw;
    float pitch = 25f;

    void Start()
    {
        yaw = transform.eulerAngles.y;
    }

    void LateUpdate()
    {
        if (target == null) return;

        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity;
            pitch = Mathf.Clamp(pitch, -10f, 70f);
        }

        distance = Mathf.Clamp(distance - Input.mouseScrollDelta.y, minDistance, maxDistance);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);
        Vector3 focus = target.position + Vector3.up * height;
        transform.position = focus - rot * Vector3.forward * distance;
        transform.rotation = rot;
    }
}
