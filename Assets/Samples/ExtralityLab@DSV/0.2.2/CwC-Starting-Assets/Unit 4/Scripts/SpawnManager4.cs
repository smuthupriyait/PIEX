// Gives us TextMeshProUGUI (TextMeshPro text on a Canvas)
using TMPro;
using UnityEngine;

// Named SpawnManager4 because Unit 2 already has a class called SpawnManager
public class SpawnManager4 : MonoBehaviour
{
    // The Enemy prefab to create copies of. Assigned in the Inspector.
    public GameObject enemyPrefab;

    // How far from the centre (on X and Z) an enemy can spawn, so it stays on the island
    private float spawnRange = 9;

    // How many enemies are currently in the scene. Public so we can watch it in the Inspector.
    public int enemyCount;

    // Which wave we are on; also how many enemies that wave has. Public so we can watch it in the Inspector.
    public int waveNumber = 1;

    // All the powerup prefabs (the gem and the Freeze star). One is picked at random each wave. Assigned in the Inspector.
    public GameObject[] powerupPrefabs;

    // The "Wave: 1" text on the screen. Assigned in the Inspector.
    public TextMeshProUGUI waveText;

    // The "Best Wave: 0" text on the screen. Assigned in the Inspector.
    public TextMeshProUGUI bestWaveText;

    // The highest wave ever reached (saved on the computer, so it survives Restart and closing the game)
    private int bestWave;

    // Reference to the GameManager4 script, so we stop spawning after Game Over
    private GameManager4 gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find the object named "Game Manager" and get its GameManager4 script
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager4>();

        // Load the saved best wave ("BestWave"); if nothing was saved yet, use 0. Then show it.
        bestWave = PlayerPrefs.GetInt("BestWave", 0);
        bestWaveText.text = "Best Wave: " + bestWave;

        // Nothing is spawned here any more: the Game Manager calls StartSpawning() when the Start button is clicked
    }

    // Called by the Game Manager when the game starts
    public void StartSpawning()
    {
        // Spawn wave 1 (waveNumber is 1, so 1 enemy)
        SpawnEnemyWave(waveNumber);

        // Also spawn one random powerup
        SpawnRandomPowerup();
    }

    // Spawns a wave of enemies; enemiesToSpawn says how many, each at its own random position
    void SpawnEnemyWave(int enemiesToSpawn)
    {
        // Show the current wave number on the screen
        waveText.text = "Wave: " + waveNumber;

        // New record? Remember it, save it on the computer, and show it
        if (waveNumber > bestWave)
        {
            bestWave = waveNumber;
            PlayerPrefs.SetInt("BestWave", bestWave);
            bestWaveText.text = "Best Wave: " + bestWave;
        }

        // Repeat enemiesToSpawn times: i = 0, 1, 2, ...
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        }
    }

    // Picks one powerup from the list at random (gem or Freeze star, 50/50) and places it on the island
    void SpawnRandomPowerup()
    {
        // Random position in the list: 0 or 1 (powerupPrefabs.Length itself is never picked)
        int index = Random.Range(0, powerupPrefabs.Length);
        GameObject powerup = powerupPrefabs[index];

        Instantiate(powerup, GenerateSpawnPosition(), powerup.transform.rotation);
    }

    // Picks a random point on the island and gives (returns) it back to whoever called this method
    private Vector3 GenerateSpawnPosition()
    {
        // Pick a random X and Z between -spawnRange and +spawnRange
        float spawnPosX = Random.Range(-spawnRange, spawnRange);
        float spawnPosZ = Random.Range(-spawnRange, spawnRange);

        // Combine them into a position on the island (Y = 0 keeps it at ground level)
        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);

        return randomPos;
    }

    // Update is called once per frame
    void Update()
    {
        // Count every object in the scene that has the Enemy script on it
        enemyCount = FindObjectsByType<Enemy>(FindObjectsSortMode.None).Length;

        // No enemies left (and the game is still running)? Go to the next wave and spawn that many enemies
        if (enemyCount == 0 && gameManager.isGameActive)
        {
            waveNumber++;
            SpawnEnemyWave(waveNumber);

            // Give the player a new random powerup with every new wave
            SpawnRandomPowerup();
        }
    }
}
