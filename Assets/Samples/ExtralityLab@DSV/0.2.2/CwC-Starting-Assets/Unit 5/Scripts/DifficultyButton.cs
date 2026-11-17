using UnityEngine;
// Gives us the Button type (UI buttons)
using UnityEngine.UI;

// Attached to the Easy, Medium and Hard buttons on the title screen
public class DifficultyButton : MonoBehaviour
{
    // Reference to the Button component on this same object
    private Button button;

    // Reference to the GameManager script, so the button can start the game
    private GameManager gameManager;

    // This button's difficulty: Easy = 1, Medium = 2, Hard = 3. Set in the Inspector.
    public int difficulty;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the Button component on this button object and keep it
        button = GetComponent<Button>();

        // When this button is clicked, run SetDifficulty (no () here: we pass the method, we don't call it)
        button.onClick.AddListener(SetDifficulty);

        // Find the object named "Game Manager" and get its GameManager script
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Runs when this button is clicked; for now it just prints which button it was
    void SetDifficulty()
    {
        Debug.Log(gameObject.name + " was clicked");

        // Start the game with this button's difficulty
        gameManager.StartGame(difficulty);
    }
}
