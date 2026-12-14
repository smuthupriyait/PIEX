using UnityEngine;

// Lane Rush: a traffic car that drives towards the player (like MoveForward in Unit 2).
public class OncomingCar : MonoBehaviour
{
    public float speed = 10f;          // its own driving speed
    private Transform player;

    void Start()
    {
        var car = FindFirstObjectByType<LaneCarController>();
        if (car != null) player = car.transform;
    }

    void Update()
    {
        // The car is turned around (180°), so "forward" points towards the player
        transform.Translate(Vector3.forward * Time.deltaTime * speed);

        // Remove it once it is behind the player (like DestroyOutOfBounds in Unit 2)
        if (player != null && transform.position.z < player.position.z - 20f)
        {
            Destroy(gameObject);
        }
    }
}
