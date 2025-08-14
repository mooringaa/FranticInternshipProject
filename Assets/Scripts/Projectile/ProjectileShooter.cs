using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour {
    [SerializeField] public float projectileSpeed;
    [SerializeField] private Projectile projectilePrefabClone;

    public AudioSource gunShot;
    [SerializeField] public float spawnTime = 1f; //timeframe variable

    private List<Projectile> _spawnedProjectiles = new();

    private IEnumerator _projectileSpawnRoutine;

    public void Start()
    {
        SpawnBullet();
    }
    
    private void SpawnBullet()  //Spawn object (Enemy) function
    {

        var position = transform.position + transform.forward; 
        var rotation = transform.rotation; 
        var projectile = Instantiate(projectilePrefabClone, position + new Vector3(0,1.23f,0), rotation); 
        projectile.Fire(projectileSpeed, transform.forward);
        _spawnedProjectiles.Add(projectile);
        StartCoroutine(_projectileSpawnLoop());

        // OnProjectileSpawned(projectile);
    }

    private IEnumerator _projectileSpawnLoop()
    {
        yield return new WaitForSeconds(spawnTime);
        SpawnBullet();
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
