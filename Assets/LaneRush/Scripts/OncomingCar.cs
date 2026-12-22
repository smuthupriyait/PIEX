using UnityEngine;

// Lane Rush: a traffic car that drives towards the player (like MoveForward in Unit 2).
public class OncomingCar : MonoBehaviour
{
    public float speed = 10f;          // its own driving speed
    public float crashWidth = 2f;      // how close sideways counts as "same lane"
    public float crashLength = 4f;     // how close front-to-front counts as a hit

    private Transform player;
    private LaneGameManager gameManager;
    private bool passed = false;       // already gave points?
    private bool crashed = false;      // got hit by the player?
    private float knockSide = 1f;      // +1 = thrown to the right, -1 = to the left

    void Start()
    {
        var car = FindFirstObjectByType<LaneCarController>();
        if (car != null) player = car.transform;
        gameManager = FindFirstObjectByType<LaneGameManager>();
    }

    void Update()
    {
        // After a crash the car is knocked off the road, spinning
        if (crashed)
        {
            transform.Translate(new Vector3(knockSide * 12f, 0, 8f) * Time.deltaTime, Space.World);
            transform.Rotate(0, 400f * knockSide * Time.deltaTime, 0, Space.World);
            return;
        }

        // The car is turned around (180°), so "forward" points towards the player
        transform.Translate(Vector3.forward * Time.deltaTime * speed);

        if (player == null) return;

        float dx = Mathf.Abs(transform.position.x - player.position.x);
        float dz = transform.position.z - player.position.z;

        // Crash: same lane and touching the player's car
        if (!passed && dx < crashWidth && Mathf.Abs(dz) < crashLength)
        {
            Crash();
            return;
        }

        // Passed safely: the car is now behind the player -> +10 points
        if (!passed && dz < -crashLength)
        {
            passed = true;
            if (gameManager != null) gameManager.AddScore(10);
        }

        // Remove it once it is far behind the player (like DestroyOutOfBounds in Unit 2)
        if (dz < -20f)
        {
            Destroy(gameObject);
        }
    }

    void Crash()
    {
        crashed = true;

        // Throw it to the side of the road that is closer (middle lane: random side)
        if (transform.position.x > 0.5f) knockSide = 1f;
        else if (transform.position.x < -0.5f) knockSide = -1f;
        else knockSide = Random.value < 0.5f ? -1f : 1f;

        if (gameManager != null) gameManager.LoseLife(transform.position);
        Destroy(gameObject, 2f);   // gone after it has flown away
    }
}
