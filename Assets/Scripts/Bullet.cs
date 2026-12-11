using UnityEngine;
using UnityEngine.InputSystem;

public class Bullet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector2 startSpeed = Vector2.up;
    public float accelerationRate = 0.01f;
    public Vector2 accelerationVector;
    Rigidbody2D rb2D;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        rb2D.linearVelocity = startSpeed;
        accelerationVector = new Vector2(accelerationRate, accelerationRate) * startSpeed;
    }

    void Update()
    {
        rb2D.linearVelocity += accelerationVector;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Limit") 
            || collision.collider.CompareTag("EnemyShip") 
            || collision.collider.CompareTag("EnemyBullet") 
            || collision.collider.CompareTag("Boss"))
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boss"))
        {
            Destroy(gameObject);
        }
    }
}
