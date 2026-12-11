using UnityEngine;
using UnityEngine.InputSystem;

public class Bomb : MonoBehaviour
{
    [Header("InternalVariables")]
    public Vector2 startSpeed = Vector2.up;
    public float accelerationRate = 0.01f;
    public Vector2 accelerationVector;
    
    [Header("VisualEffects")]
    [SerializeField] private GameObject explosionEffect;
    Rigidbody2D rb2D;
    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2D.linearVelocity = startSpeed;
        accelerationVector = new Vector2(accelerationRate, accelerationRate) * startSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        rb2D.linearVelocity += accelerationVector;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Boss"))
        {
            Destroy(gameObject);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Boss") || collision.CompareTag("Limit"))
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
            Destroy(gameObject);
        }
    }
}
