using UnityEngine;

public class LapCheckpoint : MonoBehaviour
{
    [SerializeField] private float checkpointID = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    public float getCheckpointID() { 
        return checkpointID;
    }
}
