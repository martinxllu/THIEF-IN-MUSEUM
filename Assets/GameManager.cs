using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private enum GameState { WaitingToStart, Playing, Ended }
    private GameState state = GameState.WaitingToStart;
    public bool IsPlaying => state == GameState.Playing;

    [SerializeField] private GameObject player;
    [SerializeField] private GameObject[] exhibits;
    [SerializeField] private GameObject exit;
    [SerializeField] private TMP_Text gameText;
    [SerializeField] private TMP_Text exhibitCounter;
    [SerializeField] private GameObject guardVision;
    private int collectedExhibits = 0;

    void Awake()
    {
        // The manager owns the game state; the thief reads it through Instance.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        gameText.text = "<b>MUSEUM HEIST</b>\nPress SPACE to start";
        UpdateExhibitCounter();
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (state == GameState.WaitingToStart)
        {
            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                state = GameState.Playing;
                gameText.text = "WASD: Move | E: Steal both yellow exhibits\nWatch the moving guard, then escape through the green exit.";
            }
            return;
        }

        if (state == GameState.Ended)
        {
            // Restart the current scene when R is pressed.
            if (keyboard.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        // Check the player's center against the guard's existing vision triangle.
        Vector3 localPosition = guardVision.transform.InverseTransformPoint(player.transform.position);
        float x = localPosition.x;
        float y = localPosition.y;

        // Getting caught takes priority if the player reaches the exit in vision.
        if (y >= -0.5f && y <= 0.5f && Mathf.Abs(x) <= (0.5f - y) / 2f)
        {
            EndGame("Caught! You lose.");
            return;
        }

        // Each exhibit can only be collected once.
        if (keyboard.eKey.wasPressedThisFrame)
        {
            foreach (GameObject exhibit in exhibits)
            {
                if (exhibit.activeSelf && Vector3.Distance(player.transform.position, exhibit.transform.position) <= 0.5f)
                {
                    exhibit.SetActive(false);
                    collectedExhibits++;
                    UpdateExhibitCounter();
                    gameText.text = collectedExhibits == exhibits.Length
                        ? "Both exhibits stolen! Get to the green exit."
                        : "One exhibit stolen! Find the other yellow exhibit.";
                    break;
                }
            }
        }


        // The exit only opens after both exhibits have been stolen.
        if (collectedExhibits == exhibits.Length && Vector3.Distance(player.transform.position, exit.transform.position) <= 0.25f)
        {
            EndGame("You win! You escaped with both exhibits.");
        }
    }

    private void UpdateExhibitCounter()
    {
        exhibitCounter.text = $"Exhibits: {collectedExhibits}/{exhibits.Length}";
    }

    private void EndGame(string message)
    {
        state = GameState.Ended;
        gameText.text = message + "\nPress R to restart.";
    }
}
