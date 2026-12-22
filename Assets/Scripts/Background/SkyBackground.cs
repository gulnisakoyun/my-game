using UnityEngine;
using UnityEngine.SceneManagement;

// SkyBound gun batimi arka plani (Stil Rehberi - Stil A).
// Katmanlar (arkadan one): gunduz gokyuzu, gece gokyuzu, yildizlar, gunes,
// uzak daglar, yakin daglar, bulutlar.
//
// Sahneye elle eklemek GEREKMEZ: SampleScene yuklenince kendini otomatik kurar
// (boylece SampleScene dosyasi degismez, Gul ile cakisma olmaz).
// Oyun kapaliyken (Edit modu) de gorunur: bunu Editor/SkyBackgroundEditorPreview.cs saglar,
// o onizleme objesi sahneye KAYDEDILMEZ.
// Ayarlari denemek istersen: Play modunda Hierarchy'de "Background" objesini sec.
// Kalici ayar icin bu dosyadaki varsayilan degerleri degistir.
//
// Gorseller: Assets/Sprites/Background/Resources/ (bg_*.png)
[ExecuteAlways]
[DefaultExecutionOrder(1000)] // CameraFollow'dan SONRA calissin, yoksa arka plan titrer
public class SkyBackground : MonoBehaviour
{
    const string GameSceneName = "SampleScene";
    const float BackgroundZ = 5f; // Oyun nesnelerinin (z=0) arkasinda

    [Header("Gece gecisi (kamera yuksekligi, birim)")]
    public float nightStartHeight = 40f;
    public float nightEndHeight = 180f;

    [Header("Parallax (1 = kamerayla birlikte gider, 0 = dunyaya sabit)")]
    [Range(0f, 1f)] public float starParallax = 0.9f;
    [Range(0f, 1f)] public float sunParallax = 0.92f;
    [Range(0f, 1f)] public float farMountainParallax = 0.8f;
    [Range(0f, 1f)] public float nearMountainParallax = 0.6f;
    [Range(0f, 1f)] public float cloudParallax = 0.55f;

    [Header("Opaklik (stil rehberi)")]
    [Range(0f, 1f)] public float sunAlpha = 0.55f;
    [Range(0f, 1f)] public float farMountainAlpha = 0.55f;
    [Range(0f, 1f)] public float nearMountainAlpha = 0.75f;
    [Range(0f, 1f)] public float cloudNightAlpha = 0.45f; // Gece bulutlar biraz silinir

    // Palet: SkyBound_Stil_Rehberi.md
    static readonly Color SkyTop = new Color32(0x26, 0x31, 0x5A, 0xFF);
    static readonly Color SkyMid = new Color32(0xC8, 0x67, 0x7A, 0xFF);
    static readonly Color SkyBottom = new Color32(0xF6, 0xB4, 0x7A, 0xFF);
    static readonly Color NightTop = new Color32(0x0B, 0x10, 0x20, 0xFF);
    static readonly Color NightBottom = new Color32(0x1E, 0x2A, 0x4A, 0xFF);

    // Sira (Order in Layer): rehbere gore -100 ile -50 arasi
    const int OrderSkyDay = -100, OrderSkyNight = -99, OrderStars = -98, OrderSun = -95,
              OrderFarMountain = -90, OrderNearMountain = -85, OrderClouds = -70;
    const int OrderGround = 1; // Beyaz Ground'un (0) ustunde, karakterin (10) altinda

    // bg_ground.png'de cimenin dolu ust kenari (ustten oran)
    const float GroundGrassTopFromTop = 19f / 167f;

    class Layer
    {
        public Transform root;
        public float factor;
        public SpriteRenderer[] renderers;
        public float tileHeight; // Sadece donen (loop) katmanlarda kullanilir
    }

    Camera cam;
    float camStartY;
    float viewW, viewH;
    bool built;

    SpriteRenderer daySky, nightSky;
    Layer stars, sun, farMountains, nearMountains, clouds;

    // ---------- Otomatik kurulum (oyun calisirken) ----------
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RegisterSceneHook()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != GameSceneName) return;
        if (FindAnyObjectByType<SkyBackground>() != null) return; // Sahnede zaten varsa ikinciyi kurma
        new GameObject("Background").AddComponent<SkyBackground>();
    }

    // ---------- Kurulum ----------
    void Start()
    {
        Build();
    }

    void Build()
    {
        if (built) return;

        cam = Camera.main;
        if (cam == null)
        {
            if (Application.isPlaying) Debug.LogWarning("SkyBackground: Main Camera bulunamadi.");
            return;
        }

        UpdateViewSize();
        camStartY = cam.transform.position.y;

        daySky = CreateRenderer("SkyDay", transform, GradientSprite(SkyTop, SkyMid, 0.55f, SkyBottom), OrderSkyDay);
        nightSky = CreateRenderer("SkyNight", transform,
            GradientSprite(NightTop, Color.Lerp(NightTop, NightBottom, 0.5f), 0.5f, NightBottom), OrderSkyNight);

        stars = CreateLoopLayer("Stars", "bg_stars_loop", OrderStars, starParallax);
        clouds = CreateLoopLayer("Clouds", "bg_clouds_loop", OrderClouds, cloudParallax);

        // Gunes: daglarin biraz ustunde, sagda
        sun = CreateSingleLayer("Sun", "bg_sun", OrderSun, sunParallax, new Vector2(0.5f, 0.5f),
            viewW * 0.32f, new Vector2(viewW * 0.2f, -viewH * 0.08f));

        // Daglar: ekranin en altina oturur, yukari cikinca asagida kalir
        float bottom = -viewH * 0.5f - 0.2f;
        farMountains = CreateSingleLayer("MountainsFar", "bg_mountains_far", OrderFarMountain, farMountainParallax,
            new Vector2(0.5f, 0f), viewW * 1.15f, new Vector2(0f, bottom));
        nearMountains = CreateSingleLayer("MountainsNear", "bg_mountains_near", OrderNearMountain, nearMountainParallax,
            new Vector2(0.5f, 0f), viewW * 1.15f, new Vector2(0f, bottom));

        SetAlpha(farMountains, farMountainAlpha);
        SetAlpha(nearMountains, nearMountainAlpha);

        BuildGroundSkin();

        built = true;
        Refresh();
    }

    // ---------- Her kare ----------
    void LateUpdate()
    {
        if (!built) Build(); // Edit modunda kamera gec hazir olabilir
        Refresh();
    }

    void Refresh()
    {
        if (!built || cam == null) return;
        UpdateViewSize();
        Vector3 c = cam.transform.position;

        // Gokyuzu ekrani her zaman tam kaplar
        FitToScreen(daySky, c);
        FitToScreen(nightSky, c);

        // 0 = gun batimi, 1 = tam gece
        float night = Mathf.InverseLerp(nightStartHeight, nightEndHeight, c.y);
        if (nightSky != null) nightSky.color = new Color(1f, 1f, 1f, night);

        MoveLayer(stars, c);
        MoveLayer(sun, c);
        MoveLayer(farMountains, c);
        MoveLayer(nearMountains, c);
        MoveLayer(clouds, c);

        LoopTiles(stars, c);
        LoopTiles(clouds, c);

        SetAlpha(stars, night);
        SetAlpha(sun, sunAlpha * (1f - night));
        SetAlpha(clouds, Mathf.Lerp(1f, cloudNightAlpha, night));
    }

    void UpdateViewSize()
    {
        viewH = cam.orthographicSize * 2f;
        viewW = viewH * cam.aspect;
    }

    void MoveLayer(Layer layer, Vector3 c)
    {
        if (layer == null) return;
        float y = camStartY + (c.y - camStartY) * layer.factor;
        layer.root.position = new Vector3(c.x, y, BackgroundZ);
    }

    // Asagida kalan parcayi digerinin ustune tasir: sonsuz serit
    void LoopTiles(Layer layer, Vector3 c)
    {
        if (layer == null) return;
        float camBottom = c.y - viewH * 0.5f;
        foreach (SpriteRenderer sr in layer.renderers)
        {
            while (sr.transform.position.y + layer.tileHeight * 0.5f < camBottom)
            {
                sr.transform.localPosition += Vector3.up * (layer.tileHeight * 2f);
            }
        }
    }

    void FitToScreen(SpriteRenderer sr, Vector3 c)
    {
        if (sr == null) return;
        Vector2 size = sr.sprite.bounds.size;
        sr.transform.position = new Vector3(c.x, c.y, BackgroundZ);
        sr.transform.localScale = new Vector3(viewW * 1.02f / size.x, viewH * 1.02f / size.y, 1f);
    }

    static void SetAlpha(Layer layer, float a)
    {
        if (layer == null) return;
        foreach (SpriteRenderer sr in layer.renderers) sr.color = new Color(1f, 1f, 1f, a);
    }

    // Zemin: oyuncunun basladigi duz beyaz Ground'u platform tarzinda cimen + toprakla kaplar.
    // Ground objesine dokunulmaz (collider ayni kalir); bu sadece ustune cizilen bir gorsel.
    void BuildGroundSkin()
    {
        GameObject ground = GameObject.FindWithTag("Ground");
        if (ground == null) return;

        Bounds b;
        Renderer groundRenderer = ground.GetComponent<Renderer>();
        if (groundRenderer != null)
        {
            b = groundRenderer.bounds;
        }
        else
        {
            Collider2D groundCollider = ground.GetComponent<Collider2D>();
            if (groundCollider == null) return;
            b = groundCollider.bounds;
        }

        Sprite sp = LoadSprite("bg_ground", new Vector2(0.5f, 1f - GroundGrassTopFromTop));
        if (sp == null) return;

        SpriteRenderer sr = CreateRenderer("GroundSkin", transform, sp, OrderGround);
        float width = Mathf.Max(b.size.x, viewW) * 1.3f; // Ekrani tasacak kadar genis
        float s = width / sp.bounds.size.x;
        sr.transform.localScale = new Vector3(s, s, 1f);
        sr.transform.position = new Vector3(b.center.x, b.max.y, 0f); // Cimen ust kenari = zeminin ust kenari
    }

    // ---------- Yardimcilar ----------
    Transform NewChild(string name, Transform parent)
    {
        GameObject go = new GameObject(name);
        go.hideFlags = gameObject.hideFlags; // Onizlemede cocuklar da sahneye kaydedilmesin
        go.transform.SetParent(parent, false);
        return go.transform;
    }

    Layer CreateLoopLayer(string name, string file, int order, float factor)
    {
        Sprite sp = LoadSprite(file, new Vector2(0.5f, 0.5f));
        if (sp == null) return null;

        Transform root = NewChild(name, transform);

        // Her parca ekrani tamamen kaplasin (en az ekran yuksekligi kadar)
        float s = Mathf.Max(viewW / sp.bounds.size.x, viewH / sp.bounds.size.y);
        Layer layer = new Layer { root = root, factor = factor, renderers = new SpriteRenderer[2],
                                  tileHeight = sp.bounds.size.y * s };

        for (int i = 0; i < 2; i++)
        {
            SpriteRenderer sr = CreateRenderer(name + "_" + i, root, sp, order);
            sr.transform.localScale = new Vector3(s, s, 1f);
            sr.transform.localPosition = new Vector3(0f, i * layer.tileHeight, 0f);
            layer.renderers[i] = sr;
        }
        return layer;
    }

    Layer CreateSingleLayer(string name, string file, int order, float factor, Vector2 pivot, float width, Vector2 localPos)
    {
        Sprite sp = LoadSprite(file, pivot);
        if (sp == null) return null;

        Transform root = NewChild(name, transform);

        SpriteRenderer sr = CreateRenderer(name + "_Sprite", root, sp, order);
        float s = width / sp.bounds.size.x;
        sr.transform.localScale = new Vector3(s, s, 1f);
        sr.transform.localPosition = new Vector3(localPos.x, localPos.y, 0f);

        return new Layer { root = root, factor = factor, renderers = new[] { sr } };
    }

    SpriteRenderer CreateRenderer(string name, Transform parent, Sprite sprite, int order)
    {
        Transform t = NewChild(name, parent);
        SpriteRenderer sr = t.gameObject.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        return sr;
    }

    static Sprite LoadSprite(string file, Vector2 pivot)
    {
        Texture2D tex = Resources.Load<Texture2D>(file);
        if (tex == null)
        {
            Debug.LogWarning("SkyBackground: '" + file + "' bulunamadi. Assets/Sprites/Background/Resources icinde olmali.");
            return null;
        }
        tex.wrapMode = TextureWrapMode.Clamp;
        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, 100f);
        sprite.hideFlags = HideFlags.DontSave;
        return sprite;
    }

    // Kodla uretilen dikey gradient (banding olmasin diye PNG degil)
    static Sprite GradientSprite(Color top, Color mid, float midFromTop, Color bottom)
    {
        const int h = 256;
        Texture2D tex = new Texture2D(1, h, TextureFormat.RGBA32, false);
        tex.hideFlags = HideFlags.DontSave;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < h; y++)
        {
            float fromTop = 1f - y / (h - 1f); // 0 = ust, 1 = alt
            Color c = fromTop < midFromTop
                ? Color.Lerp(top, mid, fromTop / midFromTop)
                : Color.Lerp(mid, bottom, (fromTop - midFromTop) / (1f - midFromTop));
            tex.SetPixel(0, y, c);
        }
        tex.Apply();

        Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 1, h), new Vector2(0.5f, 0.5f), 1f);
        sprite.hideFlags = HideFlags.DontSave;
        return sprite;
    }
}
