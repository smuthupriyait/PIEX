using UnityEngine;
// Gives us the WebSocket client (the same one used in the Websockets-Comm lab sample)
using NativeWebSocket;

// Connects the game to the ESP32 through the Python WebSocket server.
//  - ESP32 button pressed ("button:1")  -> Start the game (title screen) or Restart it (Game Over)
//  - Lives change in the game           -> sends a colour to the ESP32 LED (green / yellow / red / off)
// Put this script on an empty GameObject called "ESP32 Bridge" in the Prototype 4 scene.
public class ESP32Bridge : MonoBehaviour
{
    // Lets GameManager4 reach this script with ESP32Bridge.Instance (null if there is no bridge in the scene)
    public static ESP32Bridge Instance;

    // The IP address that the Python server prints when it starts. Change it in the Inspector.
    public string serverIP = "XXX.XXX.XXX.XXX";

    // The port of the Python server (8081 is the default)
    public int serverPort = 8081;

    // The connection to the Python server
    private WebSocket websocket;

    // Reference to the Game Manager, so the button can start/restart the game
    private GameManager4 gameManager;

    void Awake()
    {
        Instance = this;
    }

    async void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager4>();

        websocket = new WebSocket("ws://" + serverIP + ":" + serverPort);

        // Connected: switch the LED off while we are on the title screen
        websocket.OnOpen += () =>
        {
            Debug.Log("ESP32 Bridge: connected to the WebSocket server");
            SendColor(0, 0, 0);
        };

        // A message arrived (for example "button:1" from the ESP32)
        websocket.OnMessage += (bytes) =>
        {
            string message = System.Text.Encoding.UTF8.GetString(bytes);
            Debug.Log("ESP32 Bridge received: " + message);

            if (message == "button:1")
            {
                OnEsp32ButtonPressed();
            }
        };

        websocket.OnError += (error) => Debug.LogWarning("ESP32 Bridge error: " + error);
        websocket.OnClose += (code) => Debug.Log("ESP32 Bridge: connection closed");

        await websocket.Connect();
    }

    void Update()
    {
        // Hands the received messages over to Unity's main thread (needed by NativeWebSocket)
        #if !UNITY_WEBGL || UNITY_EDITOR
            if (websocket != null) websocket.DispatchMessageQueue();
        #endif
    }

    // The ESP32 button does the same as clicking Start or Restart, depending on what is on the screen
    void OnEsp32ButtonPressed()
    {
        if (gameManager.isGameActive)
        {
            // While playing, the button does nothing (so the game is not restarted by accident)
            return;
        }

        if (gameManager.titleScreen.activeSelf)
        {
            Debug.Log("ESP32 button -> Start");
            gameManager.StartGame();
        }
        else if (gameManager.restartButton.gameObject.activeSelf)
        {
            Debug.Log("ESP32 button -> Restart");
            gameManager.RestartGame();
        }
    }

    // Called by GameManager4 whenever the number of lives changes
    public void SendLives(int lives)
    {
        if (lives >= 3)      SendColor(0, 255, 0);    // green
        else if (lives == 2) SendColor(255, 180, 0);  // yellow
        else if (lives == 1) SendColor(255, 0, 0);    // red
        else                 SendColor(0, 0, 0);      // off (Game Over)
    }

    // Sends "LED_COLOR:r,g,b" to the ESP32 (through the Python server)
    async void SendColor(int r, int g, int b)
    {
        if (websocket == null || websocket.State != WebSocketState.Open) return;

        string message = "LED_COLOR:" + r + "," + g + "," + b;
        await websocket.SendText(message);
        Debug.Log("ESP32 Bridge sent: " + message);
    }

    async void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (websocket != null) await websocket.Close();
    }
}
