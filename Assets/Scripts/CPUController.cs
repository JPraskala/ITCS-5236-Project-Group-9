using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using static UnityEditor.ShaderGraph.Internal.KeywordDependentCollection;

public class CPUController : PlayerController
{
    // Margin of error for turns. TODO: Do this after the basic CPU is complete.
    
    // Braking Parameters.
    [SerializeField] private float brakingAngle = 45f;
    [SerializeField] private float brakingDistance = 15f;
    [SerializeField] private float turnTolerance = 5f;
    private float distance = 0;
    // Position of next Checkpoint.
    private Vector3 nextCheckpointPosition;
    // Flags for inputs.
    private bool shouldBrake = false;
    private float turnAngle = 0;

    
    private LapCheckpoint nextLapCheckpoint;
    // Obstacle Avoidance Parameters.
    [SerializeField] private float obstacleDetectionDistance = 10f;
    [SerializeField] private float obstacleDetectionRadius = 2f;
    [SerializeField] private float obstacleAvoidanceAngle = 30f;

    private bool obstacleDetected = false;
    private float avoidanceDirection = 0f;
    // Turning conflict.
    private float avoidanceStrength;
    [SerializeField] private float obstacleSteeringStrength = 1.5f;
    [SerializeField] private float checkpointSteeringStrength = 1.0f;

    private float finalTurnAngle = 0f;
    // Start. Because the start method in PlayerController uses the virtual keyword, we can override the method here using the override keyword.
    protected override void Start() { 
        base.Start(); // Will call all the content of the start method in PlayerController

        nextCheckpointPosition = GetNextCheckpointPosition();
        
    }

    // Update is called once per frame
    protected override void Update()
    {
        CPUBrain();
        CPUInput();
    }
    // Actions that match what human players are capable of are taken in CPUInput.
    private void CPUInput() {
        // Read input each rendered frame.
        targetMove = 0f;
        rotate = 0f;
        // Auto-Accelerate or Brake depending on the check in CPUBrain.
        if (shouldBrake)
        {
            //Debug.Log("Braking");
            PlayerActionBrake();
        }
        else
            PlayerActionAccelerate();
        // Follow the combined steering angle.
        if (finalTurnAngle < -turnTolerance)
            PlayerActionTurnLeft();
        else if (finalTurnAngle > turnTolerance)
            PlayerActionTurnRight();
    }
    // The brain of the CPU. Decisions are made here.
    private void CPUBrain() {
        // Check for obstacles.
        DetectObstacles();
        // Set variables for angle and distance to checkpoint.
        turnAngle = GetCheckpointTurnAngle();
        finalTurnAngle = GetFinalTurnAngle();
        distance = GetDistanceToNextCheckpoint();
        // Determine whether the vehicle needs to brake.
        shouldBrake = distance <= brakingDistance &&
                      Mathf.Abs(turnAngle) >= brakingAngle;
    }
    // Get float for how much the CPU needs to turn to reach the checkpoint.
    private float GetCheckpointTurnAngle()
    {
        Vector3 directionToCheckpoint =
            nextCheckpointPosition - transform.parent.position;

        directionToCheckpoint.y = 0f;

        float angle = Vector3.SignedAngle(
            transform.parent.forward,
            directionToCheckpoint,
            Vector3.up
        );

        //Debug.Log("Turn angle: " + angle);

        return angle;
    }
    // Get Distance to Checkpoint. Used if the number of laps and the number of checkpoints are equal. By using override, we can modify the method even though it is in playerController.
    public override float GetDistanceToNextCheckpoint()
    {
        if (transform.parent == null)
            return float.MaxValue;

        return Vector3.Distance(
            transform.parent.position,
            nextCheckpointPosition
        );
    }
    // Get point of Next Checkpoint by reworking IncrementNextCheckpoint.
    public override void IncrementNextCheckpoint() { 
        base.IncrementNextCheckpoint();
        nextCheckpointPosition = GetNextCheckpointPosition();
    }
    private Vector3 GetNextCheckpointPosition() {
        // Find the checkpoint matching the nextCheckpoint ID.
        LapCheckpoint[] checkpoints = FindObjectsByType<LapCheckpoint>(FindObjectsSortMode.None);

        foreach (LapCheckpoint cp in checkpoints)
        {
            if (cp.getCheckpointID() == nextCheckpoint)
            {
                Debug.Log("Next Checkpoint Position: " + cp.gameObject.transform.position);
                return cp.gameObject.transform.position;
            }
        }

        Debug.LogError("Could not find checkpoint ID: " + nextCheckpoint);
    

        return Vector3.zero;
    }
    // Obstacle detection.
    private void DetectObstacles()
    {
        Vector3 origin = transform.parent.position;
        Vector3 direction = transform.parent.forward;

        RaycastHit hit;

        obstacleDetected = Physics.SphereCast(
            origin,
            obstacleDetectionRadius,
            direction,
            out hit,
            obstacleDetectionDistance
        );

        if (obstacleDetected && hit.collider.CompareTag("Obstacle"))
        {
            // Determine which direction to turn.
            Vector3 obstacleDirection =
                hit.collider.transform.position - origin;

            obstacleDirection.y = 0f;

            float obstacleAngle = Vector3.SignedAngle(
                direction,
                obstacleDirection,
                Vector3.up
            );

            // Turn away from the obstacle.
            avoidanceDirection = obstacleAngle > 0 ? -1f : 1f;
            avoidanceStrength = Mathf.Clamp01(1f - (hit.distance / obstacleDetectionDistance));
        }
        else
        {
            obstacleDetected = false;
            avoidanceDirection = 0f;
        }
    }
    private float GetFinalTurnAngle()
    {
        // Normal checkpoint navigation.
        float checkpointAngle = GetCheckpointTurnAngle();

        // No obstacle: follow the checkpoint.
        if (!obstacleDetected)
            return checkpointAngle;

        // Calculate the influence of obstacle avoidance.
        float avoidanceAngle =
    avoidanceDirection *
    obstacleAvoidanceAngle *
    avoidanceStrength;

        // Combine both steering directions.
        float combinedAngle =
            (checkpointAngle * checkpointSteeringStrength) +
            (avoidanceAngle * obstacleSteeringStrength);

        return combinedAngle;
    }
}
