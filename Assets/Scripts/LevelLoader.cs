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
        fadeAnimator.SetTrigger("fadeOut");

        yield return SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
        if (!SceneManager.GetSceneByName("Essentials").isLoaded)
        {
            SceneManager.LoadScene("Essentials");
        }

        yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);
        RPG2D.Input.InputManager.Instance.DisableSceneChangeInteraction();
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(level));

        fadeAnimator.SetTrigger("fadeIn");
    }

    public void LoadBattleScene()
    {
        StartCoroutine(LoadLevel("Battle"));
    }

    public void QuitGame()
    {
        Debug.Log("Application closed.");

        Application.Quit();
    }
}