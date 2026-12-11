
using UnityEngine;
using System.Collections;

public class FadeIn : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    [SerializeField] private float duration = 2f;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        Color color = spriteRenderer.color;
        color.a = 0f;
        spriteRenderer.color = color;

        StartCoroutine(FadeInEffect());
    }

    IEnumerator FadeInEffect()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            Color color = spriteRenderer.color;
            color.a = Mathf.Lerp(0f, 1f, elapsed / duration);

            spriteRenderer.color = color;

            yield return null;
        }

        Color finalColor = spriteRenderer.color;
        finalColor.a = 1f;
        spriteRenderer.color = finalColor;
    }
}
