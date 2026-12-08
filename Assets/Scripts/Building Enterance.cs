using UnityEngine;

public class BuildingEnterance : MonoBehaviour
{
    private bool triggered = false;

    void OnTriggerEnter(Collider other)
    {
        if(!triggered && other.CompareTag("Player"))
        {
            triggered = true;
            FindFirstObjectByType<GameManager>().CompleteEnterBuilding();
        }
    }
}
