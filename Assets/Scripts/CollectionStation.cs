using UnityEngine;

// Standing in the station's area deposits all carried scrap (which also restores speed).
[RequireComponent(typeof(Collider))]
public class CollectionStation : MonoBehaviour
{
    void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out PlayerInventory inventory))
            inventory.DepositAll();
    }
}
