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

    private int _increasePerWave = 3; //Enemy Increase Count On Each Wave Completion
    private int _currentWave;
    private int _currentWaveMaxEnemies; //Max Enemy Count that will be spawned this wave 
    private int _enemiesSpawnedThisWave; //Enemy Count spawned this wave
    private int _oldWaveMaxEnemies;
    private IEnumerator _coroutine;

    
    public List<GameObject> enemies;
    public event Action<Enemy> EnemySpawned;

    
    void Start()
    {

        _oldWaveMaxEnemies = 12;
        SpawnEnemy();
    }
    public void Initialize(Transform playerTransform)
    {
        _playerTransform = playerTransform;
    }


    public void Activate()
    {
        _currentWave = 1;
        _enemiesSpawnedThisWave = 0;
        _currentWaveMaxEnemies = _oldWaveMaxEnemies;
    }

    public void Deactivate()
    {
        StopCoroutine(SpawnEnemyLoop());
    }

    public IEnumerator SpawnEnemyLoop()
    {
        if (_enemiesSpawnedThisWave <= _currentWaveMaxEnemies)
        {
            yield return new WaitForSeconds(enemySpawnInterval);
            SpawnEnemy();
        }
        else if (_enemiesSpawnedThisWave>=_currentWaveMaxEnemies)
        {
            Debug.Log("Wave cleared. Entering to next wave...");
            _enemiesSpawnedThisWave = 0;
            _currentWave++;
            _oldWaveMaxEnemies = _currentWaveMaxEnemies;
            _currentWaveMaxEnemies = _oldWaveMaxEnemies + (_increasePerWave * (_currentWave - 1));

        
            yield return new WaitForSeconds(7);
            SpawnEnemy();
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
        var newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{EnemyCount++}";
        newEnemy.transform.SetParent(transform);
        enemies.Add(newEnemy.gameObject);
        Debug.Log($"Enemies spawned this wave {_enemiesSpawnedThisWave}");
        Debug.Log($"Current wave max enemies {_currentWaveMaxEnemies}");
        newEnemy.Initialize(_playerTransform);
        _enemiesSpawnedThisWave+=3;

        EnemySpawned?.Invoke(newEnemy);
    }

}