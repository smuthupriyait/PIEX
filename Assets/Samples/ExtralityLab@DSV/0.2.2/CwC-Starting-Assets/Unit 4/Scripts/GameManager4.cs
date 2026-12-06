// Gives us TextMeshProUGUI (TextMeshPro text on a Canvas)
using TMPro;
using UnityEngine;
// Gives us SceneManager, used to reload the scene
using UnityEngine.SceneManagement;
// Gives us the Button type (UI buttons)
using UnityEngine.UI;

// Named GameManager4 because Unit 5 already has a class called GameManager.
// Controls the game state: is the game running, Game Over, and Restart.
public class GameManager4 : MonoBehaviour
{
    // The "Game Over" text on the screen (hidden at the start). Assigned in the Inspector.
    public TextMeshProUGUI gameOverText;

    // The Restart button (hidden at the start). Assigned in the Inspector.
    public Button restartButton;

    // The Title Screen group (title text + Start button). Assigned in the Inspector.
    public GameObject titleScreen;

    // The "Lives: 3" text on the screen. Assigned in the Inspector.
    public TextMeshProUGUI livesText;

    // How many lives the player has left
    private int lives;

    // True while the game is running; false on the title screen and after Game Over. Public so other scripts can read it.
    public bool isGameActive;

    // Reference to the SpawnManager4 script, so we can tell it to start spawning
    private SpawnManager4 spawnManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the object named "Spawn Manager" and get its SpawnManager4 script.
        // The game does NOT start here any more: it waits on the title screen until the Start button is clicked.
        spawnManager = GameObject.Find("Spawn Manager").GetComponent<SpawnManager4>();
    }

    // Called by the Start Button: starts the game
    public void StartGame()
    {
        // The game is running
        isGameActive = true;

        // Hide the whole title screen (title text and Start button) in one go
        titleScreen.SetActive(false);

        // The player starts with 3 lives; show that on the screen
        lives = 3;
        livesText.text = "Lives: " + lives;

        // Tell the ESP32 (if connected) to show the lives colour: green for 3 lives
        if (ESP32Bridge.Instance != null) ESP32Bridge.Instance.SendLives(lives);

        // Spawn wave 1 and the first powerup
        spawnManager.StartSpawning();
    }

    // Called by the Player when it falls off: takes away one life, and ends the game when none are left
    public void LoseLife()
    {
        lives--;
        livesText.text = "Lives: " + lives;

        // Tell the ESP32 (if connected) the new lives colour: yellow, red, or off at Game Over
        if (ESP32Bridge.Instance != null) ESP32Bridge.Instance.SendLives(lives);

        if (lives <= 0)
        {
            GameOver();
        }
    }

    // Ends the game: shows the Game Over text and the Restart button. Called by LoseLife() when no lives are left.
    public void GameOver()
    {
        // Stop the game: no more new waves
        isGameActive = false;

        gameOverText.gameObject.SetActive(true);
        restartButton.gameObject.SetActive(true);
    }

    // Called by the Restart Button: loads the current scene again, so everything starts fresh
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
