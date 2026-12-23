using UnityEngine;

public class CameraRecoil : MonoBehaviour
{
    [SerializeField] private float returnSpeed = 10f;
    [SerializeField] private float snappiness = 20f;

    private Vector3 currentRotation;
    private Vector3 targetRotation;

    public void AddRecoil(float vertical, float horizontal)
    {
        targetRotation += new Vector3(
            -vertical,
            Random.Range(-horizontal, horizontal),
            0f
        );
    }

    private void LateUpdate()
    {
        targetRotation = Vector3.Lerp(
            targetRotation,
            Vector3.zero,
            Time.deltaTime * returnSpeed
        );

        currentRotation = Vector3.Lerp(
            currentRotation,
            targetRotation,
            Time.deltaTime * snappiness
        );

        transform.localRotation = Quaternion.Euler(currentRotation);
    }

    private void OnDisable()
    {
        currentRotation = Vector3.zero;
        targetRotation = Vector3.zero;
        transform.localRotation = Quaternion.identity;
    }
}