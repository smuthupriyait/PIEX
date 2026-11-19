using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // How hard the enemy pushes itself toward the player. Editable in the Inspector.
    public float speed = 3.0f;

    // Reference to the Enemy's own Rigidbody (the physics component)
    private Rigidbody enemyRb;

    // Reference to the Player, so the enemy knows where to go
    private GameObject player;

    // True while this enemy is frozen by the Freeze powerup. Public so we can watch it in the Inspector.
    public bool isFrozen;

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

        // Push the enemy in that direction (but not while it is frozen)
        if (!isFrozen)
        {
            enemyRb.AddForce(lookDirection * speed);
        }

        // If the enemy has fallen far below the island, remove it from the game
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }
    }

    // Called by the Player when it picks up the Freeze powerup: stops this enemy for "seconds" seconds
    public void Freeze(float seconds)
    {
        StartCoroutine(FreezeRoutine(seconds));
    }

    // A coroutine: freeze, wait, then unfreeze
    IEnumerator FreezeRoutine(float seconds)
    {
        isFrozen = true;

        // Stop the enemy's current movement, so it doesn't keep rolling toward the player
        enemyRb.linearVelocity = Vector3.zero;
        enemyRb.angularVelocity = Vector3.zero;

        yield return new WaitForSeconds(seconds);

        isFrozen = false;
    }
}
