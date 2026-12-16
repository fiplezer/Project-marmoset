using UnityEngine;

public class ObjectMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float startingSpeed = 5f;
    public float speedIncrease = 0.2f;

    private float currentSpeed;

    /// versnelt het object hoe langer het spel gespeeld word.
    void Update()
    {
        currentSpeed = startingSpeed + (Time.timeSinceLevelLoad * speedIncrease);

        transform.Translate(Vector2.left * currentSpeed * Time.deltaTime);
    }
}