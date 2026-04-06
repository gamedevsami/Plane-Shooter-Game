using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInputs : MonoBehaviour
{
    //GameDev Sami
    //Declear variables here.
    [SerializeField] private float speed = 10f;
    [SerializeField] private float padding = 0.8f;

    float minX;
    float maxX;
    float minY;
    float maxY;


    private void Start()
    {
        FindBoundries();
    }

    void FindBoundries()
    {
        Camera gameCamera = Camera.main;
        minX = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).x + padding;
        maxX = gameCamera.ViewportToWorldPoint(new Vector3(1, 0, 0)).x - padding;
        minY = gameCamera.ViewportToWorldPoint(new Vector3(0, 0, 0)).y + padding;
        maxY = gameCamera.ViewportToWorldPoint(new Vector3(0, 1, 0)).y - padding;

    }

    void Update()
    {
        float deltaX = Input.GetAxis("Horizontal");
        float deltaY = Input.GetAxis("Vertical");

        float newXpos = Mathf.Clamp(transform.position.x + deltaX * speed * Time.deltaTime,minX,maxX);
        float newYpos = Mathf.Clamp(transform.position.y + deltaY * speed * Time.deltaTime,minY,maxY);
        

        transform.position = new Vector3(newXpos, newYpos, transform.position.z);
        
    }
}
