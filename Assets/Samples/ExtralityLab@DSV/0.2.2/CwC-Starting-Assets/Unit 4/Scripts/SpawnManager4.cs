using UnityEngine;

// Named SpawnManager4 because Unit 2 already has a class called SpawnManager
public class SpawnManager4 : MonoBehaviour
{
    // The Enemy prefab to create copies of. Assigned in the Inspector.
    public GameObject enemyPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Create one Enemy at a fixed position, using the prefab's own rotation
        Instantiate(enemyPrefab, new Vector3(0, 0, 6), enemyPrefab.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
