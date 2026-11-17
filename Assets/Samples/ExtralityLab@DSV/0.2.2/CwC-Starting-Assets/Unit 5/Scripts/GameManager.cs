// Gives us IEnumerator, needed for coroutines
using System.Collections;
// Gives us the List<T> type (a list that can grow and shrink)
using System.Collections.Generic;
// Gives us TextMeshProUGUI (TextMeshPro text on a Canvas)
using TMPro;
using UnityEngine;
// Gives us SceneManager, used to reload the scene
using UnityEngine.SceneManagement;
// Gives us the Button type (UI buttons)
using UnityEngine.UI;

// The Game Manager controls the game: it spawns random targets over time
public class GameManager : MonoBehaviour
{
    // All the target prefabs (Good 1, Good 2, Good 3, Bad 1). Assigned in the Inspector.
    public List<GameObject> targets;

    // The Score Text on the screen. Assigned in the Inspector.
    public TextMeshProUGUI scoreText;

    // The "Game Over" text on the screen (hidden at the start). Assigned in the Inspector.
    public TextMeshProUGUI gameOverText;

    // The Restart button (hidden at the start). Assigned in the Inspector.
    public Button restartButton;

    // The Title Screen group (title text + difficulty buttons). Assigned in the Inspector.
    public GameObject titleScreen;

    // True while the game is running; false after Game Over. Public so Target can read it.
    public bool isGameActive;

    // Seconds to wait between spawns
    private float spawnRate = 1.0f;

    // The player's current score
    private int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Empty now: the game waits on the title screen until a difficulty button calls StartGame()
    }

    // Starts the game. Called by a difficulty button: difficulty is 1 (Easy), 2 (Medium) or 3 (Hard).
    public void StartGame(int difficulty)
    {
        // The game is running (must be set before the spawn loop starts)
        isGameActive = true;

        // Start the spawning coroutine; it keeps running in the background
        StartCoroutine(SpawnTarget());

        // The game starts with 0 points; show that on the screen
        score = 0;
        UpdateScore(0);

        // Hide the whole title screen (title text and all three buttons) in one go
        titleScreen.gameObject.SetActive(false);

        // Higher difficulty = shorter wait between spawns (Easy 1 s, Medium 0.5 s, Hard 0.33 s)
        spawnRate /= difficulty;
    }

    // Update is called once per frame
    void Update()
    {

    }

    // A coroutine that spawns one random target every spawnRate seconds, as long as the game is active
    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            // Pause here for spawnRate seconds (the game keeps running meanwhile)
            yield return new WaitForSeconds(spawnRate);

            // Pick a random position in the list: 0, 1, 2 or 3 (targets.Count itself is never picked)
            int index = Random.Range(0, targets.Count);

            // Create a copy of that target prefab; its Target script then tosses it into the air
            Instantiate(targets[index]);
        }
    }

    // Adds scoreToAdd to the score and shows the new score on the screen.
    // Public so other scripts (like Target) can call it.
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }

    // Ends the game: shows the Game Over text. Public so Target can call it.
    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);

        // Stop the game: no more spawning, no more scoring
        isGameActive = false;

        // Show the Restart button so the player can play again
        restartButton.gameObject.SetActive(true);
    }

    // Called by the Restart Button: loads the current scene again, so everything starts fresh
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
