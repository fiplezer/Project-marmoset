using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    public float startingSpeed = 5f;
    public float speedIncrease = 0.2f;

    private float currentSpeed;

    void Update()
    {
        currentSpeed = startingSpeed + (Time.timeSinceLevelLoad * speedIncrease);

        transform.Translate(Vector2.left * currentSpeed * Time.deltaTime);
    }
}