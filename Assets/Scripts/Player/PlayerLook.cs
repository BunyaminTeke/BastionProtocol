using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float sensitivity = 2f;

    private float yaw;
    private float pitch;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        ReadInput();
        HandlePlayerRotation();
    }

    void ReadInput()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        yaw += mouseX * sensitivity;
        pitch -= mouseY * sensitivity;

        pitch = Mathf.Clamp(pitch, -85f, 85f);
    }

    void HandlePlayerRotation()
    {
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        playerCamera.localRotation =
            Quaternion.Euler(pitch, 0f, 0f);
    }
}