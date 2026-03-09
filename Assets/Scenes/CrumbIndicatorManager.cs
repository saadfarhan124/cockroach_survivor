using UnityEngine;
using System.Collections.Generic;

public class CrumbIndicatorManager : MonoBehaviour
{
    public GameObject arrowPrefab;

    private Camera cam;
    private Dictionary<string, GameObject> activeArrows = new Dictionary<string, GameObject>();

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        UpdateArrows();
    }

    void UpdateArrows()
    {
        GameObject[] crumbs = GameObject.FindGameObjectsWithTag("Crumb");

        HashSet<string> sidesUsed = new HashSet<string>();

        foreach (GameObject crumb in crumbs)
        {
            Vector3 viewportPos = cam.WorldToViewportPoint(crumb.transform.position);

            bool offScreen = viewportPos.x < 0 || viewportPos.x > 1 ||
                             viewportPos.y < 0 || viewportPos.y > 1 ||
                             viewportPos.z < 0;

            if (!offScreen)
                continue;

            string side = GetSide(viewportPos);

            if (sidesUsed.Contains(side))
                continue;

            sidesUsed.Add(side);

            if (!activeArrows.ContainsKey(side))
            {
                GameObject arrow = Instantiate(arrowPrefab, transform);
                activeArrows.Add(side, arrow);
            }

            PositionArrow(activeArrows[side], crumb.transform.position);
            activeArrows[side].SetActive(true);
        }

        // Disable unused arrows
        foreach (var pair in activeArrows)
        {
            if (!sidesUsed.Contains(pair.Key))
                pair.Value.SetActive(false);
        }
    }

    string GetSide(Vector3 viewportPos)
    {
        if (viewportPos.x < 0) return "Left";
        if (viewportPos.x > 1) return "Right";
        if (viewportPos.y < 0) return "Bottom";
        if (viewportPos.y > 1) return "Top";

        return "None";
    }

    void PositionArrow(GameObject arrow, Vector3 worldPos)
    {
        Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

        float margin = 40f;

        screenPos.x = Mathf.Clamp(screenPos.x, margin, Screen.width - margin);
        screenPos.y = Mathf.Clamp(screenPos.y, margin, Screen.height - margin);

        arrow.transform.position = screenPos;

        Vector3 dir = (worldPos - cam.transform.position).normalized;
        float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        arrow.transform.rotation = Quaternion.Euler(0, 0, -angle);
    }
}