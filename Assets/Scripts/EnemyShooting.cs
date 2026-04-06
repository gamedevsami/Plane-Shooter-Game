using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    //GameDev Sami
    //Declear variables here.
    [SerializeField] private GameObject enemyBullet;
    [SerializeField] private Transform spawnPoint1;
    [SerializeField] private Transform spawnPoint2;
    [SerializeField] private float bulletSpawnTime = 0.5f;
    [SerializeField] private GameObject flashes;

    [SerializeField] private GameObject Explosion;
    [SerializeField] private EnemyHealthbar healthbar;
    [SerializeField] private bool isEnemyAlive = true;

    [SerializeField] private GameObject damageEffect;

    


  
    void Start()
    {
        flashes.SetActive(false);
        StartCoroutine(Shoot());   
    }

    void Fire()
    {
        Instantiate(enemyBullet, spawnPoint1.position, Quaternion.identity);
        Instantiate(enemyBullet, spawnPoint2.position, Quaternion.identity); 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "PlayerBullet")
        {
            
            healthbar.TakeDamage(10f);
            Destroy(other.gameObject);
            GameObject Effect = Instantiate(damageEffect, other.gameObject.transform.position, Quaternion.identity);
            Destroy(Effect, 0.3f);
            if (healthbar.GetHealth() <= 0 && isEnemyAlive)
            {
                Destroy(gameObject);
                GameObject explosion = Instantiate(Explosion, transform.position, Quaternion.identity);
                Destroy(explosion, 0.5f);
                isEnemyAlive = false;
            }
        }
        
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
