using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance { get; private set; }

    private void Awake()
    {
        ImplementSingleton();
    }

    private void ImplementSingleton()
    {
        if (FindObjectsOfType<LevelLoader>().Length > 1)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public static IEnumerator LoadLevel(string level)
    {
        yield return SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
        if (!SceneManager.GetSceneByName("Essentials").isLoaded)
        {
            SceneManager.LoadScene("Essentials");
        }
        SceneManager.LoadScene(level, LoadSceneMode.Additive);

        // wait till the new scene finishes loading
        yield return new WaitUntil(() => SceneManager.GetSceneByName(level).isLoaded);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(level));
    }

    public IEnumerator LoadLevel(int levelIndex)
    {
        yield return SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
        SceneManager.LoadScene(levelIndex, LoadSceneMode.Additive);

        // wait till the new scene finishes loading
        yield return new WaitUntil(() => SceneManager.GetActiveScene() == SceneManager.GetSceneByBuildIndex(levelIndex));
        SceneManager.SetActiveScene(SceneManager.GetSceneByBuildIndex(levelIndex));
    }

    public void QuitGame()
    {
        Debug.Log("Application closed.");

        Application.Quit();
    }
}