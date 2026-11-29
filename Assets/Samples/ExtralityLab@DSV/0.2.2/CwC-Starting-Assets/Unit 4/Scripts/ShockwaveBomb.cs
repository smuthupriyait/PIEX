using System.Collections;
using UnityEngine;
// Gives us XRGrabInteractable and the XR event types (ActivateEventArgs, SelectExitEventArgs)
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// XR extension for Prototype 4: a bomb you can grab with the controller (Select)
// and set off with the trigger (Activate). The shockwave pushes every enemy away from the player's ball.
// Attached to the "Shockwave Bomb" object, next to its XR Grab Interactable.
[RequireComponent(typeof(XRGrabInteractable))]
public class ShockwaveBomb : MonoBehaviour
{
    // How hard the enemies are pushed away. Editable in the Inspector.
    public float shockwaveStrength = 25f;

    // Seconds before the bomb appears again on its stand after it exploded
    public float respawnDelay = 3f;

    // Explosion effect shown at the player's ball. Assigned in the Inspector.
    public ParticleSystem explosionParticle;

    // Explosion sound. Assigned in the Inspector.
    public AudioClip explosionSound;

    // The visible bomb model (hidden while the bomb "reloads"). Assigned in the Inspector.
    public GameObject bombVisual;

    private XRGrabInteractable grabInteractable;
    private Rigidbody bombRb;
    private AudioSource bombAudio;
    private GameManager4 gameManager;
    private GameObject player;

    // Where the bomb waits on its stand
    private Vector3 startPosition;
    private Quaternion startRotation;

    // True while the bomb is reloading (cannot be grabbed or used)
    private bool isReloading;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        bombRb = GetComponent<Rigidbody>();
        bombAudio = GetComponent<AudioSource>();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager4>();
        player = GameObject.Find("Player");

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void OnEnable()
    {
        // Listen to the XR events of the Grab Interactable
        grabInteractable.activated.AddListener(OnActivated);       // trigger pressed while holding
        grabInteractable.selectExited.AddListener(OnReleased);     // let go of the bomb
    }

    void OnDisable()
    {
        grabInteractable.activated.RemoveListener(OnActivated);
        grabInteractable.selectExited.RemoveListener(OnReleased);
    }

    void Update()
    {
        // Dropped off the platform? Put it back on its stand
        if (transform.position.y < -10 && !isReloading)
        {
            ResetToStand();
        }
    }

    // Activate event: the player pulled the trigger while holding the bomb
    private void OnActivated(ActivateEventArgs args)
    {
        // Only works while the game is running
        if (isReloading || !gameManager.isGameActive)
        {
            return;
        }

        Explode();
    }

    // Select Exit event: the player let go of the bomb without using it
    private void OnReleased(SelectExitEventArgs args)
    {
        if (!isReloading)
        {
            // Put it back on its stand after a short moment
            StartCoroutine(ReturnToStandRoutine(2f));
        }
    }

    // Pushes every enemy on the island away from the player's ball
    private void Explode()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in enemies)
        {
            Rigidbody enemyRb = enemy.GetComponent<Rigidbody>();

            // Direction from the player's ball to the enemy, flat on the ground
            Vector3 away = enemy.transform.position - player.transform.position;
            away.y = 0;

            enemyRb.AddForce(away.normalized * shockwaveStrength, ForceMode.Impulse);
        }

        // Effect at the ball (where the shockwave starts) and sound at the bomb (in the player's hand)
        if (explosionParticle != null)
        {
            ParticleSystem effect = Instantiate(explosionParticle, player.transform.position, explosionParticle.transform.rotation);
            Destroy(effect.gameObject, 2f);
        }
        if (bombAudio != null && explosionSound != null)
        {
            bombAudio.PlayOneShot(explosionSound, 1.0f);
        }

        // The bomb is used up: drop it from the hand, hide it, and bring it back later
        StartCoroutine(ReloadRoutine());
    }

    // Hides the bomb for respawnDelay seconds, then puts it back on its stand
    IEnumerator ReloadRoutine()
    {
        isReloading = true;

        // Force the controller to let go of the bomb
        if (grabInteractable.isSelected && grabInteractable.interactionManager != null)
        {
            grabInteractable.interactionManager.CancelInteractableSelection((IXRSelectInteractable)grabInteractable);
        }

        // Hide it and stop it from being grabbed
        bombVisual.SetActive(false);
        grabInteractable.enabled = false;
        bombRb.isKinematic = true;

        yield return new WaitForSeconds(respawnDelay);

        ResetToStand();
        bombVisual.SetActive(true);
        grabInteractable.enabled = true;
        isReloading = false;
    }

    // Waits, then puts the bomb back on its stand (unless someone grabbed it again)
    IEnumerator ReturnToStandRoutine(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (!grabInteractable.isSelected && !isReloading)
        {
            ResetToStand();
        }
    }

    // Puts the bomb back on its stand, not moving
    private void ResetToStand()
    {
        bombRb.isKinematic = true;
        transform.SetPositionAndRotation(startPosition, startRotation);
        bombRb.linearVelocity = Vector3.zero;
        bombRb.angularVelocity = Vector3.zero;
    }
}
