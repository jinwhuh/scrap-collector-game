using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// On-screen UI: start screen, info panel (stage, health, time, quota, carried),
// stage banner and game-over screen.
public class Hud : MonoBehaviour
{
    [SerializeField] StageManager stages;
    [SerializeField] PlayerInventory player;
    [SerializeField] PlayerHealth health;

    [Header("Info panel")]
    [SerializeField] TMP_Text stageValue;
    [SerializeField] RectTransform healthFill;   // width follows health
    [SerializeField] TMP_Text healthValue;
    [SerializeField] TMP_Text timeValue;
    [SerializeField] TMP_Text quotaValue;
    [SerializeField] TMP_Text carriedValue;

    [Header("Screens")]
    [SerializeField] TMP_Text bannerText;
    [SerializeField] GameObject startPanel;
    [SerializeField] Button startButton;
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] TMP_Text gameOverTitle;
    [SerializeField] TMP_Text gameOverStats;
    [SerializeField] Button restartButton;

    [SerializeField] float bannerSeconds = 3.5f;
    [SerializeField] float lowTimeWarning = 10f;
    [SerializeField] Color normalValue = Color.white;
    [SerializeField] Color warningValue = new(1f, 0.4f, 0.35f);

    float bannerHideAt;

    void Awake()
    {
        stages.StageStarted += ShowStageBanner;
        stages.RunStarted += OnRunStarted;
        stages.GameOver += ShowGameOver;
        startButton.onClick.AddListener(stages.BeginRun);
        restartButton.onClick.AddListener(stages.Restart);
        gameOverPanel.SetActive(false);
        bannerText.enabled = false;
        startPanel.SetActive(true); // hidden again at once if a restart skips it
    }

    void Update()
    {
        // Enter works as well as clicking the buttons.
        var kb = Keyboard.current;
        bool enter = kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame);
        if (enter && startPanel.activeSelf) stages.BeginRun();
        else if (enter && gameOverPanel.activeSelf) stages.Restart();

        stageValue.text = stages.Stage.ToString();

        float hp = health.Current / health.Max;
        healthFill.anchorMax = new Vector2(hp, 1f);
        healthValue.text = Mathf.CeilToInt(health.Current).ToString();

        float t = Mathf.Max(0f, stages.TimeLeft);
        timeValue.text = $"{Mathf.FloorToInt(t / 60f)}:{Mathf.FloorToInt(t % 60f):00}";
        timeValue.color = t <= lowTimeWarning ? warningValue : normalValue;

        quotaValue.text = $"{stages.DepositedThisStage} / {stages.Quota}";
        carriedValue.text = $"{player.Carried} / {player.MaxCarry}";
        carriedValue.color = player.Carried >= player.MaxCarry ? warningValue : normalValue;

        if (bannerText.enabled && Time.unscaledTime >= bannerHideAt) bannerText.enabled = false;
    }

    void OnRunStarted()
    {
        startPanel.SetActive(false);
        ShowStageBanner();
    }

    void ShowStageBanner()
    {
        if (!stages.IsRunning) return; // stage 1's banner waits for the start screen
        bannerText.text = stages.Stage == 1
            ? $"<size=60%>STAGE 1</size>\nDeposit {stages.Quota} scrap"
            : $"<size=60%>QUOTA MET</size>\nStage {stages.Stage}: deposit {stages.Quota} scrap\n" +
              $"<size=55%><color=#40CC59>Station moved to the {stages.StationWallName} wall</color></size>";
        bannerText.enabled = true;
        bannerHideAt = Time.unscaledTime + bannerSeconds;
    }

    void ShowGameOver()
    {
        bannerText.enabled = false;
        gameOverTitle.text = stages.GameOverReason;
        gameOverStats.text = $"Stages cleared   <b>{stages.StagesCleared}</b>\nScrap deposited   <b>{player.Deposited}</b>";
        gameOverPanel.SetActive(true);
    }
}
