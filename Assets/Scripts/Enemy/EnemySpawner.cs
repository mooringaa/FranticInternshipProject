using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    public static int EnemyCount = 1;

    [SerializeField] private Enemy enemyPrefab;
    private float enemySpawnInterval = 2f;

    private float spawnRadiusMin = 30f;
    private float spawnRadiusMax = 50f;

    private Transform _playerTransform;

    private int _baseWaveEnemyCount = 300; //First Wave Enemy Count
    private int _increasePerWave = 3; //Enemy Increase Count On Each Wave Completion
    private int _currentWave;
    private int _currentWaveMaxEnemies; //Max Enemy Count that will be spawned this wave 
    private int _enemiesSpawnedThisWave; //Enemy Count spawned this wave
    private IEnumerator _coroutine;

    
    public List<GameObject> enemies;
    public event Action<Enemy> EnemySpawned;

    
    void Start()
    {
        SpawnEnemy();
    }
    public void Initialize(Transform playerTransform)
    {
        _playerTransform = playerTransform;
        Activate();
    }


    public void Activate()
    {
        _currentWave = 1;
        _enemiesSpawnedThisWave = 0;
        _currentWaveMaxEnemies = _baseWaveEnemyCount;
    }

    public void Deactivate()
    {
        StopCoroutine(SpawnEnemyLoop());
    }

    public IEnumerator SpawnEnemyLoop()
    {
        if (enemies.Count <= _currentWaveMaxEnemies && enemies.Count >= 0)
        {
            yield return new WaitForSeconds(enemySpawnInterval);
            _currentWaveMaxEnemies = _baseWaveEnemyCount + (_increasePerWave * (_currentWave - 1));
            SpawnEnemy();
        }
        else if (enemies.Count == 0)
        {
            Debug.Log("Wave cleared. Entering to next wave...");
            yield return new WaitForSeconds(7);
            SpawnEnemy();
            _enemiesSpawnedThisWave = 0;
            _currentWave++;
            _currentWaveMaxEnemies = _baseWaveEnemyCount + (_increasePerWave * (_currentWave - 1));
        }
        else
        {
            yield return null;
            Deactivate();
        }
    }
    
    public void SpawnEnemy()
    {
        StartCoroutine(SpawnEnemyLoop());
        
        var dir2D = Random.insideUnitCircle.normalized;
        var distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
        
        Vector3 spawnPosition = _playerTransform.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        //Debug.Log($"Before spawn total enemies: {spawnedEnemies.Count}");
        var newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{EnemyCount++}";
        newEnemy.transform.SetParent(transform);
        enemies.Add(newEnemy.gameObject);
        _enemiesSpawnedThisWave++;
        newEnemy.Initialize(_playerTransform);
        _enemiesSpawnedThisWave+=3;
        
        EnemySpawned?.Invoke(newEnemy);
    }


}