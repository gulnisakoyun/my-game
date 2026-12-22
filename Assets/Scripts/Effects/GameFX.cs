using UnityEngine;

// Hafif oyun ici efektler: partikul patlamasi, tek partikul (iz), genisleyen halka.
// Hicbir asset gerektirmez; sprite'lar kodla uretilir.
// Renkler SADECE stil rehberi paletinden: beyaz, altin #FBD38D, seftali #F6B47A.
public static class GameFX
{
    public static readonly Color White = Color.white;
    public static readonly Color Gold = new Color32(0xFB, 0xD3, 0x8D, 0xFF);
    public static readonly Color Peach = new Color32(0xF6, 0xB4, 0x7A, 0xFF);

    // Rehber: efektler Order in Layer 20
    public const int SortingOrder = 20;

    static Sprite dotSprite;
    static Sprite ringSprite;

    static Sprite Dot
    {
        get
        {
            if (dotSprite == null) dotSprite = MakeCircle(32, false);
            return dotSprite;
        }
    }

    static Sprite Ring
    {
        get
        {
            if (ringSprite == null) ringSprite = MakeCircle(128, true);
            return ringSprite;
        }
    }

    // Her yone dagilan kucuk partikuller (coin, kirilma, odul)
    public static void Burst(Vector3 position, int count, float speed, float life, float size, params Color[] colors)
    {
        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, Mathf.PI * 2f);
            Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed * Random.Range(0.5f, 1f);
            Color color = colors[Random.Range(0, colors.Length)];
            Spawn(position, velocity, Random.Range(life * 0.7f, life), size * Random.Range(0.7f, 1.2f), color, 0f, SortingOrder);
        }
    }

    // Tek partikul (rocket izi gibi surekli efektler icin)
    public static void Spawn(Vector3 position, Vector2 velocity, float life, float size, Color color, float gravity, int sortingOrder)
    {
        GameObject go = new GameObject("FX");
        go.transform.position = position;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Dot;
        sr.color = color;
        sr.sortingOrder = sortingOrder;

        go.AddComponent<FXParticle>().Init(velocity, life, size, gravity);
    }

    // Disari dogru genisleyip kaybolan halka (magnet, mystery odulu)
    public static void RingPulse(Vector3 position, Color color, float endSize, float life)
    {
        GameObject go = new GameObject("FX_Ring");
        go.transform.position = position;

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Ring;
        sr.color = color;
        sr.sortingOrder = SortingOrder;

        go.AddComponent<FXRing>().Init(endSize, life);
    }

    // Yumusak kenarli daire veya ince halka; 1 birim genisliginde
    static Sprite MakeCircle(int res, bool ring)
    {
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;

        float r = res * 0.5f;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float dx = x + 0.5f - r;
                float dy = y + 0.5f - r;
                float d = Mathf.Sqrt(dx * dx + dy * dy) / r; // 0 = merkez, 1 = kenar

                float a = ring
                    ? Mathf.Clamp01(1f - Mathf.Abs(d - 0.85f) / 0.1f)
                    : Mathf.Clamp01((1f - d) / 0.35f);

                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, res, res), new Vector2(0.5f, 0.5f), res);
    }
}

// Hareket eder, kuculur, solar ve kendini siler
public class FXParticle : MonoBehaviour
{
    Vector2 velocity;
    float life;
    float age;
    float size;
    float gravity;
    SpriteRenderer sr;
    Color baseColor;

    public void Init(Vector2 startVelocity, float lifetime, float startSize, float gravityAmount)
    {
        velocity = startVelocity;
        life = Mathf.Max(lifetime, 0.01f);
        size = startSize;
        gravity = gravityAmount;
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        transform.localScale = Vector3.one * size;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        age += dt;
        float t = age / life;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        velocity.y -= gravity * dt;
        velocity *= 1f - Mathf.Clamp01(2.5f * dt); // Hafif suruklenme: patlama yavaslayarak durur
        transform.position += (Vector3)(velocity * dt);
        transform.localScale = Vector3.one * size * (1f - t * 0.6f);

        Color c = baseColor;
        c.a = baseColor.a * (1f - t);
        sr.color = c;
    }
}

// Halkayi buyutur ve sondurur
public class FXRing : MonoBehaviour
{
    float endSize;
    float life;
    float age;
    SpriteRenderer sr;
    Color baseColor;

    public void Init(float targetSize, float lifetime)
    {
        endSize = targetSize;
        life = Mathf.Max(lifetime, 0.01f);
        sr = GetComponent<SpriteRenderer>();
        baseColor = sr.color;
        transform.localScale = Vector3.one * endSize * 0.2f;
    }

    void Update()
    {
        age += Time.deltaTime;
        float t = age / life;

        if (t >= 1f)
        {
            Destroy(gameObject);
            return;
        }

        float eased = 1f - (1f - t) * (1f - t); // Hizli baslar, yavaslar
        transform.localScale = Vector3.one * Mathf.Lerp(endSize * 0.2f, endSize, eased);

        Color c = baseColor;
        c.a = baseColor.a * (1f - t);
        sr.color = c;
    }
}
