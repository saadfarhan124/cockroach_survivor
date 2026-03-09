using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class StompManager : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject warningPrefab;
    public GameObject bootPrefab;

    [Header("References")]
    public Transform player;
    public Transform floorPlane;

    [Header("Spawn Blocking")]
    public LayerMask noSpawnMask;

    [Header("Settings")]
    public float stompInterval = 1.2f;
    public int stompsPerWave = 3;
    public float warningDuration = 0.8f;
    public float dropHeight = 8f;
    public float playerTargetRadius = 3f;
    public float spawnRadius = 8f;

    [Header("Spacing")]
    public float minStompSpacing = 2.5f;

    List<Vector3> recentStompPositions = new List<Vector3>();

    void Start()
    {
        StartCoroutine(StompRoutine());
    }

    IEnumerator StompRoutine()
    {
        while (true)
        {
            if (GameManager.Instance != null && GameManager.Instance.isGameOver)
                yield break;

            yield return new WaitForSeconds(stompInterval);

            recentStompPositions.Clear();

            // First stomp near player
            SpawnSingleStomp(true);

            // Remaining stomps (no delay)
            for (int i = 1; i < stompsPerWave; i++)
                SpawnSingleStomp(false);
        }
    }

    void SpawnSingleStomp(bool nearPlayer)
    {
        Vector3 pos;
        if (!TryGetValidSpawnPosition(nearPlayer, out pos)) return;

        // Random facing direction (shared by warning + boot)
        float randomY = Random.Range(0f, 360f);
        Quaternion warningRot = Quaternion.Euler(90f, randomY, 0f);

        GameObject warning = Instantiate(
            warningPrefab,
            pos + Vector3.up * 0.02f,
            warningRot
        );

        StartCoroutine(HandleStomp(pos, warning, warningRot));
    }

    bool TryGetValidSpawnPosition(bool nearPlayer, out Vector3 pos)
    {
        for (int i = 0; i < 20; i++)
        {
            if (nearPlayer && player != null)
            {
                Vector2 offset = Random.insideUnitCircle * playerTargetRadius;
                pos = new Vector3(
                    player.position.x + offset.x,
                    floorPlane.position.y,
                    player.position.z + offset.y
                );
            }
            else
            {
                pos = new Vector3(
                    Random.Range(-spawnRadius, spawnRadius),
                    floorPlane.position.y,
                    Random.Range(-spawnRadius, spawnRadius)
                );
            }

            // Reject no-spawn zones + too-close stomps
            if (!Physics.CheckSphere(pos, 0.6f, noSpawnMask) && IsFarFromOtherStomps(pos))
            {
                recentStompPositions.Add(pos);
                return true;
            }
        }

        pos = Vector3.zero;
        return false;
    }

    bool IsFarFromOtherStomps(Vector3 pos)
    {
        foreach (var p in recentStompPositions)
        {
            if ((p - pos).sqrMagnitude < minStompSpacing * minStompSpacing)
                return false;
        }
        return true;
    }

    IEnumerator HandleStomp(Vector3 pos, GameObject warning, Quaternion warningRot)
    {
        yield return new WaitForSeconds(warningDuration);

        if (warning != null) Destroy(warning);

        // Match boot facing to warning mat direction
        Quaternion bootRot = Quaternion.Euler(0f, warningRot.eulerAngles.y, 0f);

        GameObject boot = Instantiate(bootPrefab, pos + Vector3.up * dropHeight, bootRot);

        yield return StartCoroutine(DropBoot(boot, pos));

        if (player != null && (player.position - pos).sqrMagnitude < 1.2f * 1.2f)
            GameManager.Instance.GameOver();

        yield return new WaitForSeconds(0.4f);

        if (boot != null) Destroy(boot);
    }

    IEnumerator DropBoot(GameObject boot, Vector3 pos)
    {
        float dropSpeed = 35f;
        float groundY = floorPlane.position.y;

        while (boot != null && boot.transform.position.y > groundY)
        {
            boot.transform.position = Vector3.MoveTowards(
                boot.transform.position,
                new Vector3(pos.x, groundY, pos.z),
                dropSpeed * Time.deltaTime
            );
            yield return null;
        }

        StartCoroutine(ImpactScale(boot));

        if (CameraShake.Instance != null)
            CameraShake.Instance.Shake();

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayStomp();
    }

    IEnumerator ImpactScale(GameObject boot)
    {
        if (boot == null) yield break;

        Vector3 original = boot.transform.localScale;
        boot.transform.localScale = original * 1.1f;
        yield return new WaitForSeconds(0.05f);
        if (boot != null) boot.transform.localScale = original;
    }
}