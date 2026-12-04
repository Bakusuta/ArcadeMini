using TMPro;
using UnityEngine;

public class GolfGoal : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject victoryPanel;

    private void Start()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }
    }


    private void Update()
    {
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
        {
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(false);
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        GolfBallController ball = other.GetComponent<GolfBallController>();

        if (ball == null)
        {
            return;
        }

        ball.Win();
    }
}
