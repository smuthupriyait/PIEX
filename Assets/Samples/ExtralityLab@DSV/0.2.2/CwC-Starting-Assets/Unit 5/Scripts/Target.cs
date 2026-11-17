using UnityEngine;

// Attached to every target (the 3 good objects and the bad one).
public class Target : MonoBehaviour
{
    // Reference to this target's Rigidbody (the physics component)
    private Rigidbody targetRb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find this target's Rigidbody once and keep it
        targetRb = GetComponent<Rigidbody>();

        // Throw the target upward with a random strength between 12 and 16
        targetRb.AddForce(Vector3.up * Random.Range(12, 16), ForceMode.Impulse);

        // Give it a random spin around X, Y and Z (each between -10 and 10)
        targetRb.AddTorque(Random.Range(-10, 10), Random.Range(-10, 10), Random.Range(-10, 10), ForceMode.Impulse);

        // Start below the screen (Y = -6) at a random X between -4 and 4
        transform.position = new Vector3(Random.Range(-4, 4), -6);
    }

    // Update is called once per frame
    void Update()
    {

    }
}
