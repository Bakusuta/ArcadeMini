using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ArcadeMenu : MonoBehaviour
{
    [System.Serializable] public class GameEntry
    {
        public string sceneName;
        public Button button;
        public TMP_Text statusText;
    }

    [SerializeField] private GameEntry[] games;

    private void Start()
    {
        refreshMenu();
    }

    public void refreshMenu()
    {
        for (int juegos = 0; juegos < games.Length; juegos++)
        {
            int numeroJuego = juegos;
            GameEntry game = games[juegos];

            //verificamos si ya sea completado o desbloqueado
            bool unlocked = ArcadeProgress.isUnlocked(numeroJuego);
            bool completed = ArcadeProgress.isCompleted(numeroJuego);

            game.button.interactable = unlocked;
            game.button.onClick.RemoveAllListeners();

            if (unlocked)
            {
                game.button.onClick.AddListener(() => OpenGame(numeroJuego));
            }

            if (game.statusText != null)
            {
                if (completed)
                {
                    game.statusText.text = "COMPLETADO";
                } 
                else if (!unlocked)
                {
                    game.statusText.text = "BLOQUEADO";
                }
            }
        }
    }

    public void OpenGame(int numeroJuego)
    {
        if (numeroJuego < 0 || numeroJuego >= games.Length || !ArcadeProgress.isUnlocked(numeroJuego))
        {
            return;
        }

        SceneManager.LoadScene(games[numeroJuego].sceneName);
    }

    public void resetAllProgress()
    {
        ArcadeProgress.resetProgress();
        refreshMenu();
    }
}
