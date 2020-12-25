using TMPro;
using UnityEngine;

namespace RPG2D.Battle
{
    public class BattleTooltipSpawner : MonoBehaviour
    {
        [SerializeField] private GameObject canvasElement;
        [SerializeField] private GameObject damageTextPrefab;
        [SerializeField] private GameObject UIHolderPrefab;

        private void ShowDamageNumber(Transform spawnPoint, int damage)
        {
            var damageTextParent = Instantiate(UIHolderPrefab, canvasElement.transform);
            var damageText = Instantiate(damageTextPrefab, damageTextParent.transform);
            damageTextParent.GetComponent<RectTransform>().anchoredPosition = Camera.main.WorldToScreenPoint(spawnPoint.position);

            damageText.GetComponent<TMP_Text>().text = damage.ToString();

            Destroy(damageTextParent, 1f);
        }

        private void OnEnable()
        {
            BattleEvent.OnBattleUnitDamaged += ShowDamageNumber;
        }

        private void OnDisable()
        {
            BattleEvent.OnBattleUnitDamaged -= ShowDamageNumber;
        }
    }
}