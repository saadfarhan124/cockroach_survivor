using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float followSpeed = 5f;

    private Vector3 offset;
    private CameraShake cameraShake;

    void Start()
    {
        if (target != null)
        {
            // Preserve current camera position
            offset = transform.position - target.position;
        }

        cameraShake = GetComponent<CameraShake>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.deltaTime
        );

        if (cameraShake != null)
        {
            transform.position += cameraShake.GetShakeOffset();
        }
    }
}