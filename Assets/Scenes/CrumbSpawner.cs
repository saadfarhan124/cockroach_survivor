using UnityEngine;
using System.Collections;

public class CrumbSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject crumbPrefab;

    [Header("Spawn Blocking")]
    public LayerMask noSpawnMask;   // Assign NoSpawnZone layer

    [Header("Settings")]
    public float spawnInterval = 2f;
    public float spawnRadius = 8f;
    public float crumbHeight = 0.1f;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (GameManager.Instance != null && GameManager.Instance.isGameOver)
                yield break;

            yield return new WaitForSeconds(spawnInterval);

            Vector3 pos;
            if (TryGetValidSpawnPosition(out pos))
            {
                Instantiate(crumbPrefab, pos, Quaternion.identity);
            }
        }
    }

    bool TryGetValidSpawnPosition(out Vector3 pos)
    {
        for (int attempt = 0; attempt < 20; attempt++)
        {
            Vector3 testPos = new Vector3(
                Random.Range(-spawnRadius, spawnRadius),
                crumbHeight,
                Random.Range(-spawnRadius, spawnRadius)
            );

            // Reject if inside blocked area
            if (!Physics.CheckSphere(testPos, 0.4f, noSpawnMask))
            {
                pos = testPos;
                return true;
            }
        }

        pos = Vector3.zero;
        return false;
    }
}