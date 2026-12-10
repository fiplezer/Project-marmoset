using UnityEngine;

public class ParallaxGrass : MonoBehaviour
{
    public float speed = 0.2f;

    private SpriteRenderer[] grass;
    private Camera mainCamera;

    void Start()
    {
        GameObject[] grassObjects =
            GameObject.FindGameObjectsWithTag("Grass");

        grass = new SpriteRenderer[grassObjects.Length];
        mainCamera = Camera.main;

        for (int i = 0; i < grassObjects.Length; i++)
        {
            grass[i] = grassObjects[i].GetComponent<SpriteRenderer>();
        }

        if (grass.Length < 2 || mainCamera == null)
        {
            Debug.LogError("Check your grass and Main Camera!");
            enabled = false;
        }
    }

    void Update()
    {
        float cameraLeft = mainCamera.ViewportToWorldPoint(
            new Vector3(0, 0.5f, -mainCamera.transform.position.z)
        ).x;

        foreach (SpriteRenderer gr in grass)
        {
            gr.transform.position +=
                Vector3.left * speed * Time.deltaTime;

            if (gr.bounds.max.x < cameraLeft)
            {
                SpriteRenderer partner = null;
                float closestY = float.MaxValue;

                foreach (SpriteRenderer other in grass)
                {
                    if (other == gr) continue;

                    float difference = Mathf.Abs(
                        gr.transform.position.y -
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
                        partner.bounds.max.x - gr.bounds.min.x;

                    gr.transform.position +=
                        Vector3.right * distance;
                }
            }
        }
    }
}