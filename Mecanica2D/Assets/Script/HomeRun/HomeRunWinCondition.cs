using UnityEngine;

public class HomeRunWinCondition : MonoBehaviour
{
    [Header("Objetivo")]
    [SerializeField] private float requiredDistance = 50f;

    [Header("Pelota")]
    [SerializeField] private Rigidbody2D ball;
    [SerializeField] private float stopSpeed = 0.15f;
    [SerializeField] private float stopDuration = 1f;

    [Header("Sistema Arcade")]
    [SerializeField] private ArcadeVictory victory;

    private float startX;
    private float stoppedTimer;
    private bool launched;
    private bool finished;

    public void BeginLaunch()
    {
        startX = ball.position.x;
        stoppedTimer = 0f;
        launched = true;
        finished = false;
    }

    private void FixedUpdate()
    {
        if (!launched || finished || ball == null)
        {
            return;
        }

        float distance = Mathf.Abs(ball.position.x - startX);

        if (ball.linearVelocity.magnitude <= stopSpeed) //esperamos 1 segundo para confirmar si ya esta quieta la pelota
        {
            stoppedTimer += Time.fixedDeltaTime;

            if (stoppedTimer >= stopDuration)
            {
                FinishAttempt(distance);
            }
        }
        else
        {
            stoppedTimer = 0f;
        }
    }

    private void FinishAttempt(float distance)
    {
        finished = true;
        launched = false;

        if (distance >= requiredDistance)
        {
            victory.Win();
        }
        else
        {
            Debug.Log("No alcanzaste la distancia requerida.");
        }
    }
}
