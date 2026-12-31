
using UnityEngine;
using UnityEngine.EventSystems;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;

    [Header("Camera Settings")]
    public float distance = 7f;
    public float minDistance = 3f;
    public float maxDistance = 14f;
    public float sensitivity = 3f;
    public float height = 1.5f;

    [Header("Mouse Settings")]
    public bool hideCursorWhileRotating = true;

    [Header("Inventory")]
    public BagUI bagUI;

    float yaw;
    float pitch = 25f;

    bool rotating;

    void Start()
    {
        yaw = transform.eulerAngles.y;

        ReleaseMouse();
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        bool bagOpen = bagUI != null && bagUI.IsOpen;

        bool overUI = EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();

        if (bagOpen || Input.GetKeyDown(KeyCode.Escape))
        {
            ReleaseMouse();
        }
        else
        {
            if (Input.GetMouseButtonDown(1) && !overUI)
            {
                rotating = true;

                if (hideCursorWhileRotating)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }

            if (!Input.GetMouseButton(1))
            {
                ReleaseMouse();
            }

            if (rotating)
            {
                yaw += Input.GetAxis("Mouse X") * sensitivity;

                pitch -= Input.GetAxis("Mouse Y") * sensitivity;

                pitch = Mathf.Clamp(pitch, -10f, 70f);
            }

            if (!overUI || rotating)
            {
                distance = Mathf.Clamp(
                    distance - Input.mouseScrollDelta.y,
                    minDistance,
                    maxDistance
                );
            }
        }

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0);

        Vector3 focus = target.position + Vector3.up * height;

        transform.position =
            focus - rot * Vector3.forward * distance;

        transform.rotation = rot;
    }

    void ReleaseMouse()
    {
        rotating = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void OnDisable()
    {
        ReleaseMouse();
    }

    void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
        {
            ReleaseMouse();
        }
    }
}

