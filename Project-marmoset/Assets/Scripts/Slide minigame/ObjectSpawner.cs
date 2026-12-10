using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject stonePrefab;
    public GameObject beePrefab;
    [Header("Spawn Settings")]
    public float stoneHeight = 1f;
    public float beeHeight = 3f;
    public float spawnDistance = 5f;
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 4f;
    public float minDistanceBetweenSpawns = 2f;
    private float stoneTimer;
    private float beeTimer;
    private float nextStoneSpawn;
    private float nextBeeSpawn;
    private float spawnCooldown;

    // start het spawnen van de objecten.
    void Start()
    {
        SetNextStoneSpawn();
        SetNextBeeSpawn();
    }

    // spawn de objecten op basis van timers en willekeurige intervals.
    void Update()
    {
        stoneTimer += Time.deltaTime;
        beeTimer += Time.deltaTime;

        spawnCooldown -= Time.deltaTime;

        if (spawnCooldown <= 0f)
        {
            if (stoneTimer >= nextStoneSpawn &&
                beeTimer >= nextBeeSpawn)
            {
                if (Random.value > 0.5f)
                    SpawnStone();
                else
                    SpawnBee();
            }
            else if (stoneTimer >= nextStoneSpawn)
            {
                SpawnStone();
            }
            else if (beeTimer >= nextBeeSpawn)
            {
                SpawnBee();
            }
        }
    }

    void SpawnStone()
    {
        Spawn(stonePrefab, stoneHeight);

        stoneTimer = 0f;
        SetNextStoneSpawn();

        spawnCooldown = minDistanceBetweenSpawns;
    }

    void SpawnBee()
    {
        Spawn(beePrefab, beeHeight);

        beeTimer = 0f;
        SetNextBeeSpawn();

        spawnCooldown = minDistanceBetweenSpawns;
    }

    void SetNextStoneSpawn()
    {
        nextStoneSpawn = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void SetNextBeeSpawn()
    {
        nextBeeSpawn = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void Spawn(GameObject prefab, float height)
    {
        float spawnX = Camera.main.transform.position.x + spawnDistance;

        Vector2 position = new Vector2(spawnX, height);

        GameObject obj = Instantiate(
            prefab, position, Quaternion.identity
        );
    }
}