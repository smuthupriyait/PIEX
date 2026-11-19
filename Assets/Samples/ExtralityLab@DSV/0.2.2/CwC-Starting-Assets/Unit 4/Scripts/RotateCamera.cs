using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    // Reference to the C# class generated from the InputSystem_Actions asset
    private InputSystem_Actions controls;

    // How fast the camera turns around the island (degrees per second). Editable in the Inspector.
    public float rotationSpeed = 150f;

    // Awake is called once when the object is created, before OnEnable and Start
    void Awake()
    {
        // Create a runtime copy of the Input Actions so this script can use them
        controls = new InputSystem_Actions();
    }

    // OnEnable is called every time this component becomes enabled and active
    void OnEnable()
    {
        // Turn on the Player action map so its actions (like Move) start reading input
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);
    }

    // OnDisable is called when this component is turned off or destroyed (for example when the scene restarts)
    void OnDisable()
    {
        // Turn the Player action map off again, so Unity can clean it up (no leak warning)
        controls.Player.Disable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        // Read the Move action: x = left/right (A/D, arrows), y = forward/back (W/S)
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float horizontalInput = moveInput.x;

        // Spin the Focal Point around the vertical (Y) axis; the child camera orbits with it
        transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);
    }
}
