using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shooting : MonoBehaviour
{
    //GameDev Sami
    //Declear variables here.
    public GameObject playerBullet;
    [SerializeField] private Transform spawnPoint1;
    [SerializeField] private Transform spawnPoint2;
    [SerializeField] private float bulletSpawnTime = 0.5f;
    [SerializeField] private GameObject flashes;

    [SerializeField] private GameObject Explosion;
    [SerializeField] private PlayerHealthbar healthbar;
    [SerializeField] private bool isPlayerAlive = true;

    [SerializeField] private GameObject damageEffect;



    private void Start()
    {
        flashes.SetActive(false);
        StartCoroutine(Shoot());
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "EnemyBullet")
        {
            
            healthbar.TakeDamage(10f);
            Destroy(other.gameObject);
            GameObject Effect = Instantiate(damageEffect, other.gameObject.transform.position, Quaternion.identity);
            Destroy(Effect, 0.3f);
            if (healthbar.GetHealth() <= 0 && isPlayerAlive)
            {
                Destroy(gameObject);
                GameObject explosion = Instantiate(Explosion, transform.position, Quaternion.identity);
                Destroy(explosion, 0.5f);
                isPlayerAlive = false;
            }
        }
        
    }
    
    
    void Fire()
    {
        Instantiate(playerBullet, spawnPoint1.position, Quaternion.identity);
        Instantiate(playerBullet, spawnPoint2.position, Quaternion.identity);
    }
    IEnumerator Shoot()
    {
        while (true)
        {
        yield return new WaitForSeconds(bulletSpawnTime);
        Fire();
        flashes.SetActive(true);
        yield return new WaitForSeconds(0.04f);
        flashes.SetActive(false);

        }
         
    }
}
