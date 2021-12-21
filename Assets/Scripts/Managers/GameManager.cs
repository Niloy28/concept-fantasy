using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG2D
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public bool IsFirstLayout => isFirstLayout;

        private bool isFirstLayout = true;

        private void Awake()
        {
            ImplementSingleton();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
        }

        public void SetFirstLayout()
        {
            isFirstLayout = true;
        }

        public void SetSecondLayout()
        {
            isFirstLayout = false;
            // toggle scene refresh
        }
    }
}