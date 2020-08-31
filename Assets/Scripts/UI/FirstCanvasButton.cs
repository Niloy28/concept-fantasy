using UnityEngine;
using UnityEngine.UI;

namespace RPG2D.UI
{
    public class FirstCanvasButton : MonoBehaviour
    {
        [SerializeField] private Button button;

        public Button Button
        {
            get => button;
            set => button = value;
        }

    }
}