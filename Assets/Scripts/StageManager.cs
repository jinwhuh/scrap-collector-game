using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

// Endless stages: each stage spawns fresh scrap at random spots and sets a deposit quota
// that grows every stage. Meet the quota before the stage timer runs out to advance.
public class StageManager : MonoBehaviour
{
    [Header("Quota and time")]
    [SerializeField] int firstQuota = 3;
    [SerializeField] int quotaGrowth = 2;          // extra scrap needed each stage
    [SerializeField] float stageTime = 90f;        // seconds; resets every stage
    [SerializeField] float stageTimeGrowth = 10f;  // extra seconds per stage so bigger quotas stay possible

    [Header("Scrap spawning")]
    [SerializeField] Scrap scrapPrefab;
    [SerializeField] int extraScrap = 4;           // spawned on top of the quota
    [SerializeField] float yardHalfSize = 27f;     // spawn inside the walls
    [SerializeField] float minStationDistance = 7f;
    [SerializeField] float minPlayerDistance = 4f;
    [SerializeField] float minScrapSpacing = 2.5f;

    [Header("References")]
    [SerializeField] PlayerInventory player;
    [SerializeField] Transform station;

    public int Stage { get; private set; }
    public int Quota { get; private set; }
    public int DepositedThisStage { get; private set; }
    public float TimeLeft { get; private set; }
    public int StagesCleared => Stage - 1;
    public bool IsGameOver { get; private set; }

    public event Action StageStarted;   // HUD shows a "Stage N" banner
    public event Action GameOver;

    readonly List<Scrap> spawned = new();

    void Start()
    {
        Time.timeScale = 1f;
        player.ScrapDeposited += OnScrapDeposited;
        StartStage(1);
    }

    void Update()
    {
        if (IsGameOver) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndGame();
        }
    }

    void OnScrapDeposited(int amount)
    {
        if (IsGameOver) return;
        DepositedThisStage += amount;
        if (DepositedThisStage >= Quota) StartStage(Stage + 1);
    }

    void StartStage(int stage)
    {
        Stage = stage;
        Quota = firstQuota + quotaGrowth * (stage - 1);
        DepositedThisStage = 0;
        TimeLeft = stageTime + stageTimeGrowth * (stage - 1);
        SpawnScrap(Quota + extraScrap);
        StageStarted?.Invoke();
    }

    void SpawnScrap(int count)
    {
        // Clear what's left from the last stage (including dropped pieces).
        foreach (var s in FindObjectsByType<Scrap>()) Destroy(s.gameObject);
        spawned.Clear();

        int attempts = 0;
        while (spawned.Count < count && attempts++ < count * 50)
        {
            Vector3 pos = new Vector3(Random.Range(-yardHalfSize, yardHalfSize), scrapPrefab.transform.position.y,
                                      Random.Range(-yardHalfSize, yardHalfSize));
            if (FlatDistance(pos, station.position) < minStationDistance) continue;
            if (FlatDistance(pos, player.transform.position) < minPlayerDistance) continue;
            if (spawned.Exists(s => FlatDistance(s.transform.position, pos) < minScrapSpacing)) continue;
            spawned.Add(Instantiate(scrapPrefab, pos, Quaternion.identity));
        }
    }

    static float FlatDistance(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

    // Also called when the player's health reaches 0 (Phase 3).
    public void EndGame()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        Time.timeScale = 0f;
        GameOver?.Invoke();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
