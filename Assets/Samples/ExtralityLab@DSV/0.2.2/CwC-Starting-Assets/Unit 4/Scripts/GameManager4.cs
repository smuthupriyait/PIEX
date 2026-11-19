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

    // True while the game is running; false after Game Over. Public so other scripts can read it.
    public bool isGameActive;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // The game is running as soon as the scene starts
        isGameActive = true;
    }

    // Ends the game: shows the Game Over text and the Restart button. Called by the Player when it falls off.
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
