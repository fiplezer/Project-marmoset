using System.Collections;
using UnityEngine;

public class BeerEnVisSpawner : MonoBehaviour
{
    [Header("Beer Instellingen")]
    [SerializeField] private BeerController bearPrefab;
    [SerializeField] private int maximumBeren = 5;

    [Header("Random Snelheid")]
    [SerializeField] private float minimumSpeed = 1f;
    [SerializeField] private float maximumSpeed = 3f;

    [Header("Vis Instellingen")]
    [SerializeField] private VisGeraakt[] visPrefabs;
    [SerializeField] private int maximumVissen = 10;

    [Header("Random Spawn Positie")]
    [SerializeField] private Vector2 spawnAreaMin = new Vector2(-5f, -2f);
    [SerializeField] private Vector2 spawnAreaMax = new Vector2(5f, 2f);

    [Header("Replacement Spawn")]
    [SerializeField] private float replacementSpawnDelay = 1f;

    [Header("Spawn Collision")]
    [SerializeField] private float minimumSpawnDistance = 1.5f;
    [SerializeField] private int spawnPositionAttempts = 30;
    [SerializeField] private LayerMask spawnBlockingLayers = ~0;

    private int activeBearCount;
    private int activeVisCount;

    private void Start()
    {
        maximumBeren = Mathf.Max(0, maximumBeren);
        minimumSpeed = Mathf.Max(0f, minimumSpeed);
        maximumSpeed = Mathf.Max(minimumSpeed, maximumSpeed);

        for (int i = 0; i < maximumBeren; i++)
        {
            SpawnBear();
        }

        maximumVissen = Mathf.Max(0, maximumVissen);

        for (int i = 0; i < maximumVissen; i++)
        {
            SpawnVis();
        }
    }

    private void SpawnBear()
    {
        if (bearPrefab == null || activeBearCount >= maximumBeren)
        {
            return;
        }

        if (!TryGetFreeSpawnPosition(out Vector3 spawnPosition))
        {
            return;
        }

        BeerController bear = Instantiate(
            bearPrefab,
            spawnPosition,
            Quaternion.identity);

        bear.Initialize(Random.Range(minimumSpeed, maximumSpeed));
        bear.HitFinished += OnBearHit;

        activeBearCount++;
    }

    private void SpawnVis()
    {
        if (visPrefabs == null ||
            visPrefabs.Length == 0 ||
            activeVisCount >= maximumVissen)
        {
            return;
        }

        if (!TryGetFreeSpawnPosition(out Vector3 spawnPosition))
        {
            return;
        }

        VisGeraakt selectedFishPrefab =
            visPrefabs[Random.Range(0, visPrefabs.Length)];

        if (selectedFishPrefab == null)
        {
            return;
        }

        VisGeraakt vis = Instantiate(
            selectedFishPrefab,
            spawnPosition,
            Quaternion.identity);

        vis.HitFinished += OnVisHit;

        activeVisCount++;
    }

    private void OnBearHit(BeerController bear)
    {
        bear.HitFinished -= OnBearHit;
        activeBearCount--;

        StartCoroutine(SpawnReplacementBeer());
    }

    private void OnVisHit(VisGeraakt vis)
    {
        vis.HitFinished -= OnVisHit;
        activeVisCount--;

        StartCoroutine(SpawnReplacementVis());
    }

    private IEnumerator SpawnReplacementBeer()
    {
        yield return new WaitForSeconds(replacementSpawnDelay);

        SpawnBear();
    }

    private IEnumerator SpawnReplacementVis()
    {
        yield return new WaitForSeconds(replacementSpawnDelay);
        SpawnVis();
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

    private bool TryGetFreeSpawnPosition(out Vector3 spawnPosition)
    {
        for (int attempt = 0; attempt < spawnPositionAttempts; attempt++)
        {
            spawnPosition = new Vector3(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y),
                transform.position.z);

            Collider2D overlappingCollider = Physics2D.OverlapCircle(
                spawnPosition,
                minimumSpawnDistance,
                spawnBlockingLayers);

            if (overlappingCollider == null)
            {
                return true;
            }
        }

        spawnPosition = Vector3.zero;

        Debug.LogWarning(
            "Geen vrije spawn plek, probeer het spawngebied te vergroten of het aantal objecten te verminderen.");

        return false;
    }
}