using UnityEngine;
// Gives us Mouse.current (the new Input System's mouse)
using UnityEngine.InputSystem;

// Attached to every target (the 3 good objects and the bad one).
public class Target : MonoBehaviour
{
    // How many points this target is worth (negative for the bad target). Set on each prefab in the Inspector.
    public int pointValue;

    // The explosion effect shown when this target is clicked. Set on each prefab in the Inspector.
    public ParticleSystem explosionParticle;

    // Reference to this target's Rigidbody (the physics component)
    private Rigidbody targetRb;

    // Reference to the GameManager script, so we can add points to the score
    private GameManager gameManager;

    // Smallest and largest upward throw strength
    private float minSpeed = 12;
    private float maxSpeed = 16;

    // Largest spin strength (the spin is picked between -maxTorque and +maxTorque)
    private float maxTorque = 10;

    // How far left/right (X) a target can start
    private float xRange = 4;

    // Starting height, just below the bottom of the screen
    private float ySpawnPos = -6;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find this target's Rigidbody once and keep it
        targetRb = GetComponent<Rigidbody>();

        // Throw it up, spin it, and place it at a random start position
        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque(), ForceMode.Impulse);
        transform.position = RandomSpawnPos();

        // Find the object named "Game Manager" and get its GameManager script
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        // True only on the one frame when the left mouse button goes down
        // Only react to clicks while the game is still running
        if (Mouse.current.leftButton.wasPressedThisFrame && gameManager.isGameActive)
        {
            Debug.Log("Mouse was clicked");

            // Make a ray (an invisible line) from the camera through the point where the mouse is
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            // Draw that ray in red in the Scene view for 2 seconds, 100 units long, so we can see it
            Debug.DrawRay(ray.origin, ray.direction * 100f, Color.red, 2f);

            // Send the ray into the scene; if it hits a collider, the details are stored in "hit"
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                // If ray hit this enemy, destroy it
                if (hit.transform == transform)
                {
                    Destroy(gameObject);

                    // Create the explosion effect where the target was
                    Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);

                    // The player clicked this target: add its points (a negative value takes points away)
                    gameManager.UpdateScore(pointValue);
                }
            }
        }
    }

    // Called automatically when this target enters a trigger collider (like the Sensor below the screen)
    private void OnTriggerEnter(Collider other)
    {
        // Only react to the object tagged "DestroyZone"
        if (other.CompareTag("DestroyZone"))
        {
            Destroy(gameObject);

            // Missing a good target ends the game; missing the bad one is fine
            if (!gameObject.CompareTag("Bad"))
            {
                gameManager.GameOver();
            }
        }
    }

    // Returns an upward force with a random strength between minSpeed and maxSpeed
    private Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minSpeed, maxSpeed);
    }

    // Returns a random spin value between -maxTorque and maxTorque
    private float RandomTorque()
    {
        return Random.Range(-maxTorque, maxTorque);
    }

    // Returns a start position: random X between -xRange and xRange, at height ySpawnPos
    private Vector3 RandomSpawnPos()
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos);
    }
}
