using UnityEngine;

public class PlayerControls : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private MonoBehaviour[] controlScripts;

    private void OnEnable()
    {
        gameManager.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        gameManager.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void Start()
    {
        HandleGameStateChanged(gameManager.CurrentState);
    }

    private void HandleGameStateChanged(GameManager.GameState state)
    {
        bool canControl = state == GameManager.GameState.Playing;

        foreach (MonoBehaviour script in controlScripts)
        {
            script.enabled = canControl;
        }
    }
}