using UnityEngine;
using UnityEngine.AI;

// Patrol drone: wanders the yard on the NavMesh, chases the player inside its detection
// radius, and damages the player on contact. Glows red while chasing.
[RequireComponent(typeof(NavMeshAgent))]
public class Drone : MonoBehaviour
{
    [SerializeField] protected float patrolSpeed = 3f;
    [SerializeField] protected float chaseSpeed = 4.5f;   // player is 7, or 3.5 with 5 scrap
    [SerializeField] protected float detectionRadius = 10f;
    [SerializeField] protected float loseInterestRadius = 12f;
    [SerializeField] float contactRange = 1.3f;
    [SerializeField] float contactDamage = 20f;
    [SerializeField] Light alertLight;                 // red glow, off until the drone spots the player
    [SerializeField] float alertIntensity = 6f;
    [SerializeField] float glowFadeSpeed = 4f;

    protected NavMeshAgent agent;
    protected Transform player;
    protected PlayerHealth playerHealth;
    protected bool alerted;
    float yardHalfSize = 27f;
    float glow; // 0 = idle, 1 = fully alerted

    public void Init(PlayerHealth target, float yardHalf)
    {
        playerHealth = target;
        player = target.transform;
        yardHalfSize = yardHalf;
    }

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (alertLight) alertLight.enabled = false;
    }

    void Update()
    {
        UpdateGlow();
        if (player == null || playerHealth.IsDead) return;

        float dist = FlatDistance(transform.position, player.position);
        bool wasAlerted = alerted;
        alerted = alerted ? dist <= loseInterestRadius : dist <= detectionRadius;
        if (alerted != wasAlerted && !alerted) agent.ResetPath();

        if (alerted) Engage(dist);
        else Patrol();

        if (dist <= contactRange) playerHealth.TakeDamage(contactDamage);
    }

    // Patrol and ranged drones differ only in what they do once they've spotted the player.
    protected virtual void Engage(float distance)
    {
        agent.speed = chaseSpeed;
        agent.SetDestination(player.position);
    }

    void Patrol()
    {
        agent.speed = patrolSpeed;
        if (agent.pathPending || (agent.hasPath && agent.remainingDistance > 0.5f)) return;
        Vector3 random = new(Random.Range(-yardHalfSize, yardHalfSize), 0f, Random.Range(-yardHalfSize, yardHalfSize));
        // Small search radius so the point snaps to the ground, never onto a barrier's top.
        if (NavMesh.SamplePosition(random, out NavMeshHit hit, 1f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    // Fades the red light in while chasing (with a slow pulse) and out again afterwards.
    void UpdateGlow()
    {
        if (!alertLight) return;
        glow = Mathf.MoveTowards(glow, alerted ? 1f : 0f, glowFadeSpeed * Time.deltaTime);
        alertLight.enabled = glow > 0f;
        float pulse = 0.8f + 0.2f * Mathf.Sin(Time.time * 8f);
        alertLight.intensity = alertIntensity * glow * pulse;
    }

    protected static float FlatDistance(Vector3 a, Vector3 b) =>
        Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
