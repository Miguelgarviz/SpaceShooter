using UnityEngine;
using System;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

public class Enemy : MonoBehaviour
{
    [Header("Internal Variables")]
    public Vector2 startSpeed = Vector2.up;
    private Vector3 shipPosition;

    [Header("GameManager Instance")]
    private GameManager gameManager;

    [Header("Modificable Variables")]
    [SerializeField] private int scoreValue;
    [SerializeField] private float fireRate;
    [SerializeField] private bool canShoot;

    [Header("Prefabs")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject explosionEffect;
    private Rigidbody2D rb2D;

    private void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
        gameManager = FindAnyObjectByType<GameManager>();
        shipPosition = this.transform.position;
    }

    void Start()
    {
        rb2D.linearVelocity = startSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (canShoot)
        {
            StartCoroutine(Shoot());
        }
    }

    void FixedUpdate()
    {
        if(-11f >= transform.position.x)
        {
            Destroy(gameObject);
        }
        if(-6f >= transform.position.y || transform.position.y >= 6f)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator Shoot()
    {
        canShoot = false;
        
        Vector2 bulletSpeed = new Vector2(-5f, 0);
        Vector3 bulletSpawnPoint = shipPosition + new Vector3(1, 0, 0);
        int rotation = 180;

        if(shipPosition.y == 4 && shipPosition.x != 8)
        {
            bulletSpeed = new Vector2(0, -5f);
            bulletSpawnPoint = shipPosition + new Vector3(0, -1, 0);
            rotation = -90;
        }
        else if(shipPosition.y == -4 && shipPosition.x != 8)
        {
            bulletSpeed = new Vector2(0, 5f);
            bulletSpawnPoint = shipPosition + new Vector3(0, 1, 0);
            rotation = 90;
        }

        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint, Quaternion.Euler(0,0,rotation));
        bullet.GetComponent<EnemyBullet>().startSpeed = bulletSpeed;
        yield return new WaitForSeconds(fireRate);
        canShoot = true;

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Limit"))
        {
            Destroy(gameObject);
        }

        if(collision.collider.CompareTag("Bullet"))
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
            Destroy(gameObject);
            gameManager.AddScore(scoreValue);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player") || collision.CompareTag("Bomb"))
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
            Destroy(gameObject);
            gameManager.AddScore(scoreValue);
        }
        if(collision.CompareTag("Limit"))
        {
            Destroy(gameObject);
        }
    }

}
