using System.Collections;
using UnityEngine;

public class Bubbel : MonoBehaviour
{
    [Header("Fade")]
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    [Header("Wachttijden")]
    [SerializeField] private Vector2 startDelay = new Vector2(0f, 2f);
    [SerializeField] private Vector2 zichtbareDuur = new Vector2(1f, 3f);
    [SerializeField] private Vector2 respawnDelay = new Vector2(0.5f, 2f);

    [Header("Beweging")]
    [SerializeField] private Vector2 bewegingGrootte = new Vector2(0.1f, 0.05f);
    [SerializeField] private Vector2 bewegingSnelheid = new Vector2(1f, 1.5f);

    private SpriteRenderer spriteRenderer;
    private BubbelSpawner spawner;

    private float origineleAlpha;
    private float randomFase;
    private Vector3 basisPositie;
    private bool beweegt;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        origineleAlpha = spriteRenderer.color.a;

        randomFase = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        if (!beweegt)
        {
            return;
        }

        float tijd = Time.time + randomFase;

        float bewegingX = Mathf.Sin(tijd * bewegingSnelheid.x)
            * bewegingGrootte.x;

        float bewegingY = Mathf.Sin(tijd * bewegingSnelheid.y)
            * bewegingGrootte.y;

        transform.position = basisPositie + new Vector3(
            bewegingX,
            bewegingY,
            0f);
    }

    public void Initialize(BubbelSpawner bubbelSpawner, Sprite sprite)
    {
        spawner = bubbelSpawner;
        spriteRenderer.sprite = sprite;

        basisPositie = transform.position;
        SetAlpha(0f);

        StartCoroutine(BubbelRoutine());
    }

    private IEnumerator BubbelRoutine()
    {
        yield return new WaitForSeconds(
            GetRandomTime(startDelay));

        beweegt = true;

        while (true)
        {
            yield return Fade(0f, 1f, fadeInDuration);

            yield return new WaitForSeconds(
                GetRandomTime(zichtbareDuur));

            yield return Fade(1f, 0f, fadeOutDuration);

            beweegt = false;

            basisPositie = spawner.GetRandomPosition();
            transform.position = basisPositie;
            spriteRenderer.sprite = spawner.GetRandomSprite();

            yield return new WaitForSeconds(
                GetRandomTime(respawnDelay));

            beweegt = true;
        }
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        if (duration <= 0f)
        {
            SetAlpha(endAlpha);
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float alpha = Mathf.Lerp(startAlpha, endAlpha, progress);

            SetAlpha(alpha);
            yield return null;
        }

        SetAlpha(endAlpha);
    }

    private float GetRandomTime(Vector2 range)
    {
        float minimum = Mathf.Min(range.x, range.y);
        float maximum = Mathf.Max(range.x, range.y);

        return Random.Range(minimum, maximum);
    }

    private void SetAlpha(float alpha)
    {
        Color color = spriteRenderer.color;
        color.a = origineleAlpha * alpha;
        spriteRenderer.color = color;
    }
}