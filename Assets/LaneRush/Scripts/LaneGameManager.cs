using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Lane Rush: start screen with player name, score, lives, timer to the church,
// win / too late / game over endings, restart and best score.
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

    // Timer: reach the church before time runs out
    public float timeLimit = 120f;     // 2 minutes
    public float crashPenalty = 5f;    // seconds lost per crash
    public Text timerText;             // "Time: 1:45"
    public RectTransform progressFill; // pink bar that grows towards the church
    public Text penaltyText;           // red "-5s" after a crash
    public Transform churchFinish;     // the flower arch in front of the church = finish line
    public Text endTitleText;          // big title on the end screen (GAME OVER / TOO LATE / YOU MADE IT)
    public GameObject[] confetti;      // colourful bursts when you win
    public PoliceEnding policeEnding;  // police box in the groom when all lives are lost
    public BrideEnding brideEnding;    // bride at the church, only when you win

    private float timeLeft;
    private float startZ;
    private bool endScreenShown = false;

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
        penaltyText.gameObject.SetActive(false);
        // "-5s" appears right next to the timer, so you see the time drop
        penaltyText.rectTransform.anchoredPosition = timerText.rectTransform.anchoredPosition + new Vector2(230f, 0f);
        timeLeft = timeLimit;
        startZ = car.transform.position.z;
        UpdateUI();
        UpdateTimerUI();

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

        // Count down while driving, and check if we reached the church
        if (isStarted && !isGameOver)
        {
            timeLeft -= Time.deltaTime;
            UpdateTimerUI();

            if (car.transform.position.z >= churchFinish.position.z)
            {
                Win();
            }
            else if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                UpdateTimerUI();
                if (brideEnding != null) brideEnding.TooLate();   // "Here's the ring back!"
                EndGame("TOO LATE!\n<size=50>The bride left...</size>", new Color(1f, 0.25f, 0.25f));
            }
        }

        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        // Start screen: Enter = START (Space is needed for typing names)
        if (!isStarted && (keyboard.enterKey.wasPressedThisFrame || keyboard.numpadEnterKey.wasPressedThisFrame))
        {
            StartGame();
        }

        // Game Over screen: Space = PLAY AGAIN
        if (endScreenShown && keyboard.spaceKey.wasPressedThisFrame)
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

        // A crash also costs time
        timeLeft = Mathf.Max(timeLeft - crashPenalty, 0f);
        UpdateTimerUI();
        penaltyText.text = "-" + crashPenalty + "s";
        penaltyText.gameObject.SetActive(true);
        CancelInvoke("HidePenalty");
        Invoke("HidePenalty", 1.2f);

        if (lives <= 0)
        {
            penaltyText.gameObject.SetActive(false);
            if (policeEnding != null)
            {
                // Police box in the groom; the end screen comes after they arrive
                policeEnding.Begin(crashedCar);
                EndGame("CAUGHT!\n<size=50>The bride is not happy...</size>", new Color(0.4f, 0.6f, 1f), false, 5.5f);
            }
            else
            {
                EndGame("GAME OVER\n<size=50>Too many crashes!</size>", new Color(1f, 0.25f, 0.25f));
            }
        }
    }

    void HidePenalty()
    {
        penaltyText.gameObject.SetActive(false);
    }

    // Reached the church in time!
    void Win()
    {
        // Bonus: +500 for arriving, +10 for every second left
        score += 500 + Mathf.RoundToInt(timeLeft) * 10;
        UpdateUI();

        car.enabled = false;   // the car stops at the church
        if (brideEnding != null) brideEnding.Begin();   // the bride is waiting under the arch

        foreach (GameObject c in confetti)
        {
            Vector3 pos = churchFinish.position + new Vector3(Random.Range(-6f, 6f), Random.Range(3f, 7f), Random.Range(0f, 6f));
            GameObject fx = Instantiate(c, pos, Quaternion.identity);
            fx.GetComponentInChildren<ParticleSystem>().Play();
            Destroy(fx, 4f);
        }

        EndGame("YOU MADE IT!\n<size=50>Just in time for the wedding!</size>", new Color(1f, 0.85f, 0.3f), false);
    }

    // All endings: GAME OVER (crashes), TOO LATE (time) and YOU MADE IT (church)
    void EndGame(string title, Color titleColor, bool freeze = true, float showDelay = 1f)
    {
        isGameOver = true;
        if (musicSource != null) musicSource.Stop();   // silence, so the ending stands out
        endTitleText.text = title;
        endTitleText.color = titleColor;
        freezeAtEnd = freeze;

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

        Invoke("ShowGameOver", showDelay);   // wait a moment so the last crash (or the police) can be seen
    }

    private bool freezeAtEnd = true;

    void ShowGameOver()
    {
        gameOverPanel.SetActive(true);
        endScreenShown = true;

        // Hide the driving info, so it does not overlap the big end title
        speedText.gameObject.SetActive(false);
        timerText.gameObject.SetActive(false);
        penaltyText.gameObject.SetActive(false);
        progressFill.parent.gameObject.SetActive(false);   // progress bar
        GameObject churchLabel = GameObject.Find("ChurchLabel");
        if (churchLabel != null) churchLabel.SetActive(false);
        if (freezeAtEnd) Time.timeScale = 0f;   // freeze the game (not on a win, so the confetti keeps going)
    }

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(timeLeft);
        timerText.text = "Time: " + (seconds / 60) + ":" + (seconds % 60).ToString("00");

        // Last 15 seconds: blink red
        if (timeLeft <= 15f && Mathf.Repeat(Time.unscaledTime, 0.5f) < 0.25f) timerText.color = new Color(1f, 0.25f, 0.25f);
        else timerText.color = Color.white;

        // Progress bar: how far from the start to the church
        float progress = Mathf.InverseLerp(startZ, churchFinish.position.z, car.transform.position.z);
        progressFill.anchorMax = new Vector2(progress, 1f);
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
