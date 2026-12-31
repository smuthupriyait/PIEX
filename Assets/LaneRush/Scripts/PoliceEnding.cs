using System.Collections;
using UnityEngine;

// Lane Rush: police ending when all lives are lost.
// Two police cars drive in from behind and box in the groom, the lights flash red/blue,
// a siren plays and a police officer stands next to the car with crossed arms.
public class PoliceEnding : MonoBehaviour
{
    public LaneCarController groom;      // the player's car
    public TrafficSpawner spawner;       // stops the traffic
    public GameObject officerPrefab;     // SimplePeople character (Unit 3), the Policeman body is switched on
    public float policeSpeed = 25f;

    private Renderer[] redLights = new Renderer[2];
    private Renderer[] blueLights = new Renderer[2];
    private Color red = new Color(1f, 0.1f, 0.1f);
    private Color blue = new Color(0.1f, 0.3f, 1f);
    private Color off = new Color(0.15f, 0.15f, 0.15f);
    private bool flashing = false;
    private AudioSource siren;

    public void Begin(Transform lastCrashedCar)
    {
        // Stop the groom and the traffic
        groom.enabled = false;
        spawner.enabled = false;
        foreach (OncomingCar c in FindObjectsByType<OncomingCar>(FindObjectsSortMode.None))
        {
            if (c.transform != lastCrashedCar) Destroy(c.gameObject);
        }

        // Which side has room: drive towards the middle of the road
        Vector3 g = groom.transform.position;
        float side = g.x > 0.5f ? -1f : 1f;
        float lane = groom.laneDistance;

        // Car 1: passes the groom in the next lane and stops across the road in front of him
        GameObject car1 = MakePoliceCar(new Vector3(g.x + side * lane, g.y, g.z - 35f), 0);
        StartCoroutine(Drive(car1.transform, new Vector3[] {
            new Vector3(g.x + side * lane, g.y, g.z + 6f),
            new Vector3(g.x + side * 1.5f, g.y, g.z + 10f) }, side * -60f));

        // Car 2: stops right behind the groom
        GameObject car2 = MakePoliceCar(new Vector3(g.x, g.y, g.z - 45f), 1);
        StartCoroutine(Drive(car2.transform, new Vector3[] { new Vector3(g.x, g.y, g.z - 7f) }, 0f));

        // Officer gets out of the front police car and walks up to the groom
        StartCoroutine(OfficerWalksUp(new Vector3(g.x + side * 3f, g.y, g.z + 8f),
                                      new Vector3(g.x + side * 2.3f, g.y, g.z + 2.5f)));

        // Camera rises and swings to the side to show the whole scene
        StartCoroutine(MoveCamera(g, side));

        PlaySiren();
        flashing = true;
    }

    GameObject MakePoliceCar(Vector3 pos, int index)
    {
        GameObject car = Instantiate(spawner.carPrefabs[0], pos, Quaternion.identity);

        // Paint it dark blue
        Bounds b = new Bounds(pos, Vector3.zero);
        foreach (Renderer r in car.GetComponentsInChildren<Renderer>())
        {
            r.material.color = new Color(0.15f, 0.2f, 0.45f);
            b.Encapsulate(r.bounds);
        }

        // Light bar on the roof: one red and one blue light
        redLights[index] = MakeLight(car.transform, new Vector3(pos.x - 0.4f, b.max.y + 0.15f, pos.z));
        blueLights[index] = MakeLight(car.transform, new Vector3(pos.x + 0.4f, b.max.y + 0.15f, pos.z));
        return car;
    }

    Renderer MakeLight(Transform parent, Vector3 pos)
    {
        GameObject l = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Destroy(l.GetComponent<Collider>());
        l.transform.position = pos;
        l.transform.localScale = new Vector3(0.7f, 0.3f, 0.5f);
        l.transform.SetParent(parent, true);
        return l.GetComponent<Renderer>();
    }

    // Drive through the points one after another, then turn to the final angle
    IEnumerator Drive(Transform car, Vector3[] points, float finalAngle)
    {
        foreach (Vector3 p in points)
        {
            while (Vector3.Distance(car.position, p) > 0.05f)
            {
                Vector3 dir = p - car.position;
                car.rotation = Quaternion.RotateTowards(car.rotation, Quaternion.LookRotation(dir), 200f * Time.deltaTime);
                car.position = Vector3.MoveTowards(car.position, p, policeSpeed * Time.deltaTime);
                yield return null;
            }
        }
        Quaternion end = Quaternion.Euler(0, finalAngle, 0);
        while (Quaternion.Angle(car.rotation, end) > 0.5f)
        {
            car.rotation = Quaternion.RotateTowards(car.rotation, end, 200f * Time.deltaTime);
            yield return null;
        }
    }

    IEnumerator OfficerWalksUp(Vector3 from, Vector3 to)
    {
        yield return new WaitForSeconds(1.8f);   // wait until the police car has stopped
        if (officerPrefab == null) yield break;

        GameObject officer = Instantiate(officerPrefab, from, Quaternion.LookRotation(to - from));

        // The character model has many bodies inside: show only the riot cop
        foreach (Transform t in officer.GetComponentsInChildren<Transform>(true))
        {
            if (t.name.StartsWith("CH_")) t.gameObject.SetActive(t.name == "CH_RiotCop");
        }

        Rigidbody rb = officer.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        Animator anim = officer.GetComponent<Animator>();
        anim.applyRootMotion = false;   // the script moves him, not the animation

        // Walk to the groom's window
        anim.SetFloat("Speed_f", 0.4f);   // 0.25 - 0.5 = walk
        while (Vector3.Distance(officer.transform.position, to) > 0.05f)
        {
            officer.transform.position = Vector3.MoveTowards(officer.transform.position, to, 2f * Time.deltaTime);
            yield return null;
        }

        // Turn to the groom and salute ("stop right there!"), then cross arms
        Vector3 lookAtGroom = groom.transform.position - to;
        lookAtGroom.y = 0f;
        officer.transform.rotation = Quaternion.LookRotation(lookAtGroom);
        anim.SetFloat("Speed_f", 0f);
        anim.SetInteger("Animation_int", 6);   // 6 = salute
        yield return new WaitForSeconds(1.5f);
        anim.SetInteger("Animation_int", 1);   // 1 = arms crossed
    }

    // Camera leaves the car and flies up to a side view of the police scene
    // (desktop only - in VR the view must stay steady for comfort)
    IEnumerator MoveCamera(Vector3 g, float side)
    {
        Camera cam = Camera.main;
        if (cam == null) yield break;
        cam.transform.SetParent(null, true);

        Vector3 startPos = cam.transform.position;
        Quaternion startRot = cam.transform.rotation;
        Vector3 endPos = new Vector3(g.x - side * 12f, g.y + 9f, g.z - 6f);
        Quaternion endRot = Quaternion.LookRotation(new Vector3(g.x, g.y, g.z + 2f) - endPos);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / 2.5f;   // takes 2.5 seconds
            float smooth = Mathf.SmoothStep(0f, 1f, t);
            cam.transform.position = Vector3.Lerp(startPos, endPos, smooth);
            cam.transform.rotation = Quaternion.Slerp(startRot, endRot, smooth);
            yield return null;
        }
    }

    // Simple "wee-woo" siren made in code (no sound file needed)
    void PlaySiren()
    {
        int rate = 44100;
        float length = 1.2f;
        float[] data = new float[(int)(rate * length)];
        for (int i = 0; i < data.Length; i++)
        {
            float t = (float)i / rate;
            float freq = (t < length / 2f) ? 650f : 900f;   // low tone, then high tone
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.25f;
        }
        AudioClip clip = AudioClip.Create("Siren", data.Length, 1, rate, false);
        clip.SetData(data, 0);

        siren = gameObject.AddComponent<AudioSource>();
        siren.clip = clip;
        siren.loop = true;
        siren.Play();
        Invoke("StopSiren", 5f);
    }

    void StopSiren()
    {
        siren.Stop();
    }

    void Update()
    {
        if (!flashing) return;
        // Swap red and blue 4 times a second
        bool redTurn = Mathf.Repeat(Time.unscaledTime, 0.5f) < 0.25f;
        for (int i = 0; i < 2; i++)
        {
            if (redLights[i] != null) redLights[i].material.color = redTurn ? red : off;
            if (blueLights[i] != null) blueLights[i].material.color = redTurn ? off : blue;
        }
    }
}
