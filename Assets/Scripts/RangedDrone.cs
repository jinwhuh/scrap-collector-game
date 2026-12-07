using UnityEngine;

// Slower drone that keeps its distance and shoots projectiles when it has a clear line of sight.
// Barriers block both its shots and its view of the player.
public class RangedDrone : Drone
{
    [SerializeField] Projectile projectilePrefab;
    [SerializeField] Transform muzzle;
    [SerializeField] float preferredDistance = 7f;
    [SerializeField] float fireInterval = 1.8f;
    [SerializeField] float turnSpeed = 360f;

    float nextFireTime;

    protected override void Engage(float distance)
    {
        agent.speed = chaseSpeed;
        if (distance > preferredDistance) agent.SetDestination(player.position);
        else agent.ResetPath();

        // Face the player.
        Vector3 to = player.position - transform.position;
        to.y = 0f;
        if (to.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(to), turnSpeed * Time.deltaTime);

        if (Time.time >= nextFireTime && HasLineOfSight())
        {
            nextFireTime = Time.time + fireInterval;
            Vector3 aim = player.position - muzzle.position;
            Instantiate(projectilePrefab, muzzle.position, Quaternion.LookRotation(aim));
        }
    }

    bool HasLineOfSight()
    {
        Vector3 from = muzzle.position;
        Vector3 to = player.position - from;
        // Ignore triggers (scrap, station, kits); the first solid thing hit must be the player.
        return Physics.Raycast(from, to.normalized, out RaycastHit hit, to.magnitude + 1f, ~0, QueryTriggerInteraction.Ignore)
               && hit.transform == player;
    }
}
