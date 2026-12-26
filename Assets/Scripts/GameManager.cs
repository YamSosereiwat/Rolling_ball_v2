using UnityEngine;

public enum GameState
{
    Running,
    Paused,
    Won
}

public sealed class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState State { get; private set; } = GameState.Running;

    private GUIStyle winLabelStyle;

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
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetState(GameState state)
    {
        State = state;
    }

    public void PauseGame()
    {
        SetState(GameState.Paused);
    }

    public void ResumeGame()
    {
        SetState(GameState.Running);
    }

    public void WinGame()
    {
        if (State == GameState.Won)
        {
            return;
        }

        SetState(GameState.Won);
        Debug.Log("Game Won");
    }

    private void OnGUI()
    {
        if (State != GameState.Won)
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

        float panelWidth = Mathf.Min(Screen.width * 0.8f, 520f);
        const float panelHeight = 160f;
        Rect panel = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight);

        GUI.Box(panel, GUIContent.none);
        GUI.Label(panel, "YOU WIN!", winLabelStyle);
    }
}
