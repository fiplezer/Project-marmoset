using System.Collections;
using UnityEngine;

public class BeerSpawner : MonoBehaviour
{
    [Header("Bear Settings")]
    [SerializeField] private BeerController bearPrefab;
    [SerializeField] private int maximumBears = 5;

    [Header("Random Speed")]
    [SerializeField] private float minimumSpeed = 1f;
    [SerializeField] private float maximumSpeed = 3f;

    [Header("Random Spawn Position")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-5f, -2f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(5f, 2f);

    [Header("Replacement Spawn")]
    [SerializeField] private float replacementSpawnDelay = 1f;

    private int activeBearCount;

    private void Start()
    {
        maximumBears = Mathf.Max(0, maximumBears);
        minimumSpeed = Mathf.Max(0f, minimumSpeed);
        maximumSpeed = Mathf.Max(minimumSpeed, maximumSpeed);

        for (int i = 0; i < maximumBears; i++)
        {
            SpawnBear();
        }
    }

    private void SpawnBear()
    {
        if (bearPrefab == null || activeBearCount >= maximumBears)
        {
            return;
        }

        Vector3 spawnPosition = new Vector3(
            Random.Range(spawnAreaMin.x, spawnAreaMax.x),
            Random.Range(spawnAreaMin.y, spawnAreaMax.y),
            transform.position.z);

        BeerController bear = Instantiate(bearPrefab, spawnPosition, Quaternion.identity);
        bear.Initialize(Random.Range(minimumSpeed, maximumSpeed));
        bear.HitFinished += OnBearHit;

        activeBearCount++;
    }

    private void OnBearHit(BeerController bear)
    {
        bear.HitFinished -= OnBearHit;
        activeBearCount--;

        StartCoroutine(SpawnReplacement());
    }

    private IEnumerator SpawnReplacement()
    {
        yield return new WaitForSeconds(replacementSpawnDelay);

        SpawnBear();
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 center = new Vector3(
            (spawnAreaMin.x + spawnAreaMax.x) / 2f,
            (spawnAreaMin.y + spawnAreaMax.y) / 2f,
            transform.position.z);

        Vector3 size = new Vector3(
            Mathf.Abs(spawnAreaMax.x - spawnAreaMin.x),
            Mathf.Abs(spawnAreaMax.y - spawnAreaMin.y),
            0.1f);

        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(center, size);
    }
}