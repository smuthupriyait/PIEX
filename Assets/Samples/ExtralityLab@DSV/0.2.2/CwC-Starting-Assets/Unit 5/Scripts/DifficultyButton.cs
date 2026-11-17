using UnityEngine;
// Gives us the Button type (UI buttons)
using UnityEngine.UI;

// Attached to the Easy, Medium and Hard buttons on the title screen
public class DifficultyButton : MonoBehaviour
{
    // Reference to the Button component on this same object
    private Button button;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the Button component on this button object and keep it
        button = GetComponent<Button>();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
