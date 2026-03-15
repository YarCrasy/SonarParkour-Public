using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScenesManager : MonoBehaviour
{
    public static ScenesManager instance;
    public static float LoadProgress { get; private set; }
    public static bool IsLoading { get; private set; }

    readonly string loadingSceneName = "LoadingScene";
    readonly string gameplaySceneName = "GameScene";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void LoadScene(string sceneName)
    {
        instance.StartCoroutine(instance.LoadSceneRoutine(sceneName));
    }

    public static void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator LoadSceneRoutine(string sceneName)
    {
        if (IsLoading) yield break;

        PrepareCursorForScene(sceneName);

        IsLoading = true;
        LoadProgress = 0f;

        AsyncOperation loadingSceneOp = SceneManager.LoadSceneAsync(loadingSceneName);
        while (!loadingSceneOp.isDone) yield return null;

        yield return null;

        AsyncOperation targetSceneOp = SceneManager.LoadSceneAsync(sceneName);
        targetSceneOp.allowSceneActivation = false;

        while (targetSceneOp.progress < 0.9f)
        {
            LoadProgress = Mathf.Clamp01(targetSceneOp.progress / 0.9f);
            yield return null;
        }

        LoadProgress = 1f;
        targetSceneOp.allowSceneActivation = true;

        while (!targetSceneOp.isDone) yield return null;

        IsLoading = false;
    }

    void PrepareCursorForScene(string sceneName)
    {
        if (string.Equals(sceneName, gameplaySceneName, System.StringComparison.Ordinal))
            return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
