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
    [SerializeField] private float enemySpawnInterval = 3f;

    [SerializeField] private float spawnRadiusMin = 30f;
    [SerializeField] private float spawnRadiusMax = 100f;

    private Transform _playerTransform;

    private int _baseWaveEnemyCount = 10; //First Wave Enemy Count
    private int _increasePerWave = 3; //Enemy Increase Count On Each Wave Completion
    private int _currentWave;
    private int _currentWaveMaxEnemies; //Max Enemy Count that will be spawned this wave 
    private int _enemiesSpawnedThisWave; //Enemy Count spawned this wave
    private IEnumerator _coroutine;
    
    public event Action<Enemy> EnemySpawned;

    public void Initialize(Transform playerTransform)
    {
        _playerTransform = playerTransform;
    }

    void Start()
    {
        _coroutine = SpawnEnemyLoop();
        StartCoroutine(_coroutine);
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

    private IEnumerator SpawnEnemyLoop()
    {
        // if (_enemiesSpawnedThisWave >= _currentWaveMaxEnemies)
        // {
        //     //PROBLEM HERE: WAVE DOESNT END SINCE THERES NO REMOVAL (?) ON ENEMY CLASS WHEN DIE() METHOD WORKS
        //     Debug.Log($"Wave {_currentWave} cleared. Entering next phase...");
        //     yield return new WaitForSeconds(1f);
        //
        //     _currentWave++;
        //     _enemiesSpawnedThisWave = 0;
        //     enemySpawnInterval -= 0.5f;
        //
        //     Debug.Log($"Wave {_currentWave} starting. Incoming enemies: {_currentWaveMaxEnemies}");
        // }
        // else //if (enemiesSpawnedThisWave < currentWaveMaxEnemies)
        // {

            SpawnEnemy();

            
            
            yield return new WaitForSeconds(enemySpawnInterval);

            
            _enemiesSpawnedThisWave++;
            
            _currentWaveMaxEnemies = _baseWaveEnemyCount + (_increasePerWave * (_currentWave - 1));
        //}
        //
        // else
        // {
        //     //Application.Quit();
        //     yield return new WaitForSeconds(enemySpawnInterval);
        //     yield return null;
        // }
    }


    public void SpawnEnemy()
    {
        var dir2D = Random.insideUnitCircle.normalized;
        var distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
        
        Vector3 spawnPosition = _playerTransform.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        //Debug.Log($"Before spawn total enemies: {spawnedEnemies.Count}");
        var newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{EnemyCount++}";
        
        newEnemy.Initialize(_playerTransform);
        
        EnemySpawned?.Invoke(newEnemy);
    }
}