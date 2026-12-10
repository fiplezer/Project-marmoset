using UnityEngine;

public class ReticleSchud : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Child object met crosshair sprite. Niet gebruiken met de Rigidbody2D.")]
    [SerializeField] private Transform crosshair;

    [Header("Shake")]
    public bool ShakeToggle = true;
    [SerializeField] private float amplitude = 0.15f;  // max distance from center
    [SerializeField] private float frequency = 2f;     // higher = faster wobble

    private Vector3 baseLocalPos;
    private Vector2 seed;

    /// <summary>World position the shot should actually land on.</summary>
    public Vector2 AimPosition => crosshair.position;

    private void Awake()
    {
        baseLocalPos = crosshair.localPosition;
        seed = new Vector2(Random.value * 100f, Random.value * 100f);
    }

    private void Update()
    {
        if (!ShakeToggle)
        {
            crosshair.localPosition = baseLocalPos;
            return;
        }

        float t = Time.time * frequency;

        // PerlinNoise returns 0..1, remap to -1..1 for a smooth wobble
        float x = (Mathf.PerlinNoise(seed.x, t) - 0.5f) * 2f;
        float y = (Mathf.PerlinNoise(seed.y, t) - 0.5f) * 2f;

        crosshair.localPosition = baseLocalPos + new Vector3(x, y, 0f) * amplitude;
    }
}
