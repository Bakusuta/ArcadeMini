using UnityEngine;

public class LeapDayGoal : MonoBehaviour
{
    [Header("Sistema Arcade")]
    [SerializeField] private ArcadeVictory arcadeVictory;

    private bool goalReached = false;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (!other.CompareTag("Player") || goalReached)
        {
            return;
        }

        goalReached = true;
        arcadeVictory.Win();
    }
}
