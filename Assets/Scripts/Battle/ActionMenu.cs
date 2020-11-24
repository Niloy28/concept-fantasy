using TMPro;
using UnityEngine;

namespace RPG2D.Battle
{
    public class ActionMenu : MonoBehaviour
    {
        [SerializeField] private TMP_Text nameText;

        public void PopulateActionMenu(PlayerUnit playerUnit)
        {
            nameText.text = playerUnit.UnitName;
        }
    }
}