using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private Health castleHealth;

    public enum GameState
    {
        Playing,
        Victory,
        Defeat
    }

    private GameState currentState = GameState.Playing;

    private void OnEnable()
    {
        spawner.OnAllWavesCompleted += HandleVictory;
        castleHealth.OnDeath += HandleDefeat;
    }

    private void OnDisable()
    {
        spawner.OnAllWavesCompleted -= HandleVictory;
        castleHealth.OnDeath -= HandleDefeat;
    }

    void HandleVictory()
    {
        ChangeState(GameState.Victory);
    }

    void HandleDefeat(Health health)
    {
        ChangeState(GameState.Defeat);
    }

    private void ChangeState(GameState newState)
    {
        if (currentState != GameState.Playing)
            return;

        currentState = newState;

        Debug.Log("Oyun Durumu: " + currentState);

        Time.timeScale = 0f;
    }

}
