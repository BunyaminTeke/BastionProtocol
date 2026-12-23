using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private Health castleHealth;

    public event Action<GameState> OnGameStateChanged;
    public GameState CurrentState => currentState;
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

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Time.timeScale = 0f;

        Debug.Log("Oyun Durumu: " + currentState);

        OnGameStateChanged?.Invoke(currentState);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene("MainMenu");
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

}
