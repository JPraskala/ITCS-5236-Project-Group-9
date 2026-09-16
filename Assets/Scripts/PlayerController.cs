using UnityEngine;
using UnityEngine.InputSystem;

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

    // Move holds the applied movement from inputs, which will ramp up and down as keys are held or not held.
    private float move = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Get Parent object.
        Transform parent = transform.parent;

        if (parent == null)
            return;

        // Movement Input.
        float targetMove = 0f;

        if (Keyboard.current.upArrowKey.isPressed)
        {
            targetMove = forwardMax;
        }
        else if (Keyboard.current.downArrowKey.isPressed)
        {
            targetMove = backwardMax;
        }

        // Smoothly accelerate or decelerate towards the target speed.
        float speedChange = (targetMove == 0f) ? deceleration : acceleration;

        move = Mathf.MoveTowards(
            move,
            targetMove,
            speedChange * Time.deltaTime
        );

        // Rotation Input.
        float rotate = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
            rotate = -1f;

        if (Keyboard.current.rightArrowKey.isPressed)
            rotate = 1f;

        // Apply Movement.
        parent.Translate(
            Vector3.forward * move * moveSpeed * Time.deltaTime,
            Space.Self
        );

        // Apply Rotation.
        parent.Rotate(
            Vector3.up * rotate * rotateSpeed * Time.deltaTime,
            Space.Self
        );
        // Print move to log.
        UnityEngine.Debug.Log(move);
    }
}
