using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    // A controller is a child object to the vehicle, so the results of inputs will be applied to the parent to move the objects connected to the vehicle.

    // All Parameters to be customized are here.
    [SerializeField] protected float moveSpeed = 20f;
    [SerializeField] protected float rotateSpeed = 100f;

    [SerializeField] protected float acceleration = 2f;
    [SerializeField] protected float deceleration = 2f;

    [SerializeField] protected float forwardMax = 1.0f;
    // BackwardMax is now used for knockback.
    [SerializeField] protected float backwardMax = -2.0f;

    // Lap Progress. The TrackManager Script will store the total number of checkpoints for a track.
    [SerializeField] protected float nextCheckpoint = 0.0f;

    // Move holds the applied movement from inputs, which will ramp up and down as keys are held or not held.
    protected float move = 0f;
    protected float targetMove = 0f;
    protected float rotate = 0f;
    // Get parent's rigidbody.
    [SerializeField] protected Rigidbody rb;
    // Anglular Damping fixes an issue that stems from rotation and collisions.
    [SerializeField] protected float angularDamping = 5f;
    // Transform
    // Reference Variables for collisions/triggers.
    protected LapCheckpoint checkpoint;
    protected int lapCounter = 0;
    // TrackManager Reference.
    protected TrackManager trackManager;
    protected LapCheckpoint[] checkpoints;
    // Check if can accelerate.
    protected bool canAccelerate = true;
    // Road detection.
    [SerializeField] protected float offRoadMax = 0.7f;
    [SerializeField] protected GameObject underfootCheck;

    protected bool isOnRoad = false;
    protected UnderfootCheck underfoot;
    // Stats to make off-road speed change gradual.
    [SerializeField] protected float roadSpeedTransition = 2f;

    protected float currentSpeedMultiplier = 1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created. The virtual keyword allows the method to be overridden in a subclass.
    protected virtual void Start()
    {
        // The Rigidbody is on the vehicle parent.
        if (transform.parent != null)
        {
            rb = transform.parent.GetComponent<Rigidbody>();
        }

        if (rb == null)
        {
            Debug.LogError(
                "PlayerController needs a Rigidbody on its parent!"
            );
            enabled = false;
        }
        // Underfoot checks if the player is on the road.
        underfoot = underfootCheck.GetComponent<UnderfootCheck>();
        //
        trackManager = GameObject.Find("TrackManager").GetComponent<TrackManager>();
        checkpoints = FindObjectsByType<LapCheckpoint>(FindObjectsSortMode.None);
    }

    // Update handles Inputs using the new Input System.
    // These inputs are separated into other functions so the CPU can make use of calling them in Update without access to things such as pausing.
    protected virtual void Update()
    {
        // Human Player Input.
        PlayerInput();
        // Player 1 specific inputs.
        Player1Input();
        
    }
    // Input to be used by any player or CPU.
    protected void PlayerInput() {
        // Read input each rendered frame.
        targetMove = 0f;
        rotate = 0f;

        if (Keyboard.current == null)
            return;
        /*
        if (Keyboard.current.upArrowKey.isPressed)
            targetMove = forwardMax;
        else if (Keyboard.current.downArrowKey.isPressed)
            targetMove = backwardMax;
        */
        // Auto-Acceleration
        if (Keyboard.current.downArrowKey.isPressed)
        {
            if (canAccelerate) PlayerActionBrake();
        }
        else
        {
            if (canAccelerate) PlayerActionAccelerate();
        }
        if (Keyboard.current.leftArrowKey.isPressed)
            PlayerActionTurnLeft();

        if (Keyboard.current.rightArrowKey.isPressed)
            PlayerActionTurnRight();
    }
    // Functions for specific player actions. This is so that both the player and CPU can act on these.
    protected void PlayerActionBrake() {
        targetMove = 0;
    }
    protected void PlayerActionAccelerate() {
        targetMove = forwardMax;
    }
    protected void PlayerActionTurnLeft() {
        rotate = -1f;
    }
    protected void PlayerActionTurnRight() {
        rotate = 1f;
    }
    // Input reserved for Player 1 (The human player).
    protected void Player1Input() {
        // Pause with ESC.
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            // Flip between being paused or unpaused.
            if (Time.timeScale != 0)
            {
                GameManager.LoadPause();
            }
            else
            {
                GameManager.ResumeGame();
            }
    }
    // Fixed Update responds to the Input from Update.
    protected void FixedUpdate()
    {
        if (rb == null)
            return;
        // Check for road.
        isOnRoad = underfoot.CheckRoad();
        // Set Angular Velocity to zero. This prevents forced rotation on collisions.
        rb.angularVelocity = Vector3.zero;
        // Smoothly accelerate and decelerate.
        float speedChange =
            (targetMove == 0f) ? deceleration : acceleration;

        move = Mathf.MoveTowards(
            move,
            targetMove,
            speedChange * Time.fixedDeltaTime
        );

        // Preserve vertical velocity, such as gravity.
        Vector3 velocity = rb.linearVelocity;
        Vector3 forwardVelocity;
        // Determine maximum speed based on whether the player is off-road.
        // This float makes the shift between gradual.
        float targetSpeedMultiplier = isOnRoad ? forwardMax : offRoadMax;
        currentSpeedMultiplier = Mathf.MoveTowards(
            currentSpeedMultiplier,
            targetSpeedMultiplier,
            roadSpeedTransition * Time.fixedDeltaTime
        );
        float currentMaxSpeed = currentSpeedMultiplier;

        if (canAccelerate)
        {
            forwardVelocity =
                rb.transform.forward * move * moveSpeed * currentMaxSpeed;
        }
        else
        {
            forwardVelocity =
                -rb.transform.forward * move * moveSpeed * currentMaxSpeed;
        }
        rb.linearVelocity = new Vector3(
                forwardVelocity.x,
                velocity.y,
                forwardVelocity.z
            );

        // Rotate the Rigidbody through the physics system.
        Quaternion turn = Quaternion.Euler(
            0f,
            rotate * rotateSpeed * Time.fixedDeltaTime,
            0f
        );

        rb.MoveRotation(rb.rotation * turn);
    }
 
    // Lap System.

    // Getter for use in the VehicleHitbox Script.
    public float GetNextCheckpoint() { 
        return nextCheckpoint;
    }

    // Used to get the distance to the next checkpoint; this will only be used if the number laps and checkpoints are equal. The virtual keyword allows the method to be overriden in a subclass.
    public virtual float GetDistanceToNextCheckpoint()
    {
        if (transform.parent == null)
            return float.MaxValue;

        foreach (LapCheckpoint currentCheckpoint in checkpoints)
        {
            if (currentCheckpoint.getCheckpointID() == nextCheckpoint)
            {
                return Vector3.Distance(
                    transform.parent.position,
                    currentCheckpoint.transform.position
                );
            }
        }

        return float.MaxValue;
    }

    // Increments checkpoints in VehicleHitbox Script.
    public virtual void IncrementNextCheckpoint() {
        if (trackManager != null)
        {
            if (nextCheckpoint == trackManager.lastCheckpoint)
            {
                ResetNextCheckpoint();
            }
            else
            {
                nextCheckpoint++;
                Debug.Log("Lap Progress: " + nextCheckpoint + "/" + (trackManager.lastCheckpoint + 1.0f));
            }
        }
    }
    // Starts a new lap if the last checkpoint has been reached.
    public void ResetNextCheckpoint() { 
        nextCheckpoint = 0;
        Debug.Log("New Lap");
        lapCounter++;
        Debug.Log("Lap Counter: " + lapCounter);
    }
    // Return values for UI Display in the GameManager.
    public int GetLapCounter() { 
        return lapCounter;
    }
    public float GetSpeed()
    {
        if (rb == null)
            return 0f;

        return rb.linearVelocity.magnitude;
    }
    // TargetMove Getter & Setter.
    public void SetTargetMove(float newTargetMove) { 
        targetMove = newTargetMove;
    }
    public float GetTargetMove() { return targetMove; }
    public IEnumerator PlayerKnockback(float knockbackCooldown)
    {
        canAccelerate = false;
        yield return new WaitForSeconds(knockbackCooldown);
        canAccelerate = true;
    }
    
}
