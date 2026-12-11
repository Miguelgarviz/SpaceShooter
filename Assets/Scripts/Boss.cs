using System.Collections;
using System.Linq;
using UnityEngine;
using System;
using System.Collections.Generic;
using TMPro;

public class Boss : MonoBehaviour
{
    [Header("Internal Variables")]
    private int currentHealth;
    // el número 2 es porque es la 2º posición, que coincide con el spawn de la derecha del todo (8,0,0)
    private int actualLocation = 2;
    private Vector3[] movementPoints = new Vector3[4];
    private int rotation = 0;
    [Header("GameManagerInstance")]
    private GameManager gameManager;
    
    [Header("Modificable Variables")]
    [SerializeField] private int maxHealth;
    [SerializeField] private float timeBeforeTeleport;

    [Header("Prefabs and Visual Effects")]
    [SerializeField] private GameObject attackPrefab;
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private GameObject portalEffect;
    [SerializeField] private GameObject warningEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        movementPoints[0]=new Vector3(0,4,0);
        movementPoints[1]=new Vector3(0,-4,0);
        movementPoints[2]=new Vector3(8,0,0);
        movementPoints[3]=new Vector3(-8,0,0);
    }
    void Start()
    {
        currentHealth = maxHealth;

        gameManager = FindAnyObjectByType<GameManager>();

        StartCoroutine(BossRutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private IEnumerator BossRutine()
    {
        while (currentHealth > 0)
        {
            yield return new WaitForSeconds(1f);
            BossAttack();

            yield return new WaitForSeconds(2f);
            BossAttack();

            yield return new WaitForSeconds(1.5f);
            Vector3 nextTeleportLoc = GetTeleportLocation();
            Instantiate(portalEffect, transform.position, transform.rotation);
            yield return new WaitForSeconds(1f);
            Instantiate(warningEffect, nextTeleportLoc, Quaternion.Euler(0,0,0));
            yield return new WaitForSeconds(3f); 
            
            transform.position = nextTeleportLoc;
            transform.rotation = Quaternion.Euler(0,0,rotation);
            
            yield return new WaitForSeconds(1f);
            
        }
        Instantiate(explosionEffect, transform.position , transform.rotation);
        yield return new WaitForSeconds(0.3f);
        Instantiate(explosionEffect, transform.position + new Vector3(1f,0,0), transform.rotation);
        yield return new WaitForSeconds(0.3f);
        Instantiate(explosionEffect, transform.position + new Vector3(0,0.5f,0), transform.rotation);
        yield return new WaitForSeconds(0.3f);
        Instantiate(explosionEffect, transform.position + new Vector3(-0.7f,0,0), transform.rotation);
        yield return new WaitForSeconds(0.3f);
        Instantiate(explosionEffect, transform.position + new Vector3(0,-0.2f,0), transform.rotation);
        yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
        StartCoroutine(gameManager.ShowVictoryScreen());
    }

    private Vector3 GetTeleportLocation()
    {

        int random = UnityEngine.Random.Range(0, 4);
        while(random == actualLocation)
        {
            random = UnityEngine.Random.Range(0, 4);    
        }
        switch (random)
        {
            case 0:
                rotation = 90;
                break;
            case 1:
                rotation = -90;
                break;
            case 2:
                rotation = 0;
                break;
            case 3:
                rotation = 180;
                break;
        }
        actualLocation = random;
        return movementPoints[random];
    }

    private void BossAttack()
    {
        if(actualLocation <=2){
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 180));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 225));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 135));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 90));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 270));
        }
        else{
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 90));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 180));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 202.5f));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 157.5f));
            Instantiate(attackPrefab, transform.position, Quaternion.Euler(0,0,rotation + 270));
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            int damage = 1;
            gameManager.UpdateBossHealthBar(damage);
            currentHealth-=damage;
        }
        else if(collision.CompareTag("Bullet"))
        {
            int damage = 3;
            Instantiate(explosionEffect, collision.transform.position , transform.rotation);
            gameManager.UpdateBossHealthBar(damage);
            currentHealth-=damage;
        }
        else if(collision.CompareTag("Bomb"))
        {
            int damage = 15;
            gameManager.UpdateBossHealthBar(damage);
            currentHealth-=damage;
        }
    }
}
