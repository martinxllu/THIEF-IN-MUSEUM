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
    [SerializeField] private GameObject exhibit;
    [SerializeField] private GameObject exit;
    [SerializeField] private TMP_Text gameText;
    [SerializeField] private TMP_Text exhibitCounter;
    [SerializeField] private GameObject guardVision;
    private bool hasExhibit = false;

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
        exhibitCounter.text = "Exhibit: 0/1";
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
                gameText.text = "WASD: Move | E: Steal the yellow exhibit\nAvoid the guard's vision. Escape through the green exit.";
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

        // Steal only while playing and close enough to the exhibit.
        if (!hasExhibit && keyboard.eKey.wasPressedThisFrame)
        {
            float distance = Vector3.Distance(player.transform.position, exhibit.transform.position);

            if (distance <= 0.5f)
            {
                hasExhibit = true;
                exhibit.SetActive(false);
                exhibitCounter.text = "Exhibit: 1/1";
                gameText.text = "Exhibit stolen! Get to the exit.";
            }
        }


        // Win only after stealing the exhibit and reaching the exit.
        if (hasExhibit && Vector3.Distance(player.transform.position, exit.transform.position) <= 0.25f)
        {
            EndGame("You win! You escaped with the exhibit.");
        }
    }

    private void EndGame(string message)
    {
        state = GameState.Ended;
        gameText.text = message + "\nPress R to restart.";
    }
}
