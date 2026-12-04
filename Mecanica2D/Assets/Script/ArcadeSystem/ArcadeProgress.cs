using UnityEngine;

public class ArcadeProgress : MonoBehaviour
{
    private const string UnlockKey = "ArcadeUnlocked";
    private const string WinKey = "ArcadeWin";

    public const int TotalGames = 4;

    public static bool isUnlocked(int gameIndex)
    {
        if (gameIndex == 0) //El primer juego siempre estara disponible
        {
            return true;
        }

        int unlocked = PlayerPrefs.GetInt(UnlockKey, 0);
        return gameIndex <= unlocked;
    }

    public static bool isCompleted(int gameIndex)
    {
        return PlayerPrefs.GetInt(WinKey + gameIndex, 0) == 1;
    }

    public static void completeGame(int gameIndex)
    {
        if (gameIndex < 0 || gameIndex >= TotalGames || !isUnlocked(gameIndex))
        {
            return;
        }

        PlayerPrefs.SetInt(WinKey + gameIndex, 1);
        int current = PlayerPrefs.GetInt(UnlockKey, 0);
        int next = Mathf.Min(gameIndex + 1, TotalGames - 1);

        if (next > current)
        {
            PlayerPrefs.SetInt(UnlockKey, next);
        }

        PlayerPrefs.Save();
    }

    public static void resetProgress() //eliminamos las claves desbloqueadas y ganadas para empezar desde 0
    {
        PlayerPrefs.DeleteKey(UnlockKey);

        for (int i = 0; i < TotalGames; i++)
        {
            PlayerPrefs.DeleteKey(WinKey + i);
        }

        PlayerPrefs.Save();
    }
}
