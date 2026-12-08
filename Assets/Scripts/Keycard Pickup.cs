using UnityEngine;

public class KeycardPickup : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
        if (inventory == null)
        {
            inventory = other.GetComponentInParent<PlayerInventory>();
        }

        if(inventory != null)
        {
            inventory.hasKeycard = true;
            Debug.Log("Keycard collected");
            FindFirstObjectByType<GameManager>().CompleteFindKeycard();
            Destroy(gameObject);
        }
    }
}
