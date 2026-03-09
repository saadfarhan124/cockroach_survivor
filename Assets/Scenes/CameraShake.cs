using UnityEngine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    public float duration = 0.18f;
    public float magnitude = 0.25f;

    float shakeTimer = 0f;

    void Awake()
    {
        Instance = this;
    }

    public void Shake()
    {
        shakeTimer = duration;
    }

    public Vector3 GetShakeOffset()
    {
        if (shakeTimer > 0)
        {
            shakeTimer -= Time.deltaTime;

            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            return new Vector3(x, y, 0);
        }

        return Vector3.zero;
    }
}