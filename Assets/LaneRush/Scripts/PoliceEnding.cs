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

        // "POLICE" written on both sides of the car
        float textHeight = b.center.y + b.extents.y * 0.1f;
        MakeLabel(car.transform, new Vector3(b.max.x + 0.02f, textHeight, b.center.z), Vector3.left);
        MakeLabel(car.transform, new Vector3(b.min.x - 0.02f, textHeight, b.center.z), Vector3.right);
        return car;
    }

    void MakeLabel(Transform parent, Vector3 pos, Vector3 facing)
    {
        GameObject label = new GameObject("PoliceText");
        label.transform.position = pos;
        label.transform.rotation = Quaternion.LookRotation(facing);
        TextMesh text = label.AddComponent<TextMesh>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.GetComponent<MeshRenderer>().material = text.font.material;
        text.text = "POLICE";
        text.fontSize = 60;
        text.characterSize = 0.07f;
        text.fontStyle = FontStyle.Bold;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = Color.white;
        label.transform.SetParent(parent, true);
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

        // The character model has many bodies inside: show only the man in the dark suit
        foreach (Transform t in officer.GetComponentsInChildren<Transform>(true))
        {
            if (t.name.StartsWith("CH_")) t.gameObject.SetActive(t.name == "CH_BusinessMan");
        }
        AddPoliceCap(officer);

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

    // Police cap made from simple shapes: navy top, black visor, gold badge. It sits on the head bone,
    // so it moves with the head during the animations.
    void AddPoliceCap(GameObject officer)
    {
        Transform head = null;
        foreach (Transform t in officer.GetComponentsInChildren<Transform>())
        {
            if (t.name == "Head_jnt") head = t;
        }
        if (head == null) return;

        // Size and height of the character, to fit the cap on top of the head
        Bounds b = new Bounds(officer.transform.position, Vector3.zero);
        foreach (Renderer r in officer.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
        float size = b.size.y * 0.38f;   // cap width compared to body height
        Vector3 top = new Vector3(head.position.x, b.max.y, head.position.z);
        Vector3 forward = officer.transform.forward;

        MakeCapPart(head, PrimitiveType.Cylinder, top, new Vector3(size, size * 0.18f, size), new Color(0.1f, 0.12f, 0.3f));
        MakeCapPart(head, PrimitiveType.Cube, top + forward * size * 0.45f + Vector3.down * size * 0.12f,
                    new Vector3(size * 0.8f, size * 0.05f, size * 0.4f), new Color(0.05f, 0.05f, 0.05f));
        MakeCapPart(head, PrimitiveType.Cube, top + forward * size * 0.5f,
                    new Vector3(size * 0.2f, size * 0.2f, size * 0.05f), new Color(1f, 0.8f, 0.2f));
    }

    void MakeCapPart(Transform head, PrimitiveType shape, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        Destroy(part.GetComponent<Collider>());
        part.transform.position = pos;
        part.transform.rotation = head.root.rotation;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material.color = color;
        part.transform.SetParent(head, true);
    }

    // Camera leaves the car and flies up behind the police scene, on the officer's side,
    // so the groom's car does not hide him and the roadside trees stay out of the way
    // (desktop only - in VR the view must stay steady for comfort)
    IEnumerator MoveCamera(Vector3 g, float side)
    {
        Camera cam = Camera.main;
        if (cam == null) yield break;
        cam.transform.SetParent(null, true);

        // Stop following the groom, otherwise the camera is pulled back behind his car every frame
        FollowPlayer follow = cam.GetComponent<FollowPlayer>();
        if (follow != null) follow.enabled = false;

        Vector3 startPos = cam.transform.position;
        Quaternion startRot = cam.transform.rotation;
        Vector3 endPos = new Vector3(g.x + side * 8f, g.y + 11f, g.z - 12f);
        Quaternion endRot = Quaternion.LookRotation(new Vector3(g.x + side * 0.8f, g.y, g.z + 1.5f) - endPos);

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
