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
    public bool TimerStarted => timerStarted;

    private bool timerStarted;
    private float timeScaleBeforePause = 1f;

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
        gameObject.AddComponent<GameUiOverlay>().Initialize(this);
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

    public void ReplayGame()
    {
        Time.timeScale = 1f;
        if (RespawnManager.Instance == null)
        {
            RespawnManager.CreateInstance();
        }

        if (RespawnManager.Instance == null || !RespawnManager.Instance.ResetPlayerForReplay())
        {
            Debug.LogError("Cannot replay because the player could not be reset to the start position.", this);
            return;
        }

        BeginGame();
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
}
