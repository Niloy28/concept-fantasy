using TMPro;
using UnityEngine;

namespace RPG2D.Battle
{
    public class BattleTooltipSpawner : MonoBehaviour
    {
        [SerializeField] private Camera battleCamera;
        [SerializeField] private GameObject canvasElement;
        [SerializeField] private GameObject damageTextPrefab;
        [SerializeField] private float damageTextDuration = 1f;
        [SerializeField] private GameObject UIHolderPrefab;

        public static BattleTooltipSpawner Instance { get; private set; }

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
            else
            {
                Destroy(gameObject);
            }
        }

        public void ShowDamageNumber(BattleUnit battleUnit, int damage)
        {
            // check battle unit's HP to only spawn damage number on alive units
            if (battleUnit.CurrentHP == 0)
            {
                return;
            }

            var damageTextParent = Instantiate(UIHolderPrefab, canvasElement.transform);
            var damageText = Instantiate(damageTextPrefab, damageTextParent.transform);
            damageTextParent.GetComponent<RectTransform>().localPosition = battleCamera.WorldToScreenPoint(battleUnit.transform.position);

            damageText.GetComponent<TMP_Text>().text = damage.ToString();

            Destroy(damageText, damageTextDuration);
        }
    }
}