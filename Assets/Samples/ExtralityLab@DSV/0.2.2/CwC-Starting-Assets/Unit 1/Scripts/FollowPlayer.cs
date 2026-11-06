using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player; // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Vector3 offset = new Vector3(0, 5, -7);
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position= player.transform.position + offset;
    }
}
