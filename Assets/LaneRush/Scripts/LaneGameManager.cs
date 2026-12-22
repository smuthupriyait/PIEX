using UnityEngine;
using UnityEngine.UI;

// Lane Rush: keeps track of score and lives and shows them on screen.
public class LaneGameManager : MonoBehaviour
{
    public int lives = 3;
    public int score = 0;

    public Text scoreText;
    public Text livesText;
    public Text gameOverText;

    // Crash effects (like the player crash in Unit 3)
    public GameObject crashParticle;   // smoke/explosion prefab
    public AudioClip[] crashSounds;    // one is picked at random
    public AudioSource audioSource;

    public bool isGameOver = false;

    void Start()
    {
        // Let the big text grow outside its box so "GAME OVER" is never cut off
        gameOverText.horizontalOverflow = HorizontalWrapMode.Overflow;
        gameOverText.verticalOverflow = VerticalWrapMode.Overflow;
        gameOverText.gameObject.SetActive(false);
        UpdateUI();
    }

    // Called by an oncoming car when it gets behind the player without a crash
    public void AddScore(int points)
    {
        if (isGameOver) return;
        score += points;
        UpdateUI();
    }

    // Called by an oncoming car when it hits the player
    public void LoseLife(Vector3 crashPosition)
    {
        if (isGameOver) return;

        // Smoke puff at the crash spot
        if (crashParticle != null)
        {
            GameObject fx = Instantiate(crashParticle, crashPosition + Vector3.up, Quaternion.identity);
            Destroy(fx, 3f);
        }

        // Random crash sound
        if (audioSource != null && crashSounds.Length > 0)
        {
            audioSource.PlayOneShot(crashSounds[Random.Range(0, crashSounds.Length)]);
        }

        lives--;
        UpdateUI();

        if (lives <= 0)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        isGameOver = true;
        gameOverText.gameObject.SetActive(true);
        Invoke("FreezeGame", 1f);   // wait 1 second so the last crash can be seen
    }

    void FreezeGame()
    {
        Time.timeScale = 0f;
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        livesText.text = "Lives: " + lives;
    }
}
