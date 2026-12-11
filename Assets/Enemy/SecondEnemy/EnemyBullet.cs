using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public Vector2 startSpeed = Vector2.up;
    Rigidbody2D rb2D;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }
    
    void Start()
    {
        rb2D.linearVelocity = startSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Limit") || collision.collider.CompareTag("EnemyBullet") || collision.collider.CompareTag("Bullet") || collision.collider.CompareTag("Bomb") || collision.collider.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
