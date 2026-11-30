using System.Collections;
using UnityEngine;
// Gives us InputActionReference and Keyboard (used by the XR controls)
using UnityEngine.InputSystem;

// Named PlayerController4 because Unit 1 already has a class called PlayerController
public class PlayerController4 : MonoBehaviour
{
    // Reference to the C# class generated from the InputSystem_Actions asset
    private InputSystem_Actions controls;

    // How strongly the player is pushed forward. Editable in the Inspector.
    public float playerSpeed = 150f;

    // Reference to the Player's Rigidbody (the physics component)
    private Rigidbody playerRb;

    // Reference to the Focal Point (the camera's parent), used for the push direction
    private GameObject focalPoint;

    // True while the player has picked up a powerup. Public so we can watch it in the Inspector.
    public bool hasPowerup;

    // Which type of powerup the player has picked up. Public so we can watch it in the Inspector.
    public PowerupType currentPowerupType;

    // How many seconds the Freeze powerup stops the enemies
    private float freezeDuration = 4.0f;

    // How hard enemies are knocked away when we hit them with the powerup
    private float powerupStrength = 15.0f;

    // The ring shown around the player while the powerup is active. Assigned in the Inspector.
    public GameObject powerupIndicator;

    // Reference to the GameManager4 script, so the player can tell it when the game is over
    private GameManager4 gameManager;

    // The Audio Source on the Player, used to play sound effects
    private AudioSource playerAudio;

    // Sound effects (from the Unit 3 Course Library). Assigned in the Inspector.
    public AudioClip powerupSound;
    public AudioClip hitSound;
    public AudioClip fallSound;

    // Particle effects (from the Unit 4 Course Library). Assigned in the Inspector.
    public ParticleSystem hitParticle;
    public ParticleSystem powerupParticle;

    // How strong the jump is (an instant upward push). 16 is high enough to jump over an enemy. Editable in the Inspector.
    public float jumpForce = 16f;

    // Seconds to wait after a jump before the player can jump again
    private float jumpCooldown = 2.0f;

    // True when the player is touching the island (so no jumping in mid-air)
    private bool isOnGround = true;

    // True while the jump cooldown is running
    private bool isJumpCoolingDown;

    // Where the player starts; used to respawn after falling off
    private Vector3 startPosition;

    [Header("XR controls (optional - leave empty for the desktop version)")]
    // The XR camera (the headset). The ball rolls relative to where the player is looking. Assigned in the Inspector.
    public Transform xrViewDirection;

    // The left thumbstick action (XRI Left Locomotion/Move). Assigned in the Inspector.
    public InputActionReference xrMoveAction;

    // True when both XR fields are filled in, so the XR controls are used instead of the desktop controls
    private bool UseXRControls => xrViewDirection != null && xrMoveAction != null;

    // Awake is called once when the object is created, before OnEnable and Start
    void Awake()
    {
        // Create a runtime copy of the Input Actions so this script can use them
        controls = new InputSystem_Actions();

        // Find the Rigidbody on this GameObject once and keep it for later
        playerRb = GetComponent<Rigidbody>();

        // Find the GameObject named "Focal Point" in the scene once and keep it
        focalPoint = GameObject.Find("Focal Point");

        // Find the object named "Game Manager" and get its GameManager4 script
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager4>();

        // Find the Audio Source on this Player once and keep it
        playerAudio = GetComponent<AudioSource>();

        // Remember where the player starts (the middle of the island), so we can respawn there
        startPosition = transform.position;
    }

    // OnEnable is called every time this component becomes enabled and active
    void OnEnable()
    {
        // Turn on the Player action map so its actions (like Move) start reading input
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);

        // In XR, also turn on the left thumbstick action so we can read it
        if (UseXRControls)
        {
            xrMoveAction.action.Enable();
        }
    }

    // OnDisable is called when this component is turned off or destroyed (for example when the scene restarts)
    void OnDisable()
    {
        // Turn the Player action map off again, so Unity can clean it up (no leak warning)
        controls.Player.Disable();
    }

    // Update is called once per frame
    void Update()
    {
        if (UseXRControls)
        {
            // XR version: the ball rolls relative to where the player is looking
            MoveWithXRControls();
        }
        else
        {
            // Desktop version (unchanged)
            // Read the Move action: x = left/right (A/D, arrows), y = forward/back (W/S)
            Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();
            float forwardInput = moveInput.y;

            // Only let the player roll while the game is running (not on the title screen or after Game Over)
            if (!gameManager.isGameActive)
            {
                forwardInput = 0;
            }

            // Push the Player in the direction the camera is facing so the ball rolls "away" from the camera
            playerRb.AddForce(focalPoint.transform.forward * forwardInput * playerSpeed * Time.deltaTime);
        }

        // Jump: Space was pressed this frame, the game is running, we are on the ground, and the cooldown is over
        if (controls.Player.Jump.WasPressedThisFrame() && gameManager.isGameActive && isOnGround && !isJumpCoolingDown)
        {
            // One instant upward push
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;

            // Shows the jump strength and the current gravity in the Console (to check the jump height)
            Debug.Log("Jump! jumpForce = " + jumpForce + ", gravity = " + Physics.gravity);

            // Start the 2-second wait before the next jump
            StartCoroutine(JumpCooldownRoutine());
        }

        // Keep the indicator under the player (0.5 lower, around the ball's base)
        powerupIndicator.transform.position = transform.position + new Vector3(0, -0.5f, 0);

        // If the player has fallen far below the island (and the game is still running), it loses a life.
        // The isGameActive check makes sure this does not happen again every frame after Game Over.
        if (transform.position.y < -10 && gameManager.isGameActive)
        {
            // Play the fall sound once
            playerAudio.PlayOneShot(fallSound, 1.0f);

            // Take away one life (the Game Manager ends the game when no lives are left)
            gameManager.LoseLife();

            // Still playing? Then put the player back in the middle of the island
            if (gameManager.isGameActive)
            {
                Respawn();
            }
        }
    }

    // XR controls: the left thumbstick rolls the ball forward/back/left/right, relative to where the headset looks
    private void MoveWithXRControls()
    {
        // Left thumbstick: x = left/right, y = forward/back
        Vector2 stick = xrMoveAction.action.ReadValue<Vector2>();

        // Arrow keys do the same, so it can be tested in the Unity Editor with the XR Simulator
        if (Keyboard.current != null)
        {
            if (Keyboard.current.upArrowKey.isPressed) stick.y += 1;
            if (Keyboard.current.downArrowKey.isPressed) stick.y -= 1;
            if (Keyboard.current.rightArrowKey.isPressed) stick.x += 1;
            if (Keyboard.current.leftArrowKey.isPressed) stick.x -= 1;
        }
        stick = Vector2.ClampMagnitude(stick, 1f);

        // Only let the player roll while the game is running (not on the title screen or after Game Over)
        if (!gameManager.isGameActive)
        {
            return;
        }

        // Where the headset is looking, flattened onto the ground (so looking down does not push the ball into the island)
        Vector3 forward = Vector3.ProjectOnPlane(xrViewDirection.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(xrViewDirection.right, Vector3.up).normalized;

        // Push the ball in that direction
        Vector3 direction = forward * stick.y + right * stick.x;
        playerRb.AddForce(direction * playerSpeed * Time.deltaTime);
    }

    // Creates a copy of a particle effect at a position, and removes that copy after 2 seconds
    // (the effect is finished by then; this stops old copies from piling up in the Hierarchy)
    private void PlayEffect(ParticleSystem effect, Vector3 position)
    {
        // No effect assigned in the Inspector (e.g. Hit Particle left empty in the XR scene)? Then show nothing.
        if (effect == null)
        {
            return;
        }

        ParticleSystem copy = Instantiate(effect, position, effect.transform.rotation);
        Destroy(copy.gameObject, 2f);
    }

    // Puts the player back at its start position and stops all its movement
    private void Respawn()
    {
        transform.position = startPosition;
        playerRb.linearVelocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;

        // Back on the island, so jumping is allowed again
        isOnGround = true;
    }

    // Called automatically when the player enters a trigger collider (like the Powerup)
    private void OnTriggerEnter(Collider other)
    {
        // Only react to objects tagged "Powerup"
        if (other.CompareTag("Powerup"))
        {
            hasPowerup = true;

            // Read which type of powerup this is (from its Powerup4 script) and remember it
            currentPowerupType = other.GetComponent<Powerup4>().powerupType;

            Destroy(other.gameObject);

            // Play the powerup sound once
            playerAudio.PlayOneShot(powerupSound, 1.0f);

            // Show a burst where the powerup was
            PlayEffect(powerupParticle, other.transform.position);

            if (currentPowerupType == PowerupType.Freeze)
            {
                // Freeze every enemy that is on the island right now
                Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
                foreach (Enemy enemy in enemies)
                {
                    enemy.Freeze(freezeDuration);
                }

                // Start the timer; the ring shows as long as the freeze lasts
                StartCoroutine(PowerupCountdownRoutine(freezeDuration));
            }
            else
            {
                // Knockback: start the 7-second timer that will switch the powerup off again
                StartCoroutine(PowerupCountdownRoutine(7));
            }

            // Show the indicator ring
            powerupIndicator.gameObject.SetActive(true);
        }
    }

    // A coroutine: a method that can pause and continue later
    IEnumerator PowerupCountdownRoutine(float seconds)
    {
        // Wait "seconds" seconds (7 for Knockback, 4 for Freeze); the rest of the game keeps running meanwhile
        yield return new WaitForSeconds(seconds);

        // Time is up: the player loses the powerup
        hasPowerup = false;

        // Hide the indicator ring again
        powerupIndicator.gameObject.SetActive(false);
    }

    // A coroutine: blocks jumping for jumpCooldown seconds
    IEnumerator JumpCooldownRoutine()
    {
        isJumpCoolingDown = true;
        yield return new WaitForSeconds(jumpCooldown);
        isJumpCoolingDown = false;
    }

    // Called automatically when the player bumps into a solid (non-trigger) collider
    private void OnCollisionEnter(Collision collision)
    {
        // Touching anything that is not an enemy (the island) means we have landed
        if (!collision.gameObject.CompareTag("Enemy"))
        {
            isOnGround = true;
        }

        // Play the hit sound every time we bump into an enemy (with or without the powerup)
        if (collision.gameObject.CompareTag("Enemy"))
        {
            playerAudio.PlayOneShot(hitSound, 1.0f);

            // Show sparks at the exact point where the two balls touched
            PlayEffect(hitParticle, collision.GetContact(0).point);
        }

        // Only react when we hit an Enemy AND we currently have the Knockback powerup
        if (collision.gameObject.CompareTag("Enemy") && hasPowerup && currentPowerupType == PowerupType.Knockback)
        {
            // Get the Rigidbody of the enemy we hit
            Rigidbody enemyRigidbody = collision.gameObject.GetComponent<Rigidbody>();

            // Direction from the player to the enemy (pointing away from the player)
            Vector3 awayFromPlayer = (collision.gameObject.transform.position - transform.position);

            // Give the enemy one strong, instant push away from the player
            enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);

            Debug.Log("Collided with " + collision.gameObject.name + " with powerup set to " + hasPowerup);
        }
    }
}
