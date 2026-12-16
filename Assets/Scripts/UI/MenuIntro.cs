using UnityEngine;
using System.Collections;

public class MenuIntro : MonoBehaviour
{
    [Header("Animasyonlu objeler")]
    public RectTransform logo;
    public RectTransform[] buttons;   // sirayla: Play, Settings, Exit

    [Header("Ayarlar")]
    public float logoOffset = 120f;     // logo ne kadar yukaridan gelsin
    public float buttonOffset = 60f;    // butonlar ne kadar asagidan gelsin
    public float duration = 0.6f;       // her objenin animasyon suresi
    public float logoDelay = 0.15f;     // logo baslamadan once bekleme
    public float buttonStagger = 0.12f; // butonlar arasi gecikme

    void Start()
    {
        StartCoroutine(Animate(logo, logoOffset, logoDelay));

        for (int i = 0; i < buttons.Length; i++)
        {
            float delay = logoDelay + 0.25f + i * buttonStagger;
            StartCoroutine(Animate(buttons[i], -buttonOffset, delay));
        }
    }

    IEnumerator Animate(RectTransform target, float offsetY, float delay)
    {
        if (target == null) yield break;

        // Saydamlik icin CanvasGroup kullaniyoruz; yoksa kendimiz ekliyoruz
        CanvasGroup group = target.GetComponent<CanvasGroup>();
        if (group == null) group = target.gameObject.AddComponent<CanvasGroup>();

        // Baslangic durumu: kaydirilmis ve gorunmez
        Vector2 endPos = target.anchoredPosition;
        Vector2 startPos = endPos + new Vector2(0f, offsetY);
        target.anchoredPosition = startPos;
        group.alpha = 0f;
        group.blocksRaycasts = false;

        yield return new WaitForSecondsRealtime(delay);

        float t = 0f;
        while (t < duration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / duration);
            float eased = 1f - Mathf.Pow(1f - p, 3f);   // ease-out: hizli baslar, yumusak durur

            target.anchoredPosition = Vector2.LerpUnclamped(startPos, endPos, eased);
            group.alpha = eased;
            yield return null;
        }

        // Tam yerine oturt
        target.anchoredPosition = endPos;
        group.alpha = 1f;
        group.blocksRaycasts = true;
    }
}