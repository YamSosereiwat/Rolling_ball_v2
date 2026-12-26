using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class MainMenuBackground : MonoBehaviour
{
    private const string CourseSceneName = "Map";
    [SerializeField] private Image fallbackBackground;
    private bool backgroundRequested;

    public void Configure(Image fallback)
    {
        fallbackBackground = fallback;
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        if (fallbackBackground != null)
        {
            fallbackBackground.enabled = true;
        }

        StartCoroutine(LoadCourseBackground());
    }

    private IEnumerator LoadCourseBackground()
    {
        if (SceneManager.GetSceneByName(CourseSceneName).isLoaded)
        {
            PrepareCourseBackground(SceneManager.GetSceneByName(CourseSceneName));
            yield break;
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(CourseSceneName, LoadSceneMode.Additive);
        if (operation == null)
        {
            Debug.LogError("Could not load the lava-course background scene '" + CourseSceneName +
                "'. Verify that it is included in Build Settings.", this);
            yield break;
        }

        backgroundRequested = true;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (backgroundRequested && scene.name == CourseSceneName)
        {
            backgroundRequested = false;
            PrepareCourseBackground(scene);
        }
    }

    private void PrepareCourseBackground(Scene scene)
    {
        Transform player = null;
        Camera courseCamera = null;
        GameObject[] roots = scene.GetRootGameObjects();

        for (int i = 0; i < roots.Length; i++)
        {
            GameObject root = roots[i];
            if (root.name == "Player")
            {
                player = root.transform;
            }

            MonoBehaviour[] behaviours = root.GetComponentsInChildren<MonoBehaviour>(true);
            for (int j = 0; j < behaviours.Length; j++)
            {
                MonoBehaviour behaviour = behaviours[j];
                if (behaviour != null && behaviour.GetType().Assembly == typeof(MainMenuBackground).Assembly)
                {
                    behaviour.enabled = false;
                }
            }

            Rigidbody[] bodies = root.GetComponentsInChildren<Rigidbody>(true);
            for (int j = 0; j < bodies.Length; j++)
            {
                Rigidbody body = bodies[j];
                if (!body.isKinematic)
                {
                    body.linearVelocity = Vector3.zero;
                    body.angularVelocity = Vector3.zero;
                }

                body.isKinematic = true;
            }

            Camera[] cameras = root.GetComponentsInChildren<Camera>(true);
            if (cameras.Length > 0 && cameras[0].CompareTag("MainCamera"))
            {
                courseCamera = cameras[0];
            }
        }

        if (player != null && courseCamera != null)
        {
            courseCamera.transform.position = player.position + player.rotation * new Vector3(0f, 5.5f, -8f);
            Vector3 lookTarget = player.position + player.forward * 16f + Vector3.up * 2f;
            courseCamera.transform.rotation = Quaternion.LookRotation(
                lookTarget - courseCamera.transform.position,
                Vector3.up);
        }

        SceneManager.SetActiveScene(SceneManager.GetSceneByName("MainMenu"));
        if (fallbackBackground != null)
        {
            fallbackBackground.enabled = false;
        }
    }
}
