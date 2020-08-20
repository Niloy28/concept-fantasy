using UnityEngine;

namespace RPG2D.UI
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private CharacterSelectorUI characterSelectorUI;

        [Header("For Status Display")]
        [SerializeField] private CharacterInfoDisplayUI statusMenuInfoDisplayUI;
        [SerializeField] private CharacterStatusDisplayUI statusDisplayUI;
        [SerializeField] private CharacterEquipDisplayUI statusMenuEquipDisplayUI;

        [Header("For Equip Menu")]
        [SerializeField] private CharacterInfoDisplayUI equipMenuInfoDisplayUI;
        [SerializeField] private CharacterEquipDisplayUI equipMenuEquipDisplayUI;

        public CharacterSelectorUI CharacterSelectorUI => characterSelectorUI;
        public CharacterStatusDisplayUI CharacterStatusDisplayUI => statusDisplayUI;
        public CharacterEquipDisplayUI CharacterEquipDisplayUI => statusMenuEquipDisplayUI;

        public static UIManager Instance { get; private set; }

        private void Awake()
        {
            ImplementSingleton();
        }

        private void ImplementSingleton()
        {
            if (Instance == null)
            {
                Instance = this;
            }
        }
    }
}