using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class UnlockDoorTrigger : MonoBehaviour
{
    public GameObject doubleDoors;
    public GameObject lockedMessageUI;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
        if (inventory == null)
        {
            inventory = other.GetComponentInParent<PlayerInventory>();
        }

        if (inventory != null && inventory.hasKeycard)
        {
            if (doubleDoors != null)
            {
                doubleDoors.SetActive(false);
            }

            if (lockedMessageUI != null)
            {
                lockedMessageUI.SetActive(false);
            }


            Destroy(gameObject);

        }

        else if (lockedMessageUI != null)
        {
            lockedMessageUI.SetActive(true);
        }
        }

        private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && lockedMessageUI != null)
        {
            lockedMessageUI.SetActive(false);
        }
    } 
}



