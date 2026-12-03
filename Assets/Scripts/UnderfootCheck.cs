using UnityEngine;

public class UnderfootCheck : MonoBehaviour
{
    // Checks if a player is on the road or not, returning the results.
    protected bool isOnRoad = false;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Road"))
        {
            isOnRoad = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Road"))
        {
            isOnRoad = false;
        }
    }

    public bool CheckRoad()
    {
        return isOnRoad;
    }
}