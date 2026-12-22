using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TurretUI : MonoBehaviour
{
    [SerializeField] private LaserTurret laserTurret;
    [SerializeField] private Slider energySlider;
    [SerializeField] private Image energyFill;
    [SerializeField] private TextMeshProUGUI energyText;
    [SerializeField] private TextMeshProUGUI stateText;

    void OnEnable()
    {
        laserTurret.OnEnergyChanged += UpdateEnergyUI;
        laserTurret.OnTurretStateChanged += UpdateStateUI;
    }

    void OnDisable()
    {
        laserTurret.OnEnergyChanged -= UpdateEnergyUI;
        laserTurret.OnTurretStateChanged -= UpdateStateUI;
    }

    void Start()
    {
        UpdateEnergyUI(
            laserTurret.CurrentEnergy,
            laserTurret.MaxEnergy
        );

        UpdateStateUI(laserTurret.CurrentState);
    }

    void UpdateEnergyUI(float currentEnergy, float maxEnergy)
    {
        float normalizedEnergy = currentEnergy / maxEnergy;

        energySlider.value = normalizedEnergy;

        energyText.text =
            $"{Mathf.RoundToInt(normalizedEnergy * 100)}%";
    }

    void UpdateStateUI(LaserTurret.TurretState state)
    {
        Color stateColor = Color.white;

        switch (state)
        {
            case LaserTurret.TurretState.Available:
                stateText.text = "READY";
                stateColor = Color.green;
                break;

            case LaserTurret.TurretState.Aiming:
                stateText.text = "AIMING";
                stateColor = Color.cyan;
                break;

            case LaserTurret.TurretState.Firing:
                stateText.text = "FIRING";
                stateColor = Color.red;
                break;

            case LaserTurret.TurretState.Recharging:
                stateText.text = "RECHARGING";
                stateColor = Color.yellow;
                break;
        }

        stateText.color = stateColor;
        energyFill.color = stateColor;
    }
}