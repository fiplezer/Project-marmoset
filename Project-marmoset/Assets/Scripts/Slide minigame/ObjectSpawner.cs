using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject stonePrefab;
    public GameObject beePrefab;
    public GameObject beetlePrefab;
    [Header("Spawn Settings")]
    public float stoneHeight = 1f;
    public float beeHeight = 3f;
    public float beetleHeight = 1f;
    public float spawnDistance = 5f;
    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 4f;
    public float minDistanceBetweenSpawns = 2f;
    private float stoneTimer;
    private float beetleTimer;
    private float beeTimer;
    private float nextStoneSpawn;
    private float nextBeeSpawn;
    private float nextBeetleSpawn;
    private float spawnCooldown;

    // start het spawnen van de objecten.
    void Start()
    {
        SetNextStoneSpawn();
        SetNextBeeSpawn();
        SetNextBeetleSpawn();
    }

    // spawn de objecten op basis van timers en willekeurige intervals.
    void Update()
    {
        stoneTimer += Time.deltaTime;
        beeTimer += Time.deltaTime;
        beetleTimer += Time.deltaTime;

        spawnCooldown -= Time.deltaTime;

        if (spawnCooldown <= 0f)
        {
            if (stoneTimer >= nextStoneSpawn &&
                beeTimer >= nextBeeSpawn &&
                beetleTimer >= nextBeetleSpawn)
            {
                float randomValue = Random.value;
                if (randomValue > 0.33f)
                    SpawnStone();
                else if (randomValue > 0.66f)
                    SpawnBee();
                else
                    SpawnBeetle();
            }
            else if (stoneTimer >= nextStoneSpawn)
            {
                SpawnStone();
            }
            else if (beeTimer >= nextBeeSpawn)
            {
                SpawnBee();
            }
            else if (beetleTimer >= nextBeetleSpawn)
            {
                SpawnBeetle();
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

    void SpawnBeetle()
    {
        Spawn(beetlePrefab, beetleHeight);

        beetleTimer = 0f;
        SetNextBeetleSpawn();

        beetleTimer = 0f;
        SetNextBeetleSpawn();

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

    void SetNextBeetleSpawn()
    {
        nextBeetleSpawn = Random.Range(minSpawnInterval, maxSpawnInterval);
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