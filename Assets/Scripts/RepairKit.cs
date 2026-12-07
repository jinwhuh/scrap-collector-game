using UnityEngine;

// Restores 25% of max health on touch. Left in place if the player is already at full health.
[RequireComponent(typeof(Collider))]
public class RepairKit : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] float healFraction = 0.25f;
    [SerializeField] float spinSpeed = 90f;

    void Update() => transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);

    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out PlayerHealth health) && health.Heal(health.Max * healFraction))
            Destroy(gameObject);
    }
}
