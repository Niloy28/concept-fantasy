using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RPG2D
{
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

            var activeScene = SceneManager.GetActiveScene();
            SceneManager.UnloadSceneAsync(activeScene);

            if (!GameManager.Instance.IsFirstLayout)
            {
                level += "_alternate";
            }
            yield return SceneManager.LoadSceneAsync(level, LoadSceneMode.Additive);
            Input.InputManager.Instance.DisableSceneChangeInteraction();
            SceneManager.SetActiveScene(SceneManager.GetSceneByName(level));

            fadeAnimator.SetTrigger("fadeIn");
        }

        public void LoadBattleScene()
        {
            fadeAnimator.SetTrigger("fadeOut");

            string levelToLoad = "Battle";
            if (!GameManager.Instance.IsFirstLayout)
            {
                levelToLoad += "_alternate";
            }
            SceneManager.LoadScene(levelToLoad, LoadSceneMode.Additive);
            fadeAnimator.SetTrigger("fadeIn");
        }

        public void UnloadBattleScene()
        {
            fadeAnimator.SetTrigger("fadeOut");

            string levelToLoad = "Battle";
            if (!GameManager.Instance.IsFirstLayout)
            {
                levelToLoad += "_alternate";
            }
            SceneManager.UnloadSceneAsync(levelToLoad);
            fadeAnimator.SetTrigger("fadeIn");
        }

        public void RefreshNewLayout()
        {

        }

        public void QuitGame()
        {
            Debug.Log("Application closed.");

            Application.Quit();
        }
    }
}