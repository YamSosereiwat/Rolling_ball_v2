using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Running,
    Paused,
    Won,
    Lost
}

public sealed class GameManager : MonoBehaviour
{
    private const int StartingLives = 3;

    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.Running;
    public int LivesRemaining { get; private set; }
    public float ElapsedTime { get; private set; }

    private bool timerStarted;
    private float timeScaleBeforePause = 1f;
    private GUIStyle winLabelStyle;
    private GUIStyle hudLabelStyle;
    private GUIStyle resultDetailStyle;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    public static void CreateInstance()
    {
        if (Instance == null)
        {
            new GameObject("GameManager").AddComponent<GameManager>();
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LivesRemaining = StartingLives;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {
        if (timerStarted && State == GameState.Running)
        {
            ElapsedTime += Time.deltaTime;
        }
    }

    public void SetState(GameState state)
    {
        State = state;
    }

    public void PauseGame()
    {
        if (State == GameState.Running)
        {
            timeScaleBeforePause = Time.timeScale > 0f ? Time.timeScale : 1f;
            Time.timeScale = 0f;
            SetState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if (State == GameState.Paused)
        {
            Time.timeScale = timeScaleBeforePause;
            SetState(GameState.Running);
        }
    }

    public void BeginGame()
    {
        Time.timeScale = 1f;
        timeScaleBeforePause = 1f;
        State = GameState.Running;
        LivesRemaining = StartingLives;
        ElapsedTime = 0f;
        timerStarted = true;
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        State = GameState.Running;
        timerStarted = false;
        SceneManager.LoadScene("MainMenu");
    }

    public void StartTimer()
    {
        if (State == GameState.Running)
        {
            timerStarted = true;
        }
    }

    public void WinGame()
    {
        if (State == GameState.Won || State == GameState.Lost)
        {
            return;
        }

        SetState(GameState.Won);
        Debug.Log("Game Won");
    }

    public bool TryConsumeLife()
    {
        if (State != GameState.Running)
        {
            return false;
        }

        LivesRemaining = Mathf.Max(0, LivesRemaining - 1);
        if (LivesRemaining == 0)
        {
            SetState(GameState.Lost);
            Debug.Log("Game Lost");
            return false;
        }

        return true;
    }

    private void OnGUI()
    {
        if (State == GameState.Running && timerStarted)
        {
            const float pauseButtonWidth = 140f;
            const float pauseButtonHeight = 48f;
            Rect pauseButton = new Rect(
                Screen.width - pauseButtonWidth - 20f,
                20f,
                pauseButtonWidth,
                pauseButtonHeight);
            if (GUI.Button(pauseButton, "PAUSE"))
            {
                PauseGame();
            }
        }

        if (State == GameState.Paused)
        {
            DrawPauseMenu();
            return;
        }

        if (hudLabelStyle == null)
        {
            hudLabelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.UpperLeft,
                fontStyle = FontStyle.Bold,
                fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.035f), 18, 36)
            };
            hudLabelStyle.normal.textColor = Color.white;
        }

        if (timerStarted || State == GameState.Won || State == GameState.Lost)
        {
            GUI.Label(
                new Rect(20f, 20f, 300f, 90f),
                $"Lives: {LivesRemaining}\nTime: {FormatElapsedTime(ElapsedTime)}",
                hudLabelStyle);
        }

        if (State != GameState.Won && State != GameState.Lost)
        {
            return;
        }

        if (winLabelStyle == null)
        {
            winLabelStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.06f), 28, 72)
            };
            winLabelStyle.normal.textColor = Color.white;
        }

        if (resultDetailStyle == null)
        {
            resultDetailStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Clamp(Mathf.RoundToInt(Screen.height * 0.03f), 18, 36)
            };
            resultDetailStyle.normal.textColor = Color.white;
        }

        float panelWidth = Mathf.Min(Screen.width * 0.8f, 520f);
        const float panelHeight = 190f;
        Rect panel = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight);

        GUI.Box(panel, GUIContent.none);
        GUI.Label(
            new Rect(panel.x, panel.y + 20f, panel.width, 80f),
            State == GameState.Won ? "YOU WIN!" : "YOU LOSE!",
            winLabelStyle);
        GUI.Label(
            new Rect(panel.x, panel.y + 105f, panel.width, 50f),
            $"Time: {FormatElapsedTime(ElapsedTime)}",
            resultDetailStyle);
    }

    private void DrawPauseMenu()
    {
        const float panelWidth = 280f;
        const float panelHeight = 200f;
        Rect panel = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight);

        GUI.Box(panel, "PAUSED");
        if (GUI.Button(new Rect(panel.x + 20f, panel.y + 55f, panel.width - 40f, 48f), "RESUME"))
        {
            ResumeGame();
        }

        if (GUI.Button(new Rect(panel.x + 20f, panel.y + 115f, panel.width - 40f, 48f), "MAIN MENU"))
        {
            ReturnToMainMenu();
        }
    }

    private static string FormatElapsedTime(float elapsedTime)
    {
        int totalSeconds = Mathf.FloorToInt(elapsedTime);
        return $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }
}
