using UnityEngine;

public class Hijostocandoescudos : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.transform.parent != null &&
            collision.transform.parent.name == "Escudos")
        {
            GameObject player = GameObject.Find("Jugador");
            if (player != null)
            {
                player.GetComponent<Vidadeljugador>().KillPlayer();
            }
        }
    }
}
