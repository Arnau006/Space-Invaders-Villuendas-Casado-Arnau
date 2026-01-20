using UnityEngine;

public class DisparoEnemigo : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float bulletSpeed = 1f;
    public float shootInterval = 1f;

    private float lastShootTime = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= lastShootTime + shootInterval)
        {
            ShootRandomEnemy();
            lastShootTime = Time.time;
        }
    }
    void ShootRandomEnemy()
    {
        Transform enemigos = GameObject.Find("Enemigos")?.transform;
        if (enemigos == null || enemigos.childCount == 0) return;

        
        int index = Random.Range(0, enemigos.childCount);
        Transform enemy = enemigos.GetChild(index);

        
        GameObject bullet = Instantiate(bulletPrefab, enemy.position, Quaternion.identity);

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        rb.AddForce(Vector2.down * bulletSpeed, ForceMode2D.Impulse);

        
        Destroy(bullet, 5f);
    }
}


