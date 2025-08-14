using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour {
    [SerializeField] public float projectileSpeed;
    [SerializeField] private Projectile projectilePrefabClone;

    private EnemyManager _enemyManager;
    public AudioSource gunShot;
    [SerializeField] public float spawnTime = 1f; //timeframe variable
    [SerializeField] private float tempCounter = 0f; //timeframe temp variable

    private List<Projectile> _spawnedProjectiles = new();

    

    public void Initialize()
    {
    }
    
    private void SpawnBullet()  //Spawn object (Enemy) function
    {
        var position = transform.position + transform.forward; 
        var rotation = transform.rotation; 
        var projectile = Instantiate(projectilePrefabClone, position + new Vector3(0,1.23f,0), rotation); 
        projectile.Fire(projectileSpeed, transform.forward);
        _spawnedProjectiles.Add(projectile);
        // OnProjectileSpawned(projectile);

    }


    public void CustomUpdate()
    {
        if (tempCounter <= 0f)  //check if the counter equals 0
        {
            gunShot.Play();
            SpawnBullet();  //spawn the object
            
            //Debug.Log("Total shots: "+ _spawnedProjectiles.Count);
            tempCounter = spawnTime;  //reset the timer or cd
        }
        else
        {
            tempCounter -= (Time.deltaTime);
            //take down time 
        }
    }
    
    // private void OnProjectileSpawned(Projectile projectile)
    // {
    //     projectile.ProjectileHitEnemy += OnProjectileHitEnemy;
    // }
    //
    // public void OnProjectileHitEnemy(Enemy enemy, Projectile projectile)
    // {
    //     projectile.ProjectileHitEnemy -= OnProjectileHitEnemy;
    //     enemy.Die();
    //     Destroy(projectile.gameObject);
    // }
}
