using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Lane Rush: start screen with player name, score, lives, Game Over, restart and best score.
public class LaneGameManager : MonoBehaviour
{
    public int lives = 3;
    public int score = 0;

    public Text scoreText;
    public Text livesText;
    public Text speedText;             // "Speed: 72 km/h"
    public LaneCarController car;      // to read the current speed

    // Screens
    public GameObject startPanel;      // title + START button
    public GameObject gameOverPanel;   // GAME OVER + score + RESTART button
    public Text finalScoreText;        // "Score: 120   Best: 200 by Sam"

    // Player name and record holder
    public InputField nameInput;       // "Enter your name" box on the start screen
    public Text nameHint;              // red "Please enter your name"
    public Text bestOnStartText;       // "Best: 250 by Sam" on the start screen
    public Text newBestText;           // "NEW BEST SCORE!" on the Game Over screen

    // Crash effects (like the player crash in Unit 3)
    public GameObject crashParticle;   // smoke prefab (Unit 3)
    public GameObject crashBurst;      // orange explosion prefab (Unit 4)
    public AudioClip[] crashSounds;    // one is picked at random
    public AudioSource audioSource;

    // Background music (loops while driving)
    public AudioSource musicSource;

    public bool isStarted = false;
    public bool isGameOver = false;

    // Remembered across scene reloads: after RESTART we skip the start screen
    private static bool skipStartScreen = false;
    private static string playerName = "";

    // Reset when Play is pressed in the Editor (this project does not reload scripts on Play)
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        skipStartScreen = false;
        playerName = "";
    }

    void Start()
    {
        gameOverPanel.SetActive(false);
        newBestText.gameObject.SetActive(false);
        nameHint.gameObject.SetActive(false);
        UpdateUI();

        if (skipStartScreen)
        {
            BeginDriving();   // PLAY AGAIN: same player, no start screen
        }
        else
        {
            startPanel.SetActive(true);
            bestOnStartText.text = BestText();
            Time.timeScale = 0f;   // everything waits until START
        }
    }

    void Update()
    {
        // Show the speed in km/h (game speed x 4.8, so 15 -> 72 km/h)
        if (speedText != null && car != null)
        {
            speedText.text = "Speed: " + Mathf.RoundToInt(car.CurrentSpeed * 4.8f) + " km/h";
        }

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Start screen: Enter = START (Space is needed for typing names)
        if (!isStarted && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            StartGame();
        }

        // Game Over screen: Space = PLAY AGAIN
        if (isGameOver && Time.timeScale == 0f && keyboard.spaceKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    // START button: only starts when a name is typed
    public void StartGame()
    {
        string typedName = nameInput.text.Trim();
        if (typedName == "")
        {
            nameHint.gameObject.SetActive(true);
            return;
        }
        playerName = typedName;
        BeginDriving();
    }

    void BeginDriving()
    {
        isStarted = true;
        startPanel.SetActive(false);
        Time.timeScale = 1f;
        if (musicSource != null) musicSource.Play();
    }

    // PLAY AGAIN button: same player
    public void RestartGame()
    {
        skipStartScreen = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // NEW PLAYER button: back to the start screen for the next person
    public void NewPlayer()
    {
        skipStartScreen = false;
        playerName = "";
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Called by an oncoming car when it gets behind the player without a crash
    public void AddScore(int points)
    {
        if (isGameOver) return;
        score += points;
        UpdateUI();
    }

    // Called by an oncoming car when it hits the player
    public void LoseLife(Transform crashedCar)
    {
        if (isGameOver) return;

        // Smoke attached to the crashed car, so it trails behind it as it flies off the road
        if (crashParticle != null)
        {
            GameObject smoke = Instantiate(crashParticle, crashedCar.position + Vector3.up, Quaternion.identity, crashedCar);
            smoke.GetComponentInChildren<ParticleSystem>().Play();   // this prefab does not play by itself (like in Unit 3)
        }

        // Colourful cartoon "boom" where the crash happened
        if (crashBurst != null)
        {
            GameObject boom = Instantiate(crashBurst, crashedCar.position + Vector3.up, Quaternion.identity);
            boom.GetComponentInChildren<ParticleSystem>().Play();
            Destroy(boom, 3f);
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
        if (musicSource != null) musicSource.Stop();   // silence, so the last crash stands out

        // Best score and its name are saved on the computer (also works in the browser)
        int best = PlayerPrefs.GetInt("BestScore", 0);
        if (score > best)
        {
            PlayerPrefs.SetInt("BestScore", score);
            PlayerPrefs.SetString("BestName", playerName);
            PlayerPrefs.Save();
            newBestText.gameObject.SetActive(true);
        }
        finalScoreText.text = playerName + ": " + score + "     " + BestText();

        Invoke("ShowGameOver", 1f);   // wait 1 second so the last crash can be seen
    }

    void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        Time.timeScale = 0f;   // freeze the game
    }

    // "Best: 250 by Sam"
    string BestText()
    {
        int best = PlayerPrefs.GetInt("BestScore", 0);
        string bestName = PlayerPrefs.GetString("BestName", "");
        if (best == 0) return "No best score yet - be the first!";
        if (bestName == "") return "Best: " + best;
        return "Best: " + best + " by " + bestName;
    }

    void UpdateUI()
    {
        scoreText.text = "Score: " + score;
        // Hearts: red = lives left, grey = lives lost (e.g. 2 lives -> red red grey)
        string hearts = "Lives: ";
        for (int i = 0; i < 3; i++)
        {
            if (i < lives) hearts += "<color=#FF3355>\u2665</color>";
            else hearts += "<color=#555555>\u2665</color>";
        }
        livesText.text = hearts;
    }
}
