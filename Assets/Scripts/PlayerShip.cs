using System;
using System.Collections;
using TMPro;
using Unity.Collections.Tests.CoreCLR.TestJobs;
using Unity.Tutorials.Editor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerShip : MonoBehaviour
{
    [Header("Internal Variables")]
    private float reloadTime = 0.25f;
    private float safeTime = 2f;
    private bool isSafe = false;
    private int lifes = 3;
    private int rotation = -90;
    private Vector2 rawMovement;
    private int bombs = 0;
    private int shootUpgradeLvL = 1;
    private bool upgradeChosen = false;

    [Header("GameManager Instance")]
    private GameManager GM;
    [SerializeField] private GameObject gameManager;
    
    [Header("Texts")]
    [SerializeField] private TextMeshProUGUI lifesText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI bombsText;
    
    [Header("Buttons")]
    [SerializeField] private Button bombButton;
    [SerializeField] private Button livesButton;
    [SerializeField] private Button upgradeShootButton;
    [SerializeField] private Button nextLvLButton;

    [Header("Ammunition Prefabs")]
    [SerializeField] float bulletSpeed = 10f;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject bombPrefab;

    [Header("Transforms")]
    [SerializeField] Transform bulletSpawnPointCenter;
    [SerializeField] Transform bulletSpawnPointLeft;
    [SerializeField] Transform bulletSpawnPointRight;
    [SerializeField] Transform SpawnPoint;

    [Header("Other Prefabs")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject PlayerSpaceShip;

    [Header("Actions")]
    [SerializeField] InputActionReference moveAction;
    [SerializeField] InputActionReference shotAction;
    [SerializeField] InputActionReference bombAction;

    [Header("Visual Effect")]
    [SerializeField] private GameObject explosionEffect;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    SpriteRenderer spriteRenderer;
    private void Awake()
    {
        spriteRenderer = PlayerSpaceShip.GetComponent<SpriteRenderer>();
        GM = gameManager.GetComponent<GameManager>();
    }
    private void OnEnable()
    {
        moveAction.action.Enable();
        shotAction.action.Enable();
        bombAction.action.Enable();

        moveAction.action.started += OnMove;
        moveAction.action.performed += OnMove;
        moveAction.action.canceled += OnMove;

        shotAction.action.started += OnShot;
        shotAction.action.performed += OnShot;
        shotAction.action.canceled += OnShot;

        bombAction.action.started += OnBomb;
        bombAction.action.performed += OnBomb;
        bombAction.action.canceled += OnBomb;

    }

    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        reloadTime += Time.deltaTime;
        if (isSafe)
        {
            safeTime -= Time.deltaTime;
            
            if (safeTime <= 0)
            {
                safeTime = 3f;
                isSafe = false;
            }
        }
        if (lifes <= 0)
        {
            Instantiate(explosionEffect, transform.position, transform.rotation);
            StartCoroutine(GM.ShowDefeatScreen());
            Destroy(gameObject);
        }
    }

    private void FixedUpdate()
    {
        
        transform.position += (Vector3)(rawMovement * 10f) * Time.deltaTime;
        transform.rotation = Quaternion.Euler(0, 0, rotation - 90);

        float XClamped = Mathf.Clamp(transform.position.x, -9.3f, 9.3f);
        float YClamped = Mathf.Clamp(transform.position.y, -4.25f, 4.25f);

        Vector3 newPosition = new Vector3(XClamped, YClamped, 0);

        transform.position = newPosition;
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        shotAction.action.Disable();
        bombAction.action.Disable();

        moveAction.action.started -= OnMove;
        moveAction.action.performed -= OnMove;
        moveAction.action.canceled -= OnMove;

        shotAction.action.started -= OnShot;
        shotAction.action.performed -= OnShot;
        shotAction.action.canceled -= OnShot;

        bombAction.action.started -= OnBomb;
        bombAction.action.performed -= OnBomb;
        bombAction.action.canceled -= OnBomb;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if((collision.CompareTag("EnemyShip") || collision.CompareTag("EnemyBullet") || collision.CompareTag("Boss")) && !isSafe)
        {
            lifes--;
            isSafe = true;
            StartCoroutine(Blink(0.2f));
            lifesText.text = "Lifes: " + lifes;
        }
    }

    private IEnumerator Blink( float interval){

        while (isSafe){
            spriteRenderer.enabled = !spriteRenderer.enabled;

            yield return new WaitForSeconds(interval);
        }

        spriteRenderer.enabled = true;
    }
    
    
    private void OnMove(InputAction.CallbackContext context)
    {
        rawMovement = context.ReadValue<Vector2>();
        if (rawMovement.y > 0)
            rotation = 0;
        else if (rawMovement.y < 0)
            rotation = 180;
        else if (rawMovement.x > 0)
            rotation = -90;
        else if (rawMovement.x < 0)
            rotation = 90;
    }
    private void OnShot(InputAction.CallbackContext context)
    {
        
        if (reloadTime >= 0.25f)
        {
            if(shootUpgradeLvL == 1){
                GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPointCenter.position, bulletSpawnPointCenter.rotation * Quaternion.Euler(0, 0, 90));
                bullet.GetComponent<Bullet>().startSpeed = new Vector2(transform.up.y * bulletSpeed * -1, transform.up.x * bulletSpeed);
            }
            else if(shootUpgradeLvL == 2)
            {
                GameObject bulletLeft = Instantiate(bulletPrefab, bulletSpawnPointLeft.position, bulletSpawnPointCenter.rotation * Quaternion.Euler(0, 0, 90));
                bulletLeft.GetComponent<Bullet>().startSpeed = new Vector2(transform.up.y * bulletSpeed * -1, transform.up.x * bulletSpeed);
                GameObject bulletRight = Instantiate(bulletPrefab, bulletSpawnPointRight.position, bulletSpawnPointCenter.rotation * Quaternion.Euler(0, 0, 90));
                bulletRight.GetComponent<Bullet>().startSpeed = new Vector2(transform.up.y * bulletSpeed * -1, transform.up.x * bulletSpeed);
            }
            else
            {
                GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPointCenter.position, bulletSpawnPointCenter.rotation * Quaternion.Euler(0, 0, 90));
                bullet.GetComponent<Bullet>().startSpeed = new Vector2(transform.up.y * bulletSpeed * -1, transform.up.x * bulletSpeed);
                GameObject bulletLeft = Instantiate(bulletPrefab, bulletSpawnPointLeft.position, bulletSpawnPointCenter.rotation * Quaternion.Euler(0, 0, 90));
                bulletLeft.GetComponent<Bullet>().startSpeed = new Vector2(transform.up.y * bulletSpeed * -1, transform.up.x * bulletSpeed);
                GameObject bulletRight = Instantiate(bulletPrefab, bulletSpawnPointRight.position, bulletSpawnPointCenter.rotation * Quaternion.Euler(0, 0, 90));
                bulletRight.GetComponent<Bullet>().startSpeed = new Vector2(transform.up.y * bulletSpeed * -1, transform.up.x * bulletSpeed);
            }
            reloadTime = 0f;
            
        }
    }
    private void OnBomb(InputAction.CallbackContext context)
    {
        if(reloadTime >= 0.25f && bombs>0){
            GameObject bomb = Instantiate(bombPrefab, bulletSpawnPointCenter.position, bulletSpawnPointCenter.rotation * Quaternion.Euler(0, 0, 90));
            bomb.GetComponent<Bomb>().startSpeed = new Vector2(transform.up.y * bulletSpeed * -1, transform.up.x * bulletSpeed);
            bombs--;
            bombsText.text = "Bombs: " + bombs;
        }
        reloadTime = 0f;
    }

    public void RestoreLifes()
    {
        if(!upgradeChosen){
            lifes += 3;
            lifesText.text = "Lifes: " + lifes;
            livesButton.gameObject.SetActive(false);
            upgradeChosen = true;
            StartCoroutine(ShowContinueButton());
        }
    }

    public void GetBombs()
    {
        if(!upgradeChosen){
            bombs += 5;
            bombsText.text = "Bombs: " + bombs;
            bombsText.gameObject.SetActive(true);
            bombButton.gameObject.SetActive(false);
            upgradeChosen = true;
            StartCoroutine(ShowContinueButton());
        }
    }

    public void UpgradeShots()
    {
        if(!upgradeChosen){
            shootUpgradeLvL++;
            upgradeShootButton.gameObject.SetActive(false);
            upgradeChosen = true;
            StartCoroutine(ShowContinueButton());
        }
    }

    private IEnumerator ShowContinueButton(){
        yield return new WaitForSeconds(0.25f);

        upgradeShootButton.gameObject.SetActive(false);
        bombButton.gameObject.SetActive(false);
        livesButton.gameObject.SetActive(false);

        yield return new WaitForSeconds(0.25f);
        upgradeChosen = false;
        nextLvLButton.gameObject.SetActive(true);
    }
}
