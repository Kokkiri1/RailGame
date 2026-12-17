using UnityEngine;

public class EndPointTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        Debug.Log("Level Complete!");
        Time.timeScale = 0f; // Freezes the game
    }
}
