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

    [SerializeField] private float spawnRadiusMin = 10f;
    [SerializeField] private float spawnRadiusMax = 30f;

    private Transform _playerTransform;

    private int _baseWaveEnemyCount = 7; //First Wave Enemy Count
    private int _increasePerWave = 3; //Enemy Increase Count On Each Wave Completion
    private int _currentWave;
    private int _currentWaveMaxEnemies; //Max Enemy Count that will be spawned this wave 
    private int _enemiesSpawnedThisWave; //Enemy Count spawned this wave
    private IEnumerator _coroutine;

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
        // if (_enemiesSpawnedThisWave >= _currentWaveMaxEnemies  && //SOMETHING)
        // {
        //     //PROBLEM HERE: WAVE DOESNT END SINCE THERES NO REMOVAL (?) ON ENEMY CLASS WHEN DIE() METHOD WORKS
        //     Debug.Log($"Wave {_currentWave} cleared. Entering next phase...");
        //
        //     _currentWave++;
        //     _enemiesSpawnedThisWave = 0;
        //     enemySpawnInterval -= 0.5f;
        //
        //     Debug.Log($"Wave {_currentWave} starting. Incoming enemies: {_currentWaveMaxEnemies*6}");
        //     yield return new WaitForSeconds(5f);
        // }
        if (_enemiesSpawnedThisWave < _currentWaveMaxEnemies)
        {
            yield return new WaitForSeconds(enemySpawnInterval);
            SpawnEnemy();
            _enemiesSpawnedThisWave++;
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
        newEnemy.Initialize(_playerTransform);
        
        EnemySpawned?.Invoke(newEnemy);
    }
}