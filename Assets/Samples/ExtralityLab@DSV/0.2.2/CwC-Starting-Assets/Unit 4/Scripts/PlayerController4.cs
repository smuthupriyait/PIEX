using UnityEngine;

// Named PlayerController4 because Unit 1 already has a class called PlayerController
public class PlayerController4 : MonoBehaviour
{
    // Reference to the C# class generated from the InputSystem_Actions asset
    private InputSystem_Actions controls;

    // How fast the player turns (degrees per second). Editable in the Inspector.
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

    // Update is called once per frame
    void Update()
    {
        // Read the Move action: x = left/right (A/D, arrows), y = forward/back (W/S)
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
        float forwardInput = moveInput.y;

        // Spin the Player around the vertical (Y) axis using forward/back input
        transform.Rotate(Vector3.up, forwardInput * rotationSpeed * Time.deltaTime);
    }
}
