using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject stonePrefab;
    public GameObject beePrefab;

    public float stoneHeight = 1f;
    public float beeHeight = 3f;
    public float spawnDistance = 5f;

    public float minSpawnInterval = 1f;
    public float maxSpawnInterval = 4f;

    private float stoneTimer;
    private float beeTimer;

    private float nextStoneSpawn;
    private float nextBeeSpawn;

    void Start()
    {
        SetNextStoneSpawn();
        SetNextBeeSpawn();
    }

    void Update()
    {
        stoneTimer += Time.deltaTime;
        beeTimer += Time.deltaTime;

        if (stoneTimer >= nextStoneSpawn)
        {
            Spawn(stonePrefab, stoneHeight);
            stoneTimer = 0f;
            SetNextStoneSpawn();
        }

        if (beeTimer >= nextBeeSpawn)
        {
            Spawn(beePrefab, beeHeight);
            beeTimer = 0f;
            SetNextBeeSpawn();
        }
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

        obj.GetComponent<ObjectMovement>().SetSpeed();
    }
}