using UnityEngine;
using TMPro;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    [Header("Yazilar")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI coinsThisRunText;
    public TextMeshProUGUI totalCoinsText;

    [Header("Yeni tasarim")]
    public GameObject newBestBadge;    // "NEW BEST!" etiketi
    public GameObject hud;             // oyun ici arayuz (skor, coin, pause, oklar)
    public CanvasGroup buttonsGroup;   // PLAY AGAIN + MAIN MENU

    [Header("Animasyon")]
    public float countDuration = 0.8f; // skorun 0'dan sayma suresi
    public float buttonsFade = 0.3f;   // butonlarin belirme suresi

    void OnEnable()
    {
        if (hud != null) hud.SetActive(false);
        if (ScoreManager.Instance == null) return;

        // Rekoru, hesaplama onu guncellemeden ONCE okuyoruz
        int previousBest = PlayerPrefs.GetInt("HighScore", 0);

        int finalScore, highScore, coinsThisRun, totalCoinsAllTime;
        ScoreManager.Instance.CalculateFinalScore(out finalScore, out highScore, out coinsThisRun, out totalCoinsAllTime);

        bool isNewBest = finalScore > previousBest && finalScore > 0;

        if (highScoreText != null) highScoreText.text = "BEST  " + highScore;
        if (coinsThisRunText != null) coinsThisRunText.text = "+" + coinsThisRun;
        if (totalCoinsText != null) totalCoinsText.text = "TOTAL " + totalCoinsAllTime;
        if (finalScoreText != null) finalScoreText.text = "0";

        if (newBestBadge != null) newBestBadge.SetActive(false);
        if (buttonsGroup != null)
        {
            buttonsGroup.alpha = 0f;
            buttonsGroup.interactable = false;
            buttonsGroup.blocksRaycasts = false;
        }

        StartCoroutine(Reveal(finalScore, isNewBest));
    }

    IEnumerator Reveal(int finalScore, bool isNewBest)
    {
        // 1) Skor 0'dan finalScore'a sayar
        float t = 0f;
        while (t < countDuration)
        {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t / countDuration);
            float eased = 1f - Mathf.Pow(1f - p, 3f);
            if (finalScoreText != null)
                finalScoreText.text = Mathf.RoundToInt(finalScore * eased).ToString();
            yield return null;
        }
        if (finalScoreText != null) finalScoreText.text = finalScore.ToString();

        // 2) Rekor kirildiysa etiket belirir
        if (isNewBest && newBestBadge != null) newBestBadge.SetActive(true);

        // 3) Butonlar yavasca belirir
        if (buttonsGroup != null)
        {
            t = 0f;
            while (t < buttonsFade)
            {
                t += Time.unscaledDeltaTime;
                buttonsGroup.alpha = Mathf.Clamp01(t / buttonsFade);
                yield return null;
            }
            buttonsGroup.alpha = 1f;
            buttonsGroup.interactable = true;
            buttonsGroup.blocksRaycasts = true;
        }
    }
}