using UnityEngine;

public class LapCheckpoint : MonoBehaviour
{
    // Store the ID of a checkpoint to be set in the Unity Editor.
    [SerializeField] private float checkpointID = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    // Return the ID. Run upon a player colliding with it.
    public float getCheckpointID() { 
        return checkpointID;
    }
}
