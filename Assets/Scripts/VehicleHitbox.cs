using UnityEngine;

public class VehicleHitbox : MonoBehaviour
{
    // This script will manage events that happen based on collisions or trigger enters with the vehicle.
    
    [SerializeField] private PlayerController playerController;
    // Reference Variables for collisions/triggers.
    private LapCheckpoint checkpoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        // If the trigger enter is with a checkpoint, check whether it is the next one, and increment it if so.
        checkpoint = other.GetComponent<LapCheckpoint>();
            if (checkpoint != null)
            {
                if (checkpoint.getCheckpointID() == playerController.GetNextCheckpoint())
                {
                    
                    playerController.IncrementNextCheckpoint();
                }
                else
                {
                    Debug.Log("Wrong Checkpoint");
                }
            }

        
    }
    // Collision.
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Collision with Obstacle");
            StartCoroutine(playerController.PlayerKnockback(0.4f));
            playerController.SetTargetMove(-playerController.GetTargetMove());
            
        }
    }
}
