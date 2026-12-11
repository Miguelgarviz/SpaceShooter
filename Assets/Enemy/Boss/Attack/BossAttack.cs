using System;
using System.Collections;
using UnityEngine;

public class BossAttack : MonoBehaviour
{
    [SerializeField] private AudioSource soundEffect;
    [SerializeField] private AudioClip electricSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        soundEffect = GetComponent<AudioSource>();
        StartCoroutine(ManageAttack());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private IEnumerator ManageAttack()
    {
        soundEffect.PlayOneShot(electricSound);
        yield return new WaitForSecondsRealtime(2.2f);
        soundEffect.Stop();
        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
