using System;
using System.Collections;
using UnityEngine;

public class VisGeraakt : MonoBehaviour, IInteractable
{
    [SerializeField] private float fadeInDuration = 0.5f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    private bool hasBeenHit;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer[] spriteRenderers;
    private float[] originalAlphas;

    public event Action<VisGeraakt> HitFinished;
    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);

        originalAlphas = new float[spriteRenderers.Length];

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalAlphas[i] = spriteRenderers[i].color.a;
            SetAlpha(i, 0f);
        }

        StartCoroutine(Fade(0f, 1f, fadeInDuration));
    }

    private void Update()
    {
        if (hasBeenHit)
        {
            return;
        }
    }

    private IEnumerator FadeOutAndDestroy()
    {
        yield return StartCoroutine(Fade(GetCurrentAlpha(), 0f, fadeOutDuration));

        HitFinished?.Invoke(this);
        Destroy(gameObject);
    }

    private IEnumerator Fade(float startAlpha, float endAlpha, float duration)
    {
        if (duration <= 0f)
        {
            SetAllAlphas(endAlpha);
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float alpha = Mathf.Lerp(startAlpha, endAlpha, progress);

            SetAllAlphas(alpha);
            yield return null;
        }

        SetAllAlphas(endAlpha);
    }

    private float GetCurrentAlpha()
    {
        if (spriteRenderers == null || spriteRenderers.Length == 0)
        {
            return 0f;
        }

        return spriteRenderers[0].color.a;
    }

    private void SetAllAlphas(float alpha)
    {
        if (spriteRenderers == null)
        {
            return;
        }

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            SetAlpha(i, alpha);
        }
    }

    private void SetAlpha(int index, float alpha)
    {
        Color color = spriteRenderers[index].color;
        color.a = originalAlphas[index] * alpha;
        spriteRenderers[index].color = color;
    }

    public void Interact()
    {
        if (hasBeenHit)
        {
            return;
        }

        hasBeenHit = true;
        StartCoroutine(FadeOutAndDestroy());
    }
}
