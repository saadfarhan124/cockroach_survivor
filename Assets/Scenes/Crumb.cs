using UnityEngine;

public class Crumb : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        GameManager.Instance.AddScore(1);

        // 🔊 Play pickup sound
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayCrumb();

        Destroy(gameObject);
    }
}