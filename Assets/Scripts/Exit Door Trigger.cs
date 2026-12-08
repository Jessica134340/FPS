using UnityEngine;

public class ExitDoorTrigger : MonoBehaviour
{
    public GameObject winScreenUI;
    public GameObject lockedMessageUI;

    public void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();
        if (inventory == null)
        {
            inventory = other.GetComponentInParent<PlayerInventory>();
        }
        
        if (inventory != null && inventory.hasKeycard)
        {
            if (winScreenUI != null) winScreenUI.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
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
