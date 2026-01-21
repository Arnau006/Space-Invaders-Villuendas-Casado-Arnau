using UnityEngine;

public class Movimientoenemigos : MonoBehaviour
{
    private Vector2[] positions = new Vector2[]
    {
        new Vector2(0.5f, 4.5f),
        new Vector2(0.5f, 2.5f),
        new Vector2(-15.5f, 2.5f),
        new Vector2(-15.5f, -2.5f),
    };
    public float speed = 1f;
    private int currentTarget = 0;
    private bool finishedPath = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (finishedPath) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            positions[currentTarget],
            speed * Time.deltaTime
        );


        if ((Vector2)transform.position == positions[currentTarget])
        {
            currentTarget++;


            if (currentTarget >= positions.Length)
            {
                finishedPath = true; 
            }
        }
    }
}
    
