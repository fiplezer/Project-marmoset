using UnityEngine;

public class ParallaxBoom : MonoBehaviour
{
    public float speed = 0.2f;
    public float spacing = 0f;

    private Camera mainCamera;
    private SpriteRenderer[] bomen;

    void Start()
    {
        mainCamera = Camera.main;

        GameObject[] bergObjects =
            GameObject.FindGameObjectsWithTag("Boom");

        bomen = new SpriteRenderer[bergObjects.Length];

        for (int i = 0; i < bergObjects.Length; i++)
        {
            bomen[i] =
                bergObjects[i].GetComponent<SpriteRenderer>();
        }

        if (bomen.Length == 0 || mainCamera == null)
        {
            Debug.LogError("Check your bomen and Main Camera!");
            enabled = false;
        }
    }

    void Update()
    {
        float cameraLeft = mainCamera.ViewportToWorldPoint(
            new Vector3(0, 0.5f, -mainCamera.transform.position.z)
        ).x;

        float cameraRight = mainCamera.ViewportToWorldPoint(
            new Vector3(1, 0.5f, -mainCamera.transform.position.z)
        ).x;

        foreach (SpriteRenderer boom in bomen)
        {
            boom.transform.position +=
                Vector3.left * speed * Time.deltaTime;

            // Check if the boom is completely off-screen
            if (boom.bounds.max.x < cameraLeft)
            {
                // Find the rightmost boom
                float rightmost = cameraRight;

                foreach (SpriteRenderer other in bomen)
                {
                    if (other == boom) continue;

                    if (other.bounds.max.x > rightmost)
                    {
                        rightmost = other.bounds.max.x;
                    }
                }

                // Move boom to the right of the others
                float halfWidth = boom.bounds.extents.x;

                boom.transform.position = new Vector3(
                    rightmost + spacing + halfWidth,
                    boom.transform.position.y,
                    boom.transform.position.z
                );
            }
        }
    }
}