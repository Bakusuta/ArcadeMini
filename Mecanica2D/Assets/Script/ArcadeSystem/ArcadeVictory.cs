using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArcadeVictory : MonoBehaviour
{
    [Header("Identificador del juego")]
    [SerializeField] private int gameIdentifier;

    [Header("Interfaz")]
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private TMP_Text victoryText;

    [Header("Escenas")]
    [SerializeField] private string menuScene = "ArcadeMainMenu";

    private bool hasWon;

    private void Start()
    {
        hasWon = false;
        victoryPanel.SetActive(false);
    }

    public void Win()
    {
        if (hasWon)
        {
            return;
        }

        hasWon = true;

        ArcadeProgress.completeGame(gameIdentifier);

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }

        if (victoryText != null)
        {
            victoryText.text = gameIdentifier < ArcadeProgress.TotalGames - 1 ? "Nuevo juego desbloqueado" : "completaste los 4 retos";
        }
    }

    public void ReturnToMenu()
    {
        SceneManager.LoadScene(menuScene);
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
