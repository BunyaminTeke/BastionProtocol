using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private EnemyMovement enemyPrefab;
    [SerializeField] private Transform castleTarget;
    [SerializeField] private Health castleHealth;


    [SerializeField] private Transform[] spawnPoints;


    [Header("Wave Settings")]
    [SerializeField] private int enemiesPerWave = 5;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private int totalWaves = 5;
    [SerializeField] private int enemyIncreasePerWave = 3;
    [SerializeField] private float timeBetweenWaves = 10f;
    private int currentWave = 0;
    private List<Health> aliveEnemies = new List<Health>();


    private int remainingCountdown;
    public int RemainingCountdown => remainingCountdown;
    public int AliveEnemyCount => aliveEnemies.Count;
    public int CurrentWave => currentWave;
    public int TotalWaves => totalWaves;
    public event Action OnAllWavesCompleted;
    public event Action<int, int> OnWaveChanged;
    public event Action<int> OnEnemyCountChanged;
    public event Action<int> OnCountDownChanged;
    public event Action OnWaveCompleted;
    void Awake()
    {
        StartCoroutine(GameLoop());
    }

    void SpawnEnemy()
    {

        Transform spawnPoint = spawnPoints[
            UnityEngine.Random.Range(0, spawnPoints.Length)
        ];

        EnemyMovement enemy = Instantiate(
            enemyPrefab,
            spawnPoint.position + Vector3.up,
            Quaternion.identity
        );

        enemy.Initialize(castleTarget, castleHealth);

        Health enemyHealth = enemy.GetComponent<Health>();
        aliveEnemies.Add(enemyHealth);

        OnEnemyCountChanged?.Invoke(aliveEnemies.Count);

        enemyHealth.OnDeath += HandleEnemyDeath;

    }

    private void HandleEnemyDeath(Health deadHealth)
    {
        deadHealth.OnDeath -= HandleEnemyDeath;
        aliveEnemies.Remove(deadHealth);

        OnEnemyCountChanged?.Invoke(aliveEnemies.Count);
        
        Destroy(deadHealth.gameObject, 2f);

    }
    private IEnumerator SpawnWave()
    {
        for (int i = 0; i < enemiesPerWave; i++)
        {
            SpawnEnemy();
            
            if (i < enemiesPerWave - 1)
            {
                yield return new WaitForSeconds(spawnInterval);
            }
        }
    }

    private IEnumerator GameLoop()
    {
        for (int i = 0; i < totalWaves; i++)
        {
            yield return StartCoroutine(WaveCountDown());

            currentWave = i + 1;
            OnWaveChanged?.Invoke(currentWave, totalWaves);

            yield return StartCoroutine(SpawnWave());

            yield return new WaitUntil(() => aliveEnemies.Count == 0);

            if (currentWave < totalWaves)
            {
                OnWaveCompleted?.Invoke();
            }

            enemiesPerWave += enemyIncreasePerWave;
        }

        yield return new WaitForSeconds(2f);

        OnAllWavesCompleted?.Invoke();
    }

    private IEnumerator WaveCountDown()
    {
        for (int i = (int)timeBetweenWaves; i > 0; i--)
        {
            remainingCountdown = i;

            OnCountDownChanged?.Invoke(remainingCountdown);

            yield return new WaitForSeconds(1f);
        }

        remainingCountdown = 0;

        OnCountDownChanged?.Invoke(remainingCountdown);
    }
}
