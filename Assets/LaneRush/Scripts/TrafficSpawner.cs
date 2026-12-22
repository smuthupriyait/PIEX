using UnityEngine;

// Lane Rush: spawns oncoming cars in random lanes ahead of the player (like SpawnManager in Unit 2).
// The faster the player drives, the more often new cars appear.
public class TrafficSpawner : MonoBehaviour
{
    public GameObject[] carPrefabs;        // Cartoon City cars
    public LaneCarController player;       // the player's car
    public float spawnDistance = 120f;     // how far ahead new cars appear
    public float spawnInterval = 1.5f;     // seconds between cars at the start speed
    public float minSpawnInterval = 0.7f;  // never more often than this
    public float startDelay = 2f;

    private float startSpeed;
    private float timer;

    void Start()
    {
        if (player != null) startSpeed = player.speed;
        timer = startDelay;
    }

    void Update()
    {
        if (player == null) return;
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        SpawnCar();

        // Example: start speed 15 -> every 1.5 s, speed 30 -> every 0.75 s
        float interval = spawnInterval * startSpeed / player.speed;
        timer = Mathf.Max(interval, minSpawnInterval);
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
