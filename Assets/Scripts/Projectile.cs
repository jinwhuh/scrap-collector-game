using UnityEngine;

// Fired by ranged drones. Flies straight; damages the player, or breaks on walls, barriers and the ground.
[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 12f;
    [SerializeField] float damage = 15f;
    [SerializeField] float lifetime = 4f;

    void Start() => Destroy(gameObject, lifetime);

    void Update() => transform.position += transform.forward * (speed * Time.deltaTime);

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth health))
        {
            health.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (!other.isTrigger)
        {
            Destroy(gameObject);
        }
    }
}
