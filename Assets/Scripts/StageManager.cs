using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

// Endless stages: each stage builds a fresh random layout (barriers, scrap, drones, repair kits)
// and sets a deposit quota that grows every stage. Meet the quota before the stage timer runs
// out to advance. The run ends when time runs out or health reaches 0.
public class StageManager : MonoBehaviour
{
    [Header("Quota and time")]
    [SerializeField] int firstQuota = 3;
    [SerializeField] int quotaGrowth = 2;          // extra scrap needed each stage
    [SerializeField] float stageTime = 90f;        // seconds; resets every stage
    [SerializeField] float stageTimeGrowth = 10f;  // extra seconds per stage so bigger quotas stay possible

    [Header("Per-stage counts")]
    [SerializeField] int extraScrap = 4;           // spawned on top of the quota
    [SerializeField] int barrierCount = 8;
    [SerializeField] int repairKitCount = 2;
    [SerializeField] int maxPatrolDrones = 6;
    [SerializeField] int maxRangedDrones = 4;

    [Header("Prefabs")]
    [SerializeField] Scrap scrapPrefab;
    [SerializeField] GameObject[] obstaclePrefabs; // junkyard props, each with a BoxCollider fitted to it
    [SerializeField] RepairKit repairKitPrefab;
    [SerializeField] Drone patrolDronePrefab;
    [SerializeField] RangedDrone rangedDronePrefab;

    [Header("Layout")]
    [SerializeField] float yardHalfSize = 27f;     // spawn inside the walls
    [SerializeField] float minStationDistance = 7f;
    [SerializeField] float minPlayerDistance = 4f;
    [SerializeField] float minDroneSpawnDistance = 15f; // drones start well away from the player
    [SerializeField] float stationWallInset = 5f;  // station centre's distance from the wall's inner face
    [SerializeField] float stationEndMargin = 8f;  // keep the station away from the corners
    [SerializeField] float playerStartOffset = 5f; // player starts this far from the station, toward the middle

    [Header("Scrap spread")]
    [SerializeField] float scrapFarDistance = 45f; // at or beyond this distance from the station, scrap always spawns
    [SerializeField, Range(0f, 1f)] float nearScrapChance = 0.15f; // spawn chance for a spot right next to the station

    [Header("References")]
    [SerializeField] PlayerInventory player;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] Transform station;
    [SerializeField] Transform barrierParent;      // child of the NavMeshSurface
    [SerializeField] NavMeshSurface navSurface;
    [SerializeField] OverheadCamera cameraRig;

    public int Stage { get; private set; }
    public int Quota { get; private set; }
    public int DepositedThisStage { get; private set; }
    public float TimeLeft { get; private set; }
    public int StagesCleared => Stage - 1;
    public bool IsGameOver { get; private set; }
    public string GameOverReason { get; private set; }
    public bool IsRunning { get; private set; }   // false while the start screen is up

    public event Action StageStarted;   // HUD shows a "Stage N" banner
    public event Action RunStarted;     // start screen dismissed
    public event Action GameOver;

    // Restart skips the start screen; only the first load shows it.
    static bool skipStartScreen;

    // This project keeps static fields between Play sessions in the Editor (domain reload is off),
    // so reset the flag each time Play starts.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => skipStartScreen = false;

    // Occupied spots this stage (position, radius) so things don't spawn on top of each other.
    readonly List<(Vector3 pos, float radius)> occupied = new();
    readonly List<GameObject> stageObjects = new();

    static readonly string[] WallNames = { "north", "south", "east", "west" };
    int stationWall = -1;
    public string StationWallName => stationWall >= 0 ? WallNames[stationWall] : "";

    // Awake, so the camera's Start already sees the player at the new spot.
    void Awake()
    {
        MoveStation();
        PlacePlayerBesideStation();
    }

    // Puts the station against a random wall, never the one it was just on.
    void MoveStation()
    {
        int wall;
        do wall = Random.Range(0, 4); while (wall == stationWall);
        stationWall = wall;

        float wallInner = yardHalfSize + 2.5f;           // walls sit at ±30 and are 1 thick
        float along = Random.Range(-(wallInner - stationEndMargin), wallInner - stationEndMargin);
        float across = wallInner - stationWallInset;
        Vector3 pos = wall switch
        {
            0 => new Vector3(along, 0f, across),    // north
            1 => new Vector3(along, 0f, -across),   // south
            2 => new Vector3(across, 0f, along),    // east
            _ => new Vector3(-across, 0f, along),   // west
        };
        station.position = new Vector3(pos.x, station.position.y, pos.z);
        Physics.SyncTransforms();
    }

    void PlacePlayerBesideStation()
    {
        Vector3 toCentre = new Vector3(-station.position.x, 0f, -station.position.z).normalized;
        Vector3 start = station.position + toCentre * playerStartOffset;
        var cc = player.GetComponent<CharacterController>();
        cc.enabled = false; // a CharacterController must be off to be moved directly
        player.transform.SetPositionAndRotation(new Vector3(start.x, player.transform.position.y, start.z),
                                                Quaternion.LookRotation(toCentre));
        cc.enabled = true;
        Physics.SyncTransforms();
    }

    void Start()
    {
        player.ScrapDeposited += OnScrapDeposited;
        playerHealth.Died += () => EndGame("Destroyed by drones!");
        StartStage(1);

        if (skipStartScreen)
        {
            skipStartScreen = false;
            BeginRun();
        }
        else
        {
            Time.timeScale = 0f; // frozen behind the start screen
        }
    }

    public void BeginRun()
    {
        if (IsRunning || IsGameOver) return;
        IsRunning = true;
        Time.timeScale = 1f;
        RunStarted?.Invoke();
    }

    void Update()
    {
        if (!IsRunning || IsGameOver) return;
        TimeLeft -= Time.deltaTime;
        if (TimeLeft <= 0f)
        {
            TimeLeft = 0f;
            EndGame("Time's up!");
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
        if (stage > 1) // stage 1's spots were picked in Awake
        {
            MoveStation();
            PlacePlayerBesideStation();
            cameraRig.SnapToTarget(); // jump with the player instead of sliding across the yard
        }
        BuildLayout();
        StageStarted?.Invoke();
    }

    void BuildLayout()
    {
        // Clear the previous stage, including scrap the player dropped and shots in flight.
        // Deactivate first: Destroy is deferred, and old barriers must not end up in the new NavMesh.
        foreach (var go in stageObjects) if (go) { go.SetActive(false); Destroy(go); }
        stageObjects.Clear();
        foreach (var s in FindObjectsByType<Scrap>()) Destroy(s.gameObject);
        foreach (var p in FindObjectsByType<Projectile>()) Destroy(p.gameObject);
        occupied.Clear();

        // Barriers first, then rebuild the NavMesh so drones path around them.
        for (int i = 0; i < barrierCount; i++)
        {
            var prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 size = prefab.GetComponent<BoxCollider>().size;
            float radius = Mathf.Max(size.x, size.z) / 2f + 1.5f; // leave a gap the player can walk through
            if (!TryFindSpot(radius, minPlayerDistance + radius, out Vector3 pos)) continue;
            pos.y = 0f;
            var b = Instantiate(prefab, pos, Quaternion.Euler(0f, Random.Range(0, 4) * 90f, 0f), barrierParent);
            Track(b, pos, radius);
        }
        Physics.SyncTransforms();
        navSurface.BuildNavMesh();

        Spawn(scrapPrefab.gameObject, Quota + extraScrap, 1.2f, minPlayerDistance, preferFar: true);
        Spawn(repairKitPrefab.gameObject, repairKitCount, 1.2f, minPlayerDistance);

        int patrol = Mathf.Min(maxPatrolDrones, 1 + Stage / 2);   // 1, 2, 2, 3, 3, ...
        int ranged = Mathf.Min(maxRangedDrones, Stage / 2);       // 0, 1, 1, 2, 2, ...
        foreach (var d in Spawn(patrolDronePrefab.gameObject, patrol, 1.5f, minDroneSpawnDistance))
            d.GetComponent<Drone>().Init(playerHealth, yardHalfSize);
        foreach (var d in Spawn(rangedDronePrefab.gameObject, ranged, 1.5f, minDroneSpawnDistance))
            d.GetComponent<Drone>().Init(playerHealth, yardHalfSize);
    }

    List<GameObject> Spawn(GameObject prefab, int count, float radius, float minPlayerDist, bool preferFar = false)
    {
        var result = new List<GameObject>();
        for (int i = 0; i < count; i++)
        {
            if (!TryFindSpot(radius, minPlayerDist, out Vector3 pos, preferFar)) break;
            pos.y = prefab.transform.position.y;
            var go = Instantiate(prefab, pos, Quaternion.identity);
            Track(go, pos, radius);
            result.Add(go);
        }
        return result;
    }

    void Track(GameObject go, Vector3 pos, float radius)
    {
        stageObjects.Add(go);
        occupied.Add((pos, radius));
    }

    // preferFar: spots near the station are often rejected, so more scrap lands far away.
    bool TryFindSpot(float radius, float minPlayerDist, out Vector3 pos, bool preferFar = false)
    {
        float limit = yardHalfSize - radius * 0.5f;
        for (int attempt = 0; attempt < 200; attempt++)
        {
            pos = new Vector3(Random.Range(-limit, limit), 0f, Random.Range(-limit, limit));
            float stationDist = FlatDistance(pos, station.position);
            if (stationDist < minStationDistance + radius) continue;
            if (preferFar && Random.value > Mathf.Lerp(nearScrapChance, 1f, stationDist / scrapFarDistance)) continue;
            if (FlatDistance(pos, player.transform.position) < minPlayerDist) continue;
            bool clear = true;
            foreach (var (p, r) in occupied)
                if (FlatDistance(pos, p) < r + radius) { clear = false; break; }
            if (clear) return true;
        }
        pos = default;
        return false;
    }

    static float FlatDistance(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

    public void EndGame(string reason)
    {
        if (IsGameOver) return;
        IsGameOver = true;
        GameOverReason = reason;
        Time.timeScale = 0f;
        GameOver?.Invoke();
    }

    public void Restart()
    {
        skipStartScreen = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
