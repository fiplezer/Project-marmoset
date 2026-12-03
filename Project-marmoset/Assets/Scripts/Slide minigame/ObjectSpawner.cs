
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    public GameObject stonePrefab;
    public GameObject beePrefab;

    public float spawnRate = 2f;

    public float stoneHeight = -3f;
    public float beeHeight = 2f;
    public float spawnDistance = 12f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnRate)
        {
            SpawnObjects();
            timer = 0f;
        }
    }

    void SpawnObjects()
    {
        float spawnX = Camera.main.transform.position.x + spawnDistance;

        Vector2 stonePosition = new Vector2(
            spawnX, stoneHeight
        );

        Vector2 beePosition = new Vector2(
            spawnX, beeHeight
        );

        Spawn(stonePrefab, stonePosition);
        Spawn(beePrefab, beePosition);
    }

    void Spawn(GameObject prefab, Vector2 position)
    {
        GameObject obj = Instantiate(
            prefab, position, Quaternion.identity
        );

        obj.GetComponent<ObjectMovement>().SetSpeed();
    }
}