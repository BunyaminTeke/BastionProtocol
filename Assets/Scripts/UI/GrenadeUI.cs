using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class GrenadeUI : MonoBehaviour
{
    [SerializeField] private GrenadeController grenadeController;

    private TextMeshProUGUI grenadeText;

    private void Awake()
    {
        grenadeText = GetComponent<TextMeshProUGUI>();
        
    }

    private void Start()
    {
        UpdateGrenadeUI(
            grenadeController.CurrentGrenadeCount,
            grenadeController.MaxGrenadeCount
        );

    }

    private void OnEnable()
    {
        grenadeController.OnGrenadeCountChanged += UpdateGrenadeUI;
    }

    private void OnDisable()
    {
        grenadeController.OnGrenadeCountChanged -= UpdateGrenadeUI;
    }

    private void UpdateGrenadeUI(int currentGrenadeCount, int maxGrenadeCount)
    {
        grenadeText.color = currentGrenadeCount == 0
            ? Color.red
            : Color.yellow;

        grenadeText.text = $"Grenades: {currentGrenadeCount} / {maxGrenadeCount}";
    }


}