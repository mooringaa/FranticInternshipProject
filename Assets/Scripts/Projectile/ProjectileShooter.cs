using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour {
    public float projectileSpeed = 3;
    [SerializeField] private Projectile projectilePrefabClone;

    public AudioSource gunShot;
    [SerializeField] public float spawnTime = 1f; //timeframe variable

    private List<Projectile> _spawnedProjectiles = new();

    private IEnumerator _projectileSpawnRoutine;
    private Enemy _enemy;

    private EnemyManager _enemyManager;
    private Vector3 _targetPosition;
    public void Start()
    {
        SpawnBullet();
        _enemyManager = GetComponent<EnemyManager>();
    }
    
    public void SpawnBullet()  //Spawn object (Enemy) function
    {
        //var position = Vector3.Lerp(transform.position, _enemyManager.myTarget.transform.position, Time.deltaTime * projectileSpeed);

        //_targetPosition = _enemyManager.myTarget.gameObject.transform.position;
        var position = transform.position + transform.forward; 
        var rotation = transform.rotation; 
        var projectile = Instantiate(projectilePrefabClone, position + new Vector3(0,1.2f,0), rotation); 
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

    private void Update()
    {
        //_projectileShooter.CustomUpdate();
        
    }

}