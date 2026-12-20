using UnityEngine;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI resultText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    private void Start()
    {
        HandleGameStateChanged(gameManager.CurrentState);
    }

    private void OnEnable()
    {
        gameManager.OnGameStateChanged += HandleGameStateChanged;
    }

    private void OnDisable()
    {
        
        gameManager.OnGameStateChanged -= HandleGameStateChanged;
    }

    private void HandleGameStateChanged(GameManager.GameState gameState)
    {
        if (gameState == GameManager.GameState.Playing)
        {
            gameOverPanel.SetActive(false);
            return;
        }

        gameOverPanel.SetActive(true);

        if (gameState == GameManager.GameState.Victory)
        {
            resultText.text = "VICTORY";
            descriptionText.text = "You successfully defended the castle!";
            resultText.color = Color.green;
        }
        else if (gameState == GameManager.GameState.Defeat)
        {
            resultText.text = "DEFEAT";
            descriptionText.text = "The castle has fallen.";
            resultText.color = Color.red;
        }
    }
}