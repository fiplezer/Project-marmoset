using UnityEngine;

public class BubbelSpawner : MonoBehaviour
{
    [Header("Bubbels")]
    [SerializeField] private Bubbel bubbelPrefab;
    [SerializeField] private Sprite[] bubbelSprites;
    [SerializeField] private int aantalBubbels = 3;

    [Header("Spawn area")]
    [SerializeField] private Vector2 areaSize = new Vector2(5f, 3f);
    [SerializeField] private Vector2 areaOffset;

    private void Start()
    {
        if (bubbelPrefab == null || bubbelSprites == null || bubbelSprites.Length == 0)
        {
            Debug.LogWarning("Vul de BubbelSpawner volledig in via de Inspector.");
            return;
        }

        for (int i = 0; i < aantalBubbels; i++)
        {
            SpawnBubbel();
        }
    }

    private void SpawnBubbel()
    {
        Bubbel bubbel = Instantiate(
            bubbelPrefab,
            GetRandomPosition(),
            Quaternion.identity);

        bubbel.Initialize(this, GetRandomSprite());
    }

    public Vector3 GetRandomPosition()
    {
        float randomX = Random.Range(-areaSize.x / 2f, areaSize.x / 2f);
        float randomY = Random.Range(-areaSize.y / 2f, areaSize.y / 2f);

        Vector3 localPosition = new Vector3(
            areaOffset.x + randomX,
            areaOffset.y + randomY,
            0f);

        return transform.TransformPoint(localPosition);
    }

    public Sprite GetRandomSprite()
    {
        return bubbelSprites[Random.Range(0, bubbelSprites.Length)];
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        Matrix4x4 oldMatrix = Gizmos.matrix;
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.DrawWireCube(
            new Vector3(areaOffset.x, areaOffset.y, 0f),
            new Vector3(areaSize.x, areaSize.y, 0f));

        Gizmos.matrix = oldMatrix;
    }
}