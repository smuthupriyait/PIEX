using UnityEngine;

public class Enemy : MonoBehaviour
{
    // How hard the enemy pushes itself toward the player. Editable in the Inspector.
    public float speed = 3.0f;

    // Reference to the Enemy's own Rigidbody (the physics component)
    private Rigidbody enemyRb;

    // Reference to the Player, so the enemy knows where to go
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Find this enemy's Rigidbody and the Player in the scene once, and keep them
        enemyRb = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        // Direction from the enemy to the player, with length 1
        Vector3 lookDirection = (player.transform.position - transform.position).normalized;

        // Push the enemy in that direction
        enemyRb.AddForce(lookDirection * speed);

        // If the enemy has fallen far below the island, remove it from the game
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }
}
