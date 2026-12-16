using UnityEngine;

public class PlayerFeedback : MonoBehaviour
{
    [Header("Squash & Stretch Ayarları")]
    public float squashScaleY = 0.7f;
    public float returnSpeed = 12f;

    [Header("Rocket & Double Jump Renkleri")]
    public Color rocketColor = Color.red;
    public Color doubleJumpColor = Color.cyan;

    [Header("Ziplama Animasyonu")]
    public float stretchAmount = 0.12f;   // Yukselirken uzama, duserken hafif incelme
    public float stretchVelocity = 20f;   // Bu dikey hizda tam uzama
    public float tiltAngle = 10f;         // Saga/sola giderken egilme (derece)
    public float tiltVelocity = 5f;       // Bu yatay hizda tam egilme
    public float tiltSpeed = 10f;         // Egilmenin yumusakligi

    [Header("Rocket Izi")]
    public float trailInterval = 0.03f;   // Kac saniyede bir iz partikulu

    private Vector3 originalScale;
    private SpriteRenderer sr;
    private Color originalColor;
    private Rigidbody2D rb;

    private bool rocketTrail = false;
    private float trailTimer = 0f;

    void Awake()
    {
        originalScale = transform.localScale;
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        if (sr != null) originalColor = sr.color;
    }

    void Update()
    {
        // Hedef boyut: yukselirken dikey uzama, duserken hafif incelme (rocket'ta sabit)
        Vector3 target = originalScale;
        if (rb != null && !rocketTrail)
        {
            float s = Mathf.Clamp(rb.linearVelocity.y / stretchVelocity, -0.5f, 1f) * stretchAmount;
            target = new Vector3(originalScale.x * (1f - s * 0.6f), originalScale.y * (1f + s), originalScale.z);
        }

        // Her karede, şu anki boyuttan hedef boyuta doğru yumuşakça yaklaş
        transform.localScale = Vector3.Lerp(transform.localScale, target, returnSpeed * Time.deltaTime);

        // Rocket aktifken seftali/altin iz birak
        if (rocketTrail)
        {
            trailTimer -= Time.deltaTime;
            while (trailTimer <= 0f)
            {
                trailTimer += trailInterval;
                SpawnTrailParticle();
            }
        }
    }

    void FixedUpdate()
    {
        if (rb == null) return;

        // Saga/sola giderken o yone hafifce egil; rocket'ta dik dur
        float targetAngle = rocketTrail ? 0f : -Mathf.Clamp(rb.linearVelocity.x / tiltVelocity, -1f, 1f) * tiltAngle;
        rb.MoveRotation(Mathf.LerpAngle(rb.rotation, targetAngle, tiltSpeed * Time.fixedDeltaTime));
    }

    public void PlayBounce()
    {
        // Anlık olarak yassılt, Update() zaten onu normale geri toparlayacak
        transform.localScale = new Vector3(originalScale.x * 1.2f, originalScale.y * squashScaleY, originalScale.z);
    }

    public void PlayDoubleJump()
    {
        // Yatayda hafif sıkışma - dikeyde uzama (fırlama hissi)
        transform.localScale = new Vector3(originalScale.x * 0.8f, originalScale.y * 1.25f, originalScale.z);

        if (sr != null) StartCoroutine(FlashColor(doubleJumpColor));
    }

    public void PlayRocketStart()
    {
        if (sr != null) sr.color = rocketColor;
        transform.localScale = new Vector3(originalScale.x * 0.85f, originalScale.y * 1.3f, originalScale.z);

        // Atesleme: alttan seftali/altin patlama, sonra surekli iz
        GameFX.Burst(BottomPoint(), 12, 4f, 0.5f, 0.25f, GameFX.Peach, GameFX.Gold, GameFX.White);
        rocketTrail = true;
        trailTimer = 0f;
    }

    public void PlayRocketEnd()
    {
        if (sr != null) sr.color = originalColor;
        rocketTrail = false;
    }

    void SpawnTrailParticle()
    {
        Vector2 velocity = new Vector2(Random.Range(-0.6f, 0.6f), Random.Range(-3f, -1.5f));
        Color color = Random.value < 0.5f ? GameFX.Peach : GameFX.Gold;
        int order = (sr != null ? sr.sortingOrder : 10) - 1; // Karakterin arkasinda kalsin
        GameFX.Spawn(BottomPoint(), velocity, 0.4f, Random.Range(0.18f, 0.3f), color, 0f, order);
    }

    Vector3 BottomPoint()
    {
        float halfHeight = sr != null ? sr.bounds.extents.y : 0.5f;
        return transform.position + Vector3.down * halfHeight * 0.8f;
    }

    private System.Collections.IEnumerator FlashColor(Color flashColor)
    {
        if (sr == null) yield break;
        sr.color = flashColor;
        yield return new WaitForSeconds(0.15f);
        sr.color = originalColor;
    }
}
