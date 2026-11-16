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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // (The first wave is now spawned by Update, because enemyCount is 0 at the start)
    }

    // Spawns a wave of enemies; enemiesToSpawn says how many, each at its own random position
    void SpawnEnemyWave(int enemiesToSpawn)
    {
        // Repeat enemiesToSpawn times: i = 0, 1, 2, ...
        for (int i = 0; i < enemiesToSpawn; i++)
        {
            Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
        }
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

        // No enemies left? Spawn a new wave
        if (enemyCount == 0)
        {
            SpawnEnemyWave(3);
        }
    }
}
