using UnityEngine;

public class CrumbIndicator : MonoBehaviour
{
    public GameObject arrowPrefab;

    private GameObject arrowInstance;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        arrowInstance = Instantiate(arrowPrefab, FindObjectOfType<Canvas>().transform);
    }

    void Update()
    {
        if (cam == null) return;

        Vector3 screenPos = cam.WorldToViewportPoint(transform.position);

        bool offScreen = screenPos.x < 0 || screenPos.x > 1 ||
                         screenPos.y < 0 || screenPos.y > 1 ||
                         screenPos.z < 0;

        if (offScreen)
        {
            arrowInstance.SetActive(true);

            Vector3 clamped = screenPos;
            clamped.x = Mathf.Clamp(clamped.x, 0.05f, 0.95f);
            clamped.y = Mathf.Clamp(clamped.y, 0.05f, 0.95f);

            arrowInstance.transform.position =
                new Vector3(clamped.x * Screen.width,
                            clamped.y * Screen.height,
                            0);

            Vector3 dir = (transform.position - cam.transform.position).normalized;
            float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            arrowInstance.transform.rotation = Quaternion.Euler(0, 0, -angle);
        }
        else
        {
            arrowInstance.SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (arrowInstance != null)
            Destroy(arrowInstance);
    }
}