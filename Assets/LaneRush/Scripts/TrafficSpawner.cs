using UnityEngine;

// Lane Rush: spawns oncoming cars in random lanes ahead of the player (like SpawnManager in Unit 2).
public class TrafficSpawner : MonoBehaviour
{
    public GameObject[] carPrefabs;        // Cartoon City cars
    public LaneCarController player;       // the player's car
    public float spawnDistance = 120f;     // how far ahead new cars appear
    public float spawnInterval = 1.5f;     // seconds between cars
    public float startDelay = 2f;

    void Start()
    {
        InvokeRepeating("SpawnCar", startDelay, spawnInterval);
    }

    void SpawnCar()
    {
        if (player == null || carPrefabs.Length == 0) return;

        int lane = Random.Range(0, 3);                       // 0 = left, 1 = middle, 2 = right
        float x = (lane - 1) * player.laneDistance;
        Vector3 pos = new Vector3(x, player.transform.position.y, player.transform.position.z + spawnDistance);

        GameObject prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
        GameObject car = Instantiate(prefab, pos, Quaternion.Euler(0, 180, 0));   // facing the player
        car.AddComponent<OncomingCar>();
    }
}
