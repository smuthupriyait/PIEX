using UnityEngine;

// Lane Rush: spawns oncoming cars in random lanes ahead of the player (like SpawnManager in Unit 2).
// The faster the player drives, the more often cars appear and the more often they come in pairs.
// There is always at least one free lane, so the game stays fair.
public class TrafficSpawner : MonoBehaviour
{
    public GameObject[] carPrefabs;        // Cartoon City cars
    public LaneCarController player;       // the player's car
    public float spawnDistance = 120f;     // how far ahead new cars appear
    public float spawnInterval = 1.0f;     // seconds between cars at the start speed
    public float minSpawnInterval = 0.6f;  // never more often than this
    public float startDelay = 2f;
    public float oncomingSpeed = 12f;      // how fast the traffic drives towards you
    public Transform churchFinish;         // no more traffic near the church

    // Pairs: two cars side by side, blocking two lanes
    public float pairChanceStart = 0.2f;   // at the start speed: 1 in 5
    public float pairChanceMax = 0.6f;     // at top speed: 3 in 5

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

        // How far we are from start speed to top speed (0 = start, 1 = top speed)
        float progress = Mathf.InverseLerp(startSpeed, player.maxSpeed, player.speed);
        float pairChance = Mathf.Lerp(pairChanceStart, pairChanceMax, progress);

        int lane = Random.Range(0, 3);       // 0 = left, 1 = middle, 2 = right
        SpawnCar(lane);
        if (Random.value < pairChance)
        {
            // Second car in another lane: the third lane stays free
            int secondLane = (lane + Random.Range(1, 3)) % 3;
            SpawnCar(secondLane);
        }

        // Example: start speed 15 -> every 1.0 s, speed 25 -> every 0.6 s
        float interval = spawnInterval * startSpeed / player.speed;
        timer = Mathf.Max(interval, minSpawnInterval);
    }

    void SpawnCar(int lane)
    {
        if (carPrefabs.Length == 0) return;

        float x = (lane - 1) * player.laneDistance;
        Vector3 pos = new Vector3(x, player.transform.position.y, player.transform.position.z + spawnDistance);

        // Calm road for the last part before the church
        if (churchFinish != null && pos.z > churchFinish.position.z - 30f) return;

        GameObject prefab = carPrefabs[Random.Range(0, carPrefabs.Length)];
        GameObject car = Instantiate(prefab, pos, Quaternion.Euler(0, 180, 0));   // facing the player
        car.AddComponent<OncomingCar>().speed = oncomingSpeed;
    }
}
