using UnityEngine;

public class RotateCamera : MonoBehaviour
{
    // Reference to the C# class generated from the InputSystem_Actions asset
    private InputSystem_Actions controls;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
