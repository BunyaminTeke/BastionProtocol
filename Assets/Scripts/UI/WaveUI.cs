using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI enemyCountText;
    [SerializeField] private TextMeshProUGUI countDownText;

    private void Start()
    {
        UpdateWaveUI(spawner.CurrentWave, spawner.TotalWaves);
        UpdateEnemyCountUI(spawner.AliveEnemyCount);
        UpdateCountdownUI(spawner.RemainingCountdown);
    }

    private void OnEnable()
    {
        spawner.OnEnemyCountChanged += UpdateEnemyCountUI;
        spawner.OnWaveChanged += UpdateWaveUI;
        spawner.OnCountDownChanged += UpdateCountdownUI;

    }
    private void OnDisable()
    {
        spawner.OnEnemyCountChanged -= UpdateEnemyCountUI;
        spawner.OnWaveChanged -= UpdateWaveUI;
        spawner.OnCountDownChanged -= UpdateCountdownUI;
        
    }
    void UpdateWaveUI(int currentWave, int totalWave)
    {
        waveText.text = $"Wave: {currentWave} / {totalWave}";
    }

    void UpdateEnemyCountUI(int aliveEnemyCount)
    {
        enemyCountText.text = $"Enemies Alive: {aliveEnemyCount}";
    }

    void UpdateCountdownUI(int remainingTime)
    {

        countDownText.enabled = true;

        if (remainingTime == 0)
            countDownText.enabled = false;

        countDownText.text = $"Next Wave In: {remainingTime}s";
    }
}