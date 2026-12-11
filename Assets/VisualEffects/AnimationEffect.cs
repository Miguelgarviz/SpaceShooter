using System;
using System.Collections;
using UnityEngine;

public class AnimationEffect : MonoBehaviour
{
    [SerializeField] private float waitTime;
    [SerializeField] private AudioClip soundEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(EndExplosion());
    }

    private IEnumerator EndExplosion()
    {
        if(soundEffect) AudioSource.PlayClipAtPoint(soundEffect, transform.position);
        yield return new WaitForSeconds(waitTime);
        Destroy(gameObject);
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
