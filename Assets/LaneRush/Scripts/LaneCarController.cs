using UnityEngine;
using UnityEngine.InputSystem;

// Lane Rush player car (based on the Unit 1 PlayerController).
// The car drives forward by itself; left/right arrows (or A/D) move it one lane over,
// holding the up arrow (or W) gives a speed boost.
public class LaneCarController : MonoBehaviour
{
    // Movement tuning (editable in Inspector)
    public float speed = 15f;            // forward speed (start speed)
    public float laneDistance = 3f;      // distance between lanes (left = -3, middle = 0, right = 3)
    public float laneChangeSpeed = 15f;  // how fast the car slides to the next lane

    // Gradual speed-up
    public float maxSpeed = 30f;         // top speed
    public float speedIncrease = 1f;     // how much faster each step
    public float speedUpEvery = 5f;      // seconds between steps

    // Boost: hold Up arrow (or W) to drive faster
    public float boostAmount = 10f;      // extra speed while holding Up
    public float boostChangeRate = 20f;  // how quickly the boost kicks in / fades out
    public float CurrentSpeed { get { return speed + boost; } }   // real speed, shown on screen
    private float boost = 0f;

    // 0 = left, 1 = middle, 2 = right
    private int currentLane = 1;
    private float speedTimer = 0f;

    void Update()
    {
        // Game not started yet or frozen (Game Over): do nothing
        if (Time.timeScale == 0f) return;

        // Speed up a little every few seconds, until top speed
        speedTimer += Time.deltaTime;
        if (speedTimer >= speedUpEvery && speed < maxSpeed)
        {
            speed = Mathf.Min(speed + speedIncrease, maxSpeed);
            speedTimer = 0f;
        }

        var keyboard = Keyboard.current;

        // Boost while Up / W is held, fades smoothly when released
        bool boosting = keyboard != null && (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed);
        float targetBoost = boosting ? boostAmount : 0f;
        boost = Mathf.MoveTowards(boost, targetBoost, boostChangeRate * Time.deltaTime);

        // Drive forward all the time
        transform.Translate(Vector3.forward * Time.deltaTime * CurrentSpeed);

        // One key press = one lane over (stay on the road)
        if (keyboard != null)
        {
            if ((keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame) && currentLane > 0)
                currentLane--;
            if ((keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame) && currentLane < 2)
                currentLane++;
        }

        // Slide smoothly towards the chosen lane
        float targetX = (currentLane - 1) * laneDistance;
        Vector3 pos = transform.position;
        pos.x = Mathf.MoveTowards(pos.x, targetX, laneChangeSpeed * Time.deltaTime);
        transform.position = pos;
    }
}
