using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour
{
    public static LevelLoader Instance { get; private set; }

    private Stack<Scene> sceneHistory;
    private Animator fadeAnimator;

    private void Awake()
    {
        ImplementSingleton();
    }

    private void Start()
    {
        sceneHistory = new Stack<Scene>();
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

        var activeScene = SceneManager.GetActiveScene();
        SceneManager.UnloadSceneAsync(activeScene);

        yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);
        RPG2D.Input.InputManager.Instance.DisableSceneChangeInteraction();
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(level));

        fadeAnimator.SetTrigger("fadeIn");
    }

    public void LoadBattleScene()
    {
        fadeAnimator.SetTrigger("fadeOut");
        SceneManager.LoadScene("battle", LoadSceneMode.Additive);
        fadeAnimator.SetTrigger("fadeIn");
    }

    public void UnloadBattleScene()
    {
        fadeAnimator.SetTrigger("fadeOut");
        SceneManager.UnloadSceneAsync("Battle");
        fadeAnimator.SetTrigger("fadeIn");
    }

    public void LoadOverworldScene()
    {
        StartCoroutine(LoadLevel("Overworld"));
    }

    public void QuitGame()
    {
        Debug.Log("Application closed.");

        Application.Quit();
    }
}