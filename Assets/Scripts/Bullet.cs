using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    //GameDev Sami
    //Declear variables here.
    [SerializeField] private float speed = 10f;
    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
        
    }
}
