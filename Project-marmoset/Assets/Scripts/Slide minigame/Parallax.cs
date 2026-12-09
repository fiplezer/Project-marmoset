using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float speed = 0.2f;

    private Transform[] clouds;
    private float width;

    void Start()
    {
        GameObject[] cloudObjects = GameObject.FindGameObjectsWithTag("Cloud");

        if (cloudObjects.Length < 2)
        {
            Debug.LogError("You need at least 2 cloud objects!");
            enabled = false;
            return;
        }

        clouds = new Transform[cloudObjects.Length];

        for (int i = 0; i < cloudObjects.Length; i++)
        {
            clouds[i] = cloudObjects[i].transform;
        }

        width = cloudObjects[0].GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        foreach (Transform cloud in clouds)
        {
            cloud.position += Vector3.left * speed * Time.deltaTime;

            if (cloud.position.x < -width)
            {
                cloud.position += Vector3.right * width * clouds.Length;
            }
        }
    }
}