using UnityEngine;
using UnityEngine.InputSystem;

// Lane Rush player car (based on the Unit 1 PlayerController).
// The car drives forward by itself; left/right arrows (or A/D) move it one lane over.
public class LaneCarController : MonoBehaviour
{
    // Movement tuning (editable in Inspector)
    public float speed = 15f;            // forward speed
    public float laneDistance = 3f;      // distance between lanes (left = -3, middle = 0, right = 3)
    public float laneChangeSpeed = 15f;  // how fast the car slides to the next lane

    // 0 = left, 1 = middle, 2 = right
    private int currentLane = 1;

    void Update()
    {
        // Drive forward all the time
        transform.Translate(Vector3.forward * Time.deltaTime * speed);

        // One key press = one lane over (stay on the road)
        var keyboard = Keyboard.current;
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
