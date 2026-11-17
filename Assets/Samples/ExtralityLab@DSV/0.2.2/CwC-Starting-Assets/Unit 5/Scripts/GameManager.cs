// Gives us IEnumerator, needed for coroutines
using System.Collections;
// Gives us the List<T> type (a list that can grow and shrink)
using System.Collections.Generic;
// Gives us TextMeshProUGUI (TextMeshPro text on a Canvas)
using TMPro;
using UnityEngine;

// The Game Manager controls the game: it spawns random targets over time
public class GameManager : MonoBehaviour
{
    // All the target prefabs (Good 1, Good 2, Good 3, Bad 1). Assigned in the Inspector.
    public List<GameObject> targets;

    // The Score Text on the screen. Assigned in the Inspector.
    public TextMeshProUGUI scoreText;

    // Seconds to wait between spawns
    private float spawnRate = 1.0f;

    // The player's current score
    private int score;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Start the spawning coroutine; it keeps running in the background
        StartCoroutine(SpawnTarget());

        // The game starts with 0 points; show that on the screen
        score = 0;
        UpdateScore(0);
    }

    // Update is called once per frame
    void Update()
    {

    }

    // A coroutine that spawns one random target every spawnRate seconds, forever
    IEnumerator SpawnTarget()
    {
        while (true)
        {
            // Pause here for spawnRate seconds (the game keeps running meanwhile)
            yield return new WaitForSeconds(spawnRate);

            // Pick a random position in the list: 0, 1, 2 or 3 (targets.Count itself is never picked)
            int index = Random.Range(0, targets.Count);

            // Create a copy of that target prefab; its Target script then tosses it into the air
            Instantiate(targets[index]);

            // Test only: add 5 points for every spawned target (removed again in the next step)
            UpdateScore(5);
        }
    }

    // Adds scoreToAdd to the score and shows the new score on the screen
    private void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }
}
