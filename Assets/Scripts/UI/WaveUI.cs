using UnityEngine;
using TMPro;

public class WaveUI : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI enemyCountText;

    private void Start()
    {
        UpdateWaveUI(spawner.CurrentWave, spawner.TotalWaves);
        UpdateEnemyCountUI(spawner.AliveEnemyCount);
    }

    private void OnEnable()
    {
        spawner.OnEnemyCountChanged += UpdateEnemyCountUI;
        spawner.OnWaveChanged += UpdateWaveUI;

    }
    private void OnDisable()
    {
        spawner.OnEnemyCountChanged -= UpdateEnemyCountUI;
        spawner.OnWaveChanged -= UpdateWaveUI;
        
    }
    void UpdateWaveUI(int currentWave, int totalWave)
    {
        waveText.text = $"Wave: {currentWave} / {totalWave}";
    }

    void UpdateEnemyCountUI(int aliveEnemyCount)
    {
        enemyCountText.text = $"Enemies Alive: {aliveEnemyCount}";
    }


}