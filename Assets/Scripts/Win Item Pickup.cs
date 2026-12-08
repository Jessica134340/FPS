using UnityEngine;

public class WinItemPickup : MonoBehaviour
{
    public GameObject winScreenUI;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (winScreenUI != null)
        {
            winScreenUI.SetActive(true);
        }

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        FindFirstObjectByType<GameManager>().CompleteAccessFiles();
        Destroy(gameObject);
    }
}
