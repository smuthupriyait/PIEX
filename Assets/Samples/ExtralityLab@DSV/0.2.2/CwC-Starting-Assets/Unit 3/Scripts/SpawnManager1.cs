using UnityEngine;

public class SpawnManager1 : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public GameObject finishLinePrefab;
    private Vector3 spawnPos = new Vector3(25, 0, 0);
    private float startDelay = 2;
    private float repeatRate = 2;// Start is called once before the first execution of Update after the MonoBehaviour is created
    private PlayerController2 playerControllerScript;
    private int obstacleCount = 0; // NEW
    private int maxObstacles = 7; // NEW
    void Start()
    {
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController2>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    void SpawnObstacle()
    {
        if (playerControllerScript.gameOver == false)
        {
            Instantiate(obstaclePrefab, spawnPos, obstaclePrefab.transform.rotation);
            obstacleCount++; // NEW

            if (obstacleCount >= maxObstacles) // NEW
            {
                CancelInvoke(nameof(SpawnObstacle));
                Invoke(nameof(SpawnFinishLine), 2f);
            }
        }
    }
    void SpawnFinishLine() // NEW
    {
        if (playerControllerScript.gameOver == false &&
            playerControllerScript.gameWon == false)
        {
            Instantiate(finishLinePrefab, spawnPos, finishLinePrefab.transform.rotation);
        }
    }
}
