using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour {
    [SerializeField] public float projectileSpeed;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Projectile projectilePrefabClone;

    // public PlayerLevel _playerLevel;
    public AudioSource gunShot;
    [SerializeField] public float spawnTime = 1f; //timeframe variable
    [SerializeField] private float tempCounter = 0f; //timeframe temp variable

    private bool _canFire = true;
    private List<Projectile> _spawnedProjectiles = new();
    private void Start()
    {
        gunShot = GetComponent<AudioSource>();
        //_playerLevel = GetComponent<PlayerLevel>();
    }

    public void SpawnBullet()  //Spawn object (Enemy) function
    {
        var position = transform.position + transform.forward; 
        var rotation = transform.rotation; 
        var projectile = Instantiate(projectilePrefabClone, position + new Vector3(0,1.23f,0), rotation); 
        projectile.Fire(projectileSpeed, transform.forward);
        // if (_playerLevel.currentLevel >= 1)
        // {
        //     projectile.Fire(projectileSpeed, transform.forward);
        //     projectile.Fire(projectileSpeed, transform.right);
        //
        // }
        _spawnedProjectiles.Add(projectile);
        
    }
    private void Update()
    {
        // Fire related logic
        if (_canFire)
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

        

    }
}