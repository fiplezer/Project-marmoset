using UnityEngine;

public class Parallax : MonoBehaviour
{
    public float speed = 0.2f;

    private SpriteRenderer[] clouds;
    private Camera mainCamera;

    void Start()
    {
        GameObject[] cloudObjects =
            GameObject.FindGameObjectsWithTag("Cloud");

        clouds = new SpriteRenderer[cloudObjects.Length];
        mainCamera = Camera.main;

        for (int i = 0; i < cloudObjects.Length; i++)
        {
            clouds[i] = cloudObjects[i].GetComponent<SpriteRenderer>();
        }

        if (clouds.Length < 2 || mainCamera == null)
        {
            Debug.LogError("Check your clouds and Main Camera!");
            enabled = false;
        }
    }

    void Update()
    {
        float cameraLeft = mainCamera.ViewportToWorldPoint(
            new Vector3(0, 0.5f, -mainCamera.transform.position.z)
        ).x;

        foreach (SpriteRenderer cloud in clouds)
        {
            cloud.transform.position +=
                Vector3.left * speed * Time.deltaTime;

            if (cloud.bounds.max.x < cameraLeft)
            {
                SpriteRenderer partner = null;
                float closestY = float.MaxValue;

                foreach (SpriteRenderer other in clouds)
                {
                    if (other == cloud) continue;

                    float difference = Mathf.Abs(
                        cloud.transform.position.y -
                        other.transform.position.y
                    );

                    if (difference < closestY)
                    {
                        closestY = difference;
                        partner = other;
                    }
                }

                if (partner != null)
                {
                    float distance =
                        partner.bounds.max.x - cloud.bounds.min.x;

                    cloud.transform.position +=
                        Vector3.right * distance;
                }
            }
        }
    }
}
