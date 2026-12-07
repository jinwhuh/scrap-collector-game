using UnityEngine;
using UnityEngine.UI;

// On-screen info: stage, time left, deposited / quota, carried, a stage banner and the game-over panel.
public class Hud : MonoBehaviour
{
    [SerializeField] StageManager stages;
    [SerializeField] PlayerInventory player;

    [SerializeField] Text stageText;
    [SerializeField] Text timeText;
    [SerializeField] Text depositedText;
    [SerializeField] Text carriedText;
    [SerializeField] Text bannerText;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] Text gameOverText;
    [SerializeField] Button restartButton;

    [SerializeField] float bannerSeconds = 2.5f;
    [SerializeField] float lowTimeWarning = 10f;

    float bannerHideAt;

    void Awake()
    {
        stages.StageStarted += ShowStageBanner;
        stages.GameOver += ShowGameOver;
        restartButton.onClick.AddListener(stages.Restart);
        gameOverPanel.SetActive(false);
    }

    void Update()
    {
        stageText.text = $"Stage {stages.Stage}";

        float t = Mathf.Max(0f, stages.TimeLeft);
        timeText.text = $"Time {Mathf.FloorToInt(t / 60f)}:{Mathf.FloorToInt(t % 60f):00}";
        timeText.color = t <= lowTimeWarning ? new Color(1f, 0.35f, 0.3f) : Color.white;

        depositedText.text = $"Deposited {stages.DepositedThisStage} / {stages.Quota}";
        carriedText.text = $"Carried {player.Carried} / {player.MaxCarry}";

        if (bannerText.enabled && Time.unscaledTime >= bannerHideAt) bannerText.enabled = false;
    }

    void ShowStageBanner()
    {
        bannerText.text = stages.Stage == 1
            ? $"Stage 1\nDeposit {stages.Quota} scrap"
            : $"Quota met!\nStage {stages.Stage}: deposit {stages.Quota} scrap";
        bannerText.enabled = true;
        bannerHideAt = Time.unscaledTime + bannerSeconds;
    }

    void ShowGameOver()
    {
        bannerText.enabled = false;
        gameOverText.text = $"Time's up!\n\nStages cleared: {stages.StagesCleared}\nTotal scrap deposited: {player.Deposited}";
        gameOverPanel.SetActive(true);
    }
}
