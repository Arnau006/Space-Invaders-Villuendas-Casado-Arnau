using UnityEngine;
using UnityEngine.SceneManagement;

public class Explotan : MonoBehaviour
{
    public float speedIncrease = 0.01f;
    public int totalEnemies = 50;

    private ScoreManager scoreManager;

    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {

        Transform enemigos = GameObject.Find("Enemigos")?.transform;
        if (enemigos == null) return;


        foreach (Transform enemigo in enemigos.GetComponentsInChildren<Transform>())
        {
            if (collision.gameObject == enemigo.gameObject)
            {
                int points = 0;
                string enemyName = enemigo.gameObject.name.ToLower();

                if (enemyName.Contains("quinta fila") || enemyName.Contains("cuarta fila"))
                {
                    points = 10;
                }
                else if (enemyName.Contains("tercera fila") || enemyName.Contains("segunda fila"))
                {
                    points = 20;
                }
                else if (enemyName.Contains("primera fila"))
                {
                    points = 30;
                }

                if (scoreManager != null)
                {
                    scoreManager.AddPoints(points);
                }

                Destroy(enemigo.gameObject);
                Movimientoenemigos parentMovement = enemigos.GetComponent<Movimientoenemigos>();
                if (parentMovement != null)
                {
                    parentMovement.speed = 1f + (totalEnemies - enemigos.childCount) * speedIncrease;
                }
                Destroy(gameObject);
                return;
            }
        }
    }
}
  

