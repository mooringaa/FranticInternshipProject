using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour {
    [SerializeField] private float projectileSpeed;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Projectile projectilePrefabClone;

    [SerializeField] float spawnTime = 5f; //timeframe variable
    [SerializeField] private float tempCounter = 0f; //timeframe temp variable
    private void Start()
    {
        
    }

    private void SpawnBullet()  //Spawn object (Enemy) function
    {
        var position = transform.position + transform.forward; 
        var rotation = transform.rotation; 
        var projectile = Instantiate(projectilePrefabClone, position, rotation); 
        projectile.Fire(projectileSpeed, transform.forward);
        
    }
    private void Update()
    {
        if (tempCounter <= 0f)  //check if the counter equals 0
        {
            
            SpawnBullet();  //spawn the object
            tempCounter = spawnTime;  //reset the timer or cd

        }
        else
        {
            tempCounter -= (Time.deltaTime);
            //take down time 
        }
    }
}