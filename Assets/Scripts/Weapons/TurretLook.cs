using UnityEngine;

public class TurretLook : MonoBehaviour
{

    [SerializeField] private Transform yawPivot;
    [SerializeField] private Transform pitchPivot;

    [SerializeField] private float sensitivity = 2f;

    private float yaw;
    private float pitch;

    
    void Update()
    {
        HandleInput();
        HandleRotation();
    }

    void HandleInput()
    {
        float MouseX = Input.GetAxis("Mouse X");
        float MouseY = Input.GetAxis("Mouse Y");

        yaw += sensitivity * MouseX;
        pitch -= sensitivity * MouseY;

        yaw = Mathf.Clamp(yaw, -75f, 75f);
        pitch = Mathf.Clamp(pitch, -30f, 60f);

    }

    void HandleRotation()
    {
        yawPivot.localRotation = Quaternion.Euler(0f, yaw, 0f);
        pitchPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
}
