using UnityEngine;

public class ParallaxBerg : MonoBehaviour
{
    public float speed = 0.2f;
    public float spacing = 0f;

    private Camera mainCamera;
    private SpriteRenderer[] mountains;

    void Start()
    {
        mainCamera = Camera.main;

        GameObject[] bergObjects =
            GameObject.FindGameObjectsWithTag("Berg");

        mountains = new SpriteRenderer[bergObjects.Length];

        for (int i = 0; i < bergObjects.Length; i++)
        {
            mountains[i] =
                bergObjects[i].GetComponent<SpriteRenderer>();
        }

        if (mountains.Length == 0 || mainCamera == null)
        {
            Debug.LogError("Check your mountains and Main Camera!");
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

        foreach (SpriteRenderer mountain in mountains)
        {
            mountain.transform.position +=
                Vector3.left * speed * Time.deltaTime;

            // Check if the mountain is completely off-screen
            if (mountain.bounds.max.x < cameraLeft)
            {
                // Find the rightmost mountain
                float rightmost = cameraRight;

                foreach (SpriteRenderer other in mountains)
                {
                    if (other == mountain) continue;

                    if (other.bounds.max.x > rightmost)
                    {
                        rightmost = other.bounds.max.x;
                    }
                }

                // Move mountain to the right of the others
                float halfWidth = mountain.bounds.extents.x;

                mountain.transform.position = new Vector3(
                    rightmost + spacing + halfWidth,
                    mountain.transform.position.y,
                    mountain.transform.position.z
                );
            }
        }
    }
}