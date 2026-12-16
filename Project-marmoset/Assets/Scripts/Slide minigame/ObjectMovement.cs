
using UnityEngine;
using System.Collections;

public class ObjectMovement : MonoBehaviour
{
    [Header("Speed Settings")]
    public float startingSpeed = 5f;
    public float speedIncrease = 0.2f;

    [Header("Flying Settings")]
    public float moveHeight = 1f;
    public float moveDuration = 1f;

    private float currentSpeed;
    private float verticalOffset;
    private bool isFlying;
    private float previousOffset;

    void Update()
    {
        currentSpeed = startingSpeed +
            (Time.timeSinceLevelLoad * speedIncrease);

        // Normal forward movement
        transform.Translate(
            Vector2.left * currentSpeed * Time.deltaTime
        );

        // Apply upward movement independently
        if (isFlying)
        {
            flyTimer += Time.deltaTime;

            float t = Mathf.Clamp01(flyTimer / moveDuration);

            verticalOffset = Mathf.SmoothStep(
                0f, moveHeight, t
            );

            if (t >= 0.7f)
                isFlying = false;
        }

        transform.Translate(Vector3.up * (verticalOffset - previousOffset));
        previousOffset = verticalOffset;
    }

    private float startY;
    private float flyTimer;

    public void StartFlying()
    {
        if (isFlying || verticalOffset >= moveHeight)
            return;

        startY = transform.position.y;
        flyTimer = 0f;
        isFlying = true;
        previousOffset = 0f;
    }
}