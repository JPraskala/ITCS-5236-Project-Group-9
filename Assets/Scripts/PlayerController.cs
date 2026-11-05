using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    // A controller is a child object to the vehicle, so the results of inputs will be applied to the parent to move the objects connected to the vehicle.

    // All Parameters to be customized are here.
    [SerializeField] private float moveSpeed = 20f;
    [SerializeField] private float rotateSpeed = 100f;

    [SerializeField] private float acceleration = 2f;
    [SerializeField] private float deceleration = 2f;

    [SerializeField] private float forwardMax = 1.0f;
    [SerializeField] private float backwardMax = -0.4f;

    // Lap Progress. The TrackManager Script will store the total number of checkpoints for a track.
    [SerializeField] private float nextCheckpoint = 0.0f;
    
    // Move holds the applied movement from inputs, which will ramp up and down as keys are held or not held.
    private float move = 0f;
    private float targetMove = 0f;
    private float rotate = 0f;
    // Get parent's rigidbody.
    [SerializeField] private Rigidbody rb;
    // Anglular Damping fixes an issue that stems from rotation and collisions.
    [SerializeField] private float angularDamping = 5f;
    // Transform
    // Reference Variables for collisions/triggers.
    private LapCheckpoint checkpoint;
    private int lapCounter = 0;
    // TrackManager Reference.
    private TrackManager trackManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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
        //
        trackManager = GameObject.Find("TrackManager").GetComponent<TrackManager>();
    }

    // Update handles Inputs using the new Input System.
    // These inputs are separated into other functions so the CPU can make use of calling them in Update without access to things such as pausing.
    private void Update()
    {
        // Player Input.
        PlayerInput();
        // Player 1 specific inputs.
        Player1Input();
        
    }
    // Input to be used by any player or CPU.
    private void PlayerInput() {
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
            PlayerActionBrake();
        else
            PlayerActionAccelerate();

        if (Keyboard.current.leftArrowKey.isPressed)
            PlayerActionTurnLeft();

        if (Keyboard.current.rightArrowKey.isPressed)
            PlayerActionTurnRight();
    }
    // Functions for specific player actions. This is so that both the player and CPU can act on these.
    private void PlayerActionBrake() {
        targetMove = 0;
    }
    private void PlayerActionAccelerate() {
        targetMove = forwardMax;
    }
    private void PlayerActionTurnLeft() {
        rotate = -1f;
    }
    private void PlayerActionTurnRight() {
        rotate = 1f;
    }
    // Input reserved for Player 1 (The human player).
    private void Player1Input() {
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
    private void FixedUpdate()
    {
        if (rb == null)
            return;

        // Angular Velocity prevents unwanted rotation that happens after colliding with an obstacle.
        Vector3 angularVelocity = rb.angularVelocity;

        angularVelocity.y = Mathf.MoveTowards(
            angularVelocity.y,
            0f,
            angularDamping * Time.fixedDeltaTime
        );

        rb.angularVelocity = angularVelocity;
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
        Vector3 forwardVelocity =
            rb.transform.forward * move * moveSpeed;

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

    // Increments checkpoints in VehicleHitbox Script.
    public void IncrementNextCheckpoint() {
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
}
