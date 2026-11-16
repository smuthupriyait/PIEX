using UnityEngine;

// Named SpawnManager4 because Unit 2 already has a class called SpawnManager
public class SpawnManager4 : MonoBehaviour
{
    // The Enemy prefab to create copies of. Assigned in the Inspector.
    public GameObject enemyPrefab;

    // How far from the centre (on X and Z) an enemy can spawn, so it stays on the island
    private float spawnRange = 9;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create one Enemy at a random position, using the prefab's own rotation
        Instantiate(enemyPrefab, GenerateSpawnPosition(), enemyPrefab.transform.rotation);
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

    }
}
