using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class SceneLoader : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "Map";

    public void LoadGameScene()
    {
        SceneManager.LoadScene(gameSceneName);
    }
}
