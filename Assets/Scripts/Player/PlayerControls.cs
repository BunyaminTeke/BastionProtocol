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

    void HandleGameStateChanged(GameManager.GameState state)
    {
        SetControls(state == GameManager.GameState.Playing);
    }

    public void SetControls(bool canControl)
    {
        foreach (MonoBehaviour script in controlScripts)
        {
            script.enabled = canControl;
        }
    }

}