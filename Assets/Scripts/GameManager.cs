using System.Collections;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    [Header("Internal Variables")]
    private int score = 0;
    private int level = 1;
    private bool isGameOver = false;
    private bool lvlCompleted = false;
    private bool isInInterLvL = false;
    private bool bossSpawned = false;
    private LayerMask enemyLayer;
    
    [Header("Visual Elements")]
    private GameObject spaceStation;
    [SerializeField] private Image bossWarningText;
    [SerializeField] private TextMeshProUGUI instructionText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI lvlText;
    [SerializeField] private TextMeshProUGUI victoryTitle;
    [SerializeField] private TextMeshProUGUI defeatTitle;
    [SerializeField] private GameObject warningSignal;

    [Header("Prefabs")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameObject secondEnemyPrefab;
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private GameObject spaceStationPrefab;
    [SerializeField] private Transform[] spawnBasePoints;
    [SerializeField] private Transform[] spawnSecondPoints;
    

    [Header("Buttons and Interactuable Elements")]
    [SerializeField] private Button bombButton;
    [SerializeField] private Button livesButton;
    [SerializeField] private Button upgradeShootButton;
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthBarValue;
    [SerializeField] private Button nextLvLButton;

    [Header("Animated and Sound Effects")]
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private AudioClip victorySoundEffect;
    [SerializeField] private AudioClip defeatSoundEffect;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        enemyLayer = LayerMask.GetMask("Enemy");
        healthBar.maxValue = 300;
        healthBar.value = 300;
    }
    void Start()
    {
        StartCoroutine(SpawnEnemyRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator SpawnEnemyRoutine()
    {
        yield return new WaitForSeconds(1.5f);
        instructionText.gameObject.SetActive(false);
        while(!isGameOver)
        {
            if(isInInterLvL){
                isInInterLvL = false;
                StartCoroutine(ShowLvlCompleted(level));
                lvlCompleted = true;
                //SpawnSecondEnemy();
                yield return new WaitForSeconds(0.5f);
            }

            if(!lvlCompleted && level == 1){
                if(score >= 1500){
                    isInInterLvL = true;
                    continue;
                }
                float random = UnityEngine.Random.Range(0.5f, 1f);
                SpawnEnemy(enemyPrefab, spawnBasePoints[UnityEngine.Random.Range(0, 3)].position, Quaternion.Euler(0,0,0));
                yield return new WaitForSeconds(random);
                SpawnEnemy(enemyPrefab, spawnBasePoints[UnityEngine.Random.Range(0, 3)].position, Quaternion.Euler(0,0,0));
                yield return new WaitForSeconds(random);
                SpawnEnemy(enemyPrefab, spawnBasePoints[UnityEngine.Random.Range(0, 3)].position, Quaternion.Euler(0,0,0));
                yield return new WaitForSeconds(random);
            }else if(!lvlCompleted && level == 2){
                if(score >= 5000) 
                {
                    isInInterLvL = true;
                    continue;
                }
                float random = UnityEngine.Random.Range(0.5f, 1f);
                int spawnSelected = UnityEngine.Random.Range(0, 3);
                SpawnSecondEnemy();
                yield return new WaitForSeconds(random);
                SpawnEnemy(enemyPrefab, spawnBasePoints[spawnSelected].position, Quaternion.Euler(0,0,0));
                SpawnEnemy(enemyPrefab, spawnBasePoints[(spawnSelected + 1)%spawnBasePoints.Length].position, Quaternion.Euler(0,0,0));
                yield return new WaitForSeconds(random);
            }
            else if(!lvlCompleted && level == 3 && !bossSpawned)
            {
                yield return new WaitForSeconds(1f);
                bossWarningText.gameObject.SetActive(true);
                yield return new WaitForSeconds(1.5f);
                bossWarningText.gameObject.SetActive(false);
                Instantiate(warningSignal, spawnSecondPoints[2].position, spawnSecondPoints[2].rotation);
                yield return new WaitForSeconds(1f);
                SpawnBoss();
                yield return new WaitForSeconds(0.5f);
                healthBar.gameObject.SetActive(true);
            }
            else
            {
                //ShowLvlCompleted(level);
                yield return new WaitForSeconds(0.5f);
            }
        }
        yield return new WaitForSeconds(3f);
        UnityEditor.EditorApplication.isPlaying = false;
        
    }
    private void RemoveAllEnemies(){
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("EnemyShip");
        GameObject[] enemyBullets = GameObject.FindGameObjectsWithTag("EnemyBullet");
        foreach(GameObject enemy in enemies)
        {
            Instantiate(explosionEffect, enemy.transform.position, enemy.transform.rotation);
            Destroy(enemy);
        }
        foreach(GameObject bullet in enemyBullets)
        {
            Destroy(bullet);
        }
    }

    private void SpawnEnemy(GameObject enemyPrefab, Vector3 spawnPosition, Quaternion rotation)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(spawnPosition, 0.3f, enemyLayer);
        bool occupied = false;
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("EnemyShip"))
            {
                occupied = true;
                break;
            }
        }
        if (!occupied)
        {
            Instantiate(enemyPrefab, spawnPosition, rotation);
        }
    }

    private void SpawnSecondEnemy()
    {
        int random = UnityEngine.Random.Range(0, 3);
        Transform spawnPoint = spawnSecondPoints[random];
        switch (random)
        {
            case 0:
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position + new Vector3(-5, 0, 0), Quaternion.Euler(0,0,90));
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position, Quaternion.Euler(0,0,90));
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position + new Vector3(5, 0, 0), Quaternion.Euler(0,0,90));
                break;
            case 1:
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position + new Vector3(-5, 0, 0), Quaternion.Euler(0,0,-90));
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position, Quaternion.Euler(0,0,-90));
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position + new Vector3(5, 0, 0), Quaternion.Euler(0,0,-90));
                break;
            default:
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position + new Vector3(0, -3, 0), Quaternion.Euler(0,0,0));
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position, Quaternion.Euler(0,0,0));
                SpawnEnemy(secondEnemyPrefab, spawnPoint.position + new Vector3(0, 3, 0), Quaternion.Euler(0,0,0));
                break;
        }
        
    }

    private void SpawnBoss()
    {
        bossSpawned = true;
        SpawnEnemy(bossPrefab, spawnSecondPoints[2].position, Quaternion.Euler(0,0,0));
    }
    private IEnumerator ShowLvlCompleted(int lvl)
    {
        RemoveAllEnemies();
        lvlCompleted = true;
        level++;
        lvlText.text = "Level " + lvl + " Completed";
        spaceStation = Instantiate(spaceStationPrefab, transform.position, transform.rotation);

        yield return new WaitForSeconds(1f);

        lvlText.gameObject.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        bombButton.gameObject.SetActive(true);
        livesButton.gameObject.SetActive(true);
        upgradeShootButton.gameObject.SetActive(true);
    }


    public void GoToNextLvL()
    {
        StartCoroutine(PrepareNextLvL());
    }

    //Son dos metodos para que se pueda usar una corutina con un boton
    private IEnumerator PrepareNextLvL()
    {
        Destroy(spaceStation);
        lvlText.gameObject.SetActive(false);
        
        yield return new WaitForSeconds(0.5f);

        lvlCompleted = false;
        isInInterLvL = false;
        nextLvLButton.gameObject.SetActive(false);
    }
    public void AddScore(int points)
    {
        score += points;
        scoreText.text = "Score: " + score;
    }

    public void UpdateBossHealthBar(int damage)
    {
        float currentHealth = healthBar.value - damage;
        if(currentHealth < 0)
        {
            currentHealth = 0;
            healthBar.gameObject.SetActive(false);
        }

        healthBar.value = currentHealth;

        healthBarValue.text = "" + currentHealth;
        
    }

    public IEnumerator ShowVictoryScreen()
    {
        AudioSource.PlayClipAtPoint(victorySoundEffect, transform.position);
        victoryTitle.gameObject.SetActive(true);
        isGameOver = true;
        yield return new WaitForSeconds(0.5f);
    }

    public IEnumerator ShowDefeatScreen()
    {
        AudioSource.PlayClipAtPoint(defeatSoundEffect, transform.position);
        defeatTitle.gameObject.SetActive(true);
        isGameOver = true;
        yield return new WaitForSeconds(0.1f);
    }
    
}
