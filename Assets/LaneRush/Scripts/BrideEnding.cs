using System.Collections;
using UnityEngine;

// Lane Rush: the bride waits at the flower arch, but only when the groom makes it in time.
// She wears a white veil, holds red roses and jumps for joy.
public class BrideEnding : MonoBehaviour
{
    public LaneCarController groom;     // the player's car
    public Transform churchFinish;      // the flower arch
    public GameObject bridePrefab;      // SimplePeople woman in white (Unit 3)
    public GameObject groomManPrefab;   // SimplePeople man in a suit (Unit 3)
    public AudioClip loveVoice;         // "Oh my love! I love you!"
    public AudioClip ringBackVoice;     // "You are too late! Here's the ring back!"

    // WIN: the bride waits, the groom gets out of the car and walks to her
    public void Begin()
    {
        if (bridePrefab == null) return;

        // Bride stands next to the groom's car, under the arch, facing him
        Vector3 g = groom.transform.position;
        float side = g.x > 0.5f ? -1f : 1f;
        Vector3 bridePos = new Vector3(g.x + side * 2.5f, g.y, churchFinish.position.z + 4f);
        GameObject bride = MakePerson(bridePrefab, bridePos, g - bridePos);
        Animator brideAnim = bride.GetComponent<Animator>();
        AddDress(bride);
        AddVeil(bride);
        AddBouquet(bride);
        brideAnim.SetInteger("Animation_int", 3);   // 3 = checks her watch: "where is he?"

        StartCoroutine(GroomWalksToBride(bride, bridePos, side));
    }

    IEnumerator GroomWalksToBride(GameObject bride, Vector3 bridePos, float side)
    {
        yield return new WaitForSeconds(0.8f);   // car stops, door opens

        // The groom steps out on the bride's side of the car
        Vector3 g = groom.transform.position;
        Vector3 from = new Vector3(g.x + side * 1.4f, g.y, g.z);
        Vector3 to = bridePos - new Vector3(0f, 0f, 1.3f);
        GameObject man = MakePerson(groomManPrefab, from, to - from);
        Animator manAnim = man.GetComponent<Animator>();

        manAnim.SetFloat("Speed_f", 0.4f);   // walk
        while (Vector3.Distance(man.transform.position, to) > 0.05f)
        {
            man.transform.position = Vector3.MoveTowards(man.transform.position, to, 2f * Time.deltaTime);
            yield return null;
        }
        manAnim.SetFloat("Speed_f", 0f);
        man.transform.rotation = Quaternion.LookRotation(Vector3.forward);   // look at the bride

        // Bride is happy: voice, speech bubble, and they both jump for joy
        Animator brideAnim = bride.GetComponent<Animator>();
        brideAnim.SetInteger("Animation_int", 0);
        bride.transform.rotation = Quaternion.LookRotation(Vector3.back);  // look at the groom
        PlayVoice(loveVoice);
        SpeechBubble(bridePos + Vector3.up * 3.2f, "I love you!", new Color(1f, 0.3f, 0.5f));
        StartCoroutine(JumpForJoy(bride.transform, brideAnim, 0f));
        StartCoroutine(JumpForJoy(man.transform, manAnim, 0.3f));
    }

    // TOO LATE: no bride, only her angry voice (bubble in front of the car, so it is on screen)
    public void TooLate()
    {
        PlayVoice(ringBackVoice);
        SpeechBubble(groom.transform.position + new Vector3(0f, 3.5f, 14f), "Here's the ring back!", new Color(0.9f, 0.1f, 0.2f));
    }

    GameObject MakePerson(GameObject prefab, Vector3 pos, Vector3 look)
    {
        look.y = 0f;
        GameObject person = Instantiate(prefab, pos, Quaternion.LookRotation(look));
        Rigidbody rb = person.GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;
        person.GetComponent<Animator>().applyRootMotion = false;   // the script moves them
        return person;
    }

    void PlayVoice(AudioClip clip)
    {
        if (clip == null) return;
        // Same speaker as the crash sounds
        AudioSource speaker = GetComponent<LaneGameManager>().audioSource;
        speaker.PlayOneShot(clip, 1f);
        Debug.Log("Bride voice: " + clip.name);
    }

    // White box with coloured text, floating in the air, facing the camera
    void SpeechBubble(Vector3 pos, string message, Color color)
    {
        GameObject bubble = GameObject.CreatePrimitive(PrimitiveType.Quad);
        Destroy(bubble.GetComponent<Collider>());
        bubble.transform.position = pos + new Vector3(0f, 0f, 0.05f);
        bubble.transform.localScale = new Vector3(message.Length * 0.32f + 0.6f, 1.1f, 1f);
        bubble.GetComponent<Renderer>().material.color = Color.white;

        GameObject label = new GameObject("BubbleText");
        label.transform.position = pos;
        TextMesh text = label.AddComponent<TextMesh>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.GetComponent<MeshRenderer>().material = text.font.material;
        text.text = message;
        text.fontSize = 60;
        text.characterSize = 0.1f;
        text.fontStyle = FontStyle.Bold;
        text.anchor = TextAnchor.MiddleCenter;
        text.color = color;
    }

    // Long white wedding dress: 4 white rings, wider towards the floor, like a big skirt
    void AddDress(GameObject bride)
    {
        Transform hips = FindBone(bride, "Hips_jnt");
        if (hips == null) return;

        Bounds b = new Bounds(bride.transform.position, Vector3.zero);
        foreach (Renderer r in bride.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
        float h = b.size.y;
        float floor = b.min.y;
        float waist = hips.position.y + h * 0.05f;
        Color white = new Color(1f, 0.98f, 0.95f);

        for (int i = 0; i < 4; i++)
        {
            float part = (i + 0.5f) / 4f;                  // 0 = waist, 1 = floor
            float y = Mathf.Lerp(waist, floor, part);
            float width = Mathf.Lerp(h * 0.3f, h * 0.6f, part);
            float height = (waist - floor) / 4f;
            Vector3 pos = new Vector3(hips.position.x, y, hips.position.z);
            MakePart(hips, PrimitiveType.Cylinder, pos, new Vector3(width, height * 0.5f, width), white);
        }
    }

    // White veil: a round piece on the head and a long piece down her back
    void AddVeil(GameObject bride)
    {
        Transform head = FindBone(bride, "Head_jnt");
        if (head == null) return;

        Bounds b = new Bounds(bride.transform.position, Vector3.zero);
        foreach (Renderer r in bride.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
        float h = b.size.y;   // body height
        Vector3 back = -bride.transform.forward;
        Vector3 top = new Vector3(head.position.x, b.max.y, head.position.z);
        Color white = new Color(1f, 1f, 1f);

        MakePart(head, PrimitiveType.Sphere, top + Vector3.down * h * 0.03f, new Vector3(h * 0.3f, h * 0.08f, h * 0.3f), white);
        MakePart(head, PrimitiveType.Cube, top + back * h * 0.15f + Vector3.down * h * 0.2f, new Vector3(h * 0.25f, h * 0.4f, h * 0.02f), white);
    }

    // Bouquet of red roses in her right hand
    void AddBouquet(GameObject bride)
    {
        Transform hand = FindBone(bride, "Hand_Right_jnt");
        if (hand == null) return;

        float s = 0.12f;
        Color red = new Color(0.9f, 0.1f, 0.2f);
        MakePart(hand, PrimitiveType.Sphere, hand.position + new Vector3(0f, 0.1f, 0f), Vector3.one * s, red);
        MakePart(hand, PrimitiveType.Sphere, hand.position + new Vector3(0.08f, 0.06f, 0f), Vector3.one * s, red);
        MakePart(hand, PrimitiveType.Sphere, hand.position + new Vector3(-0.08f, 0.06f, 0f), Vector3.one * s, red);
        MakePart(hand, PrimitiveType.Cylinder, hand.position, new Vector3(0.05f, 0.08f, 0.05f), new Color(0.2f, 0.6f, 0.2f));
    }

    // Small happy jumps, again and again
    IEnumerator JumpForJoy(Transform bride, Animator anim, float delay)
    {
        float baseY = bride.position.y;
        yield return new WaitForSeconds(delay);
        while (true)
        {
            anim.SetTrigger("Jump_trig");
            float t = 0f;
            while (t < 0.6f)
            {
                t += Time.deltaTime;
                Vector3 p = bride.position;
                p.y = baseY + Mathf.Sin(t / 0.6f * Mathf.PI) * 0.6f;   // up and down
                bride.position = p;
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
        }
    }

    Transform FindBone(GameObject character, string boneName)
    {
        foreach (Transform t in character.GetComponentsInChildren<Transform>())
        {
            if (t.name == boneName) return t;
        }
        return null;
    }

    void MakePart(Transform parent, PrimitiveType shape, Vector3 pos, Vector3 scale, Color color)
    {
        GameObject part = GameObject.CreatePrimitive(shape);
        Destroy(part.GetComponent<Collider>());
        part.transform.position = pos;
        part.transform.rotation = parent.root.rotation;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material.color = color;
        part.transform.SetParent(parent, true);
    }
}
