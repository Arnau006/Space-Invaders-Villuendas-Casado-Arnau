using UnityEngine;

public class Explotanescudos : MonoBehaviour
{
    [Header("Shield Settings")]
    public int maxHealth = 15; 
    private int currentHealth;

    private Vector3 originalScale;

    private void Start()
    {
        currentHealth = maxHealth;
        originalScale = transform.localScale;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.gameObject.name.Contains("Disparo"))
        {
            
            Destroy(collision.gameObject);
           
            currentHealth--;

            float scaleFactor = Mathf.Max((float)currentHealth / maxHealth, 0f);
            transform.localScale = new Vector3(originalScale.x * scaleFactor, originalScale.y, originalScale.z);

            if (currentHealth <= 0)
            {
                Explode();
            }
        }
    }

    private void Explode()
    {
        
        transform.localScale = Vector3.zero;
        Destroy(gameObject);
    }
}

