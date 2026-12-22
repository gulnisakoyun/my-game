using UnityEngine;
using System.Collections;

public class BreakingPlatform : MonoBehaviour
{
    public float crackDelay = 0.3f;
    public float fallDelay = 0.2f;
    public Color crackColor = Color.red;
    public float shakeAmount = 0.06f; // Kirilmadan once titreme siddeti

    private bool triggered = false;
    private SpriteRenderer sr;
    private Rigidbody2D rb;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (triggered) return;
        if (!collision.gameObject.CompareTag("Player")) return;
        if (collision.transform.position.y < transform.position.y) return;

        triggered = true;

        Invoke(nameof(Crack), 0f);
    }

    void Crack()
    {
        if (this == null || gameObject == null) return;
        if (sr != null) sr.color = crackColor;

        // Kirilma animasyonu 1: kirilmadan once giderek artan titreme
        StartCoroutine(Shake(crackDelay));

        // Slow motion hesabı kaldırıldı, orijinal delay kullanılıyor
        Invoke(nameof(Break), crackDelay);
    }

    void Break()
    {
        if (this == null || gameObject == null) return;
        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 3f; // Çarpan kaldırıldı, orijinal hızına döndü

        // Kirilma animasyonu 2: duserken hafif don, toz cikar, sol
        rb.angularVelocity = Random.Range(-90f, 90f);
        GameFX.Burst(transform.position, 10, 2.5f, 0.45f, 0.18f, GameFX.Peach, GameFX.White);
        StartCoroutine(FadeOut(fallDelay));

        // Slow motion hesabı kaldırıldı, orijinal delay kullanılıyor
        Invoke(nameof(Vanish), fallDelay);
    }

    void Vanish()
    {
        if (this == null || gameObject == null) return;
        Destroy(gameObject);
    }

    IEnumerator Shake(float duration)
    {
        Vector3 basePosition = transform.position;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float amount = shakeAmount * (t / duration);
            transform.position = basePosition + new Vector3(Random.Range(-amount, amount), Random.Range(-amount, amount) * 0.5f, 0f);
            yield return null;
        }
        transform.position = basePosition;
    }

    IEnumerator FadeOut(float duration)
    {
        if (sr == null) yield break;
        Color start = sr.color;
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            Color c = start;
            c.a = Mathf.Lerp(start.a, 0f, t / duration);
            sr.color = c;
            yield return null;
        }
    }
}
