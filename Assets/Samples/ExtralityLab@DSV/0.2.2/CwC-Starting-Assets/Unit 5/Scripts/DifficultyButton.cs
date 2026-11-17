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

        // When this button is clicked, run SetDifficulty (no () here: we pass the method, we don't call it)
        button.onClick.AddListener(SetDifficulty);
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Runs when this button is clicked; for now it just prints which button it was
    void SetDifficulty()
    {
        Debug.Log(gameObject.name + " was clicked");
    }
}
