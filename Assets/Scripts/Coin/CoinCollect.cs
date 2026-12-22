using UnityEngine;

public class CoinCollect : MonoBehaviour
{
    public int comboBonusEvery = 5; // Her kac combo'da bir +1 bonus coin verilsin

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        int coinsToAdd = 1; // Normalde her coin 1 sayilir

        if (ComboManager.Instance != null)
        {
            ComboManager.Instance.AddCombo();
            int comboCount = ComboManager.Instance.GetComboCount();

            // 5, 10, 15... combo'da +1 bonus
            if (comboBonusEvery > 0 && comboCount % comboBonusEvery == 0)
            {
                coinsToAdd += 1;
            }
        }

        for (int i = 0; i < coinsToAdd; i++)
        {
            if (CoinManager.Instance != null) CoinManager.Instance.AddCoin();
            if (ScoreManager.Instance != null) ScoreManager.Instance.AddCoin();
        }

        // Toplama efekti: altin + beyaz kucuk parilti
        GameFX.Burst(transform.position, 8, 3f, 0.45f, 0.16f, GameFX.Gold, GameFX.White);

        Destroy(gameObject);
    }
}
