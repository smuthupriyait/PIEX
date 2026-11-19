using UnityEngine;

// Attached to each powerup prefab. It only stores which type of powerup this is,
// so the Player knows which effect to start when it picks it up.
// Named Powerup4 to match the other Unit 4 scripts (PlayerController4, SpawnManager4, GameManager4).
public class Powerup4 : MonoBehaviour
{
    // Which type this powerup is. Chosen in the Inspector on the prefab.
    public PowerupType powerupType;
}
