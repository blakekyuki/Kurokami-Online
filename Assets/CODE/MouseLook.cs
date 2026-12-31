
using UnityEngine;
using UnityEngine.EventSystems;

public class MouseLook : MonoBehaviour
{
    public Transform playerBody;
    public float sensitivity = 2f;

    [Header("Inventory")]
    public BagUI bagUI;

    float xRot;
    bool looking;

    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void Update()
    {
        bool bagOpen = bagUI != null && bagUI.IsOpen;

        bool overUI = EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject();

        if (bagOpen || Input.GetKeyDown(KeyCode.Escape))
        {
            looking = false;
            return;
        }

        if (Input.GetMouseButtonDown(1) && !overUI)
        {
            looking = true;
        }

        if (!Input.GetMouseButton(1))
        {
            looking = false;
        }

        if (!looking || playerBody == null)
            return;

        float mx = Input.GetAxis("Mouse X") * sensitivity;
        float my = Input.GetAxis("Mouse Y") * sensitivity;

        xRot = Mathf.Clamp(xRot - my, -80f, 80f);

        transform.localRotation =
            Quaternion.Euler(xRot, 0, 0);

        playerBody.Rotate(Vector3.up * mx);
    }
}

