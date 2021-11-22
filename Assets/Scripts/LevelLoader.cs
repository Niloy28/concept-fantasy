using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance { get; private set; }

    private Animator fadeAnimator;

    private void Awake()
    {
        ImplementSingleton();
    }

    private void Start()
    {
        fadeAnimator = GetComponentInChildren<Animator>();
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

    public IEnumerator LoadLevel(string level)
    {
        var oldSceneIndex = SceneManager.GetActiveScene().buildIndex;
        fadeAnimator.SetTrigger("fadeOut");
        if (!SceneManager.GetSceneByName("Essentials").isLoaded)
        {
            SceneManager.LoadScene("Essentials");
        }
        yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);

        // wait till the new scene finishes loading
        //yield return new WaitUntil(() => SceneManager.GetSceneByName(level).isLoaded);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(level));
        yield return SceneManager.UnloadSceneAsync(oldSceneIndex);

        fadeAnimator.SetTrigger("fadeIn");
    }

    public void QuitGame()
    {
        Debug.Log("Application closed.");

        Application.Quit();
    }
}