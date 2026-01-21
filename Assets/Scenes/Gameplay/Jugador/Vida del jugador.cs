using UnityEngine;
using TMPro;

public class Vidadeljugador : MonoBehaviour
{
    [Header("Player Settings")]
    public int maxLives = 3;
    public Vector2 respawnPosition = new Vector2(0f, -4f);

    [Header("UI")]
    public TextMeshProUGUI livesText;

    private int currentLives;

    private void Start()
    {
        currentLives = maxLives;
        UpdateLivesUI();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("Disparo enemigo"))
        {
            Destroy(collision.gameObject);
            LoseLife();
        }
    }

    private void LoseLife()
    {
        currentLives--;

        UpdateLivesUI();

        if (currentLives > 0)
        {
            transform.position = respawnPosition;
        }
        else
        {

            Destroy(gameObject);
        }
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "HP: " + currentLives.ToString();
        }
    }
    public void KillPlayer()
    {
        currentLives = 0;   
        UpdateLivesUI();        
        Destroy(gameObject);   
    }
}
