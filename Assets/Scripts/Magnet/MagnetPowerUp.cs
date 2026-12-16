using UnityEngine;

public class MagnetPowerUp : MonoBehaviour
{
    public float magnetDuration = 6f; // magnet kac saniye aktif kalsin

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (MagnetEffect.Instance != null)
            {
                MagnetEffect.Instance.ActivateMagnet(magnetDuration);
            }

            PlayerFeedback feedback = other.GetComponent<PlayerFeedback>();
            if (feedback != null)
            {
                feedback.PlayBounce();
            }

            // Aktiflesme efekti: oyuncunun etrafinda genisleyen altin halka
            GameFX.RingPulse(other.transform.position, GameFX.Gold, 4f, 0.5f);
            GameFX.Burst(other.transform.position, 8, 3f, 0.45f, 0.16f, GameFX.Gold, GameFX.White);

            // Renk paletten (eskiden magenta idi)
            FloatingText.Create("Magnet!", transform.position, GameFX.Gold);

            Destroy(gameObject);
        }
    }
}
