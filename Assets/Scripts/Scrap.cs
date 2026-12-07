using UnityEngine;

// A scrap piece. Touching it picks it up if the player has room.
[RequireComponent(typeof(Collider))]
public class Scrap : MonoBehaviour
{
    [SerializeField] float spinSpeed = 60f;

    float pickupBlockedUntil;

    public void BlockPickupFor(float seconds) => pickupBlockedUntil = Time.time + seconds;

    void Update()
    {
        transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
    }

    // OnTriggerStay so a piece blocked after a drop is picked up once the delay ends
    // and the player is still standing on it.
    void OnTriggerStay(Collider other)
    {
        if (Time.time < pickupBlockedUntil) return;
        int kind = TryGetComponent(out RandomVariant v) ? v.Index : 0;
        if (other.TryGetComponent(out PlayerInventory inventory) && inventory.TryPickUp(kind))
            Destroy(gameObject);
    }
}
