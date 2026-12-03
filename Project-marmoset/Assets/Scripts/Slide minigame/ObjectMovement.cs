
using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    public float startingSpeed = 5f;
    public float speedIncrease = 0.2f;

    private float currentSpeed;
    private static float gameTime;

    void Start()
    {
        currentSpeed = startingSpeed;
    }

    public void SetSpeed()
    {
        currentSpeed = startingSpeed +
            (gameTime * speedIncrease);
    }

    void Update()
    {
        gameTime += Time.deltaTime;

        transform.Translate(
            Vector2.left * currentSpeed * Time.deltaTime
        );

        if (Camera.main != null)
        {
            float cameraLeft = Camera.main.transform.position.x
                - Camera.main.orthographicSize * Camera.main.aspect;

            if (transform.position.x < cameraLeft - 3f)
            {
                Destroy(gameObject);
            }
        }
    }
}
