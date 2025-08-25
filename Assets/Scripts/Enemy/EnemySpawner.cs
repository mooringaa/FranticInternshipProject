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
    [SerializeField] private float enemySpawnInterval = 2f;

    [SerializeField] private List<EnemyData> enemyData; 
    
    private float spawnRadiusMin = 40f;
    private float spawnRadiusMax = 60f;

    private Transform _playerTransform;

    private int _increasePerWave; //Enemy Increase Count On Each Wave Completion
    private int _currentWave;
    private int _currentWaveMaxEnemies; //Max Enemy Count that will be spawned this wave FOR EVERY TYPE OF ENEMY
    private int _enemiesSpawnedThisWave; //Enemy Count spawned this wave FOR EVERY TYPE OF ENEMY
    private int _oldWaveMaxEnemies = 6; //Enemy Count that is Spawned on previous wave FOR EVERY TYPE OF ENEMY
    private Coroutine _spawnCoroutine;

    public event Action<int> WaveCleared;
    
    public List<GameObject> enemies;
    public event Action<Enemy> EnemySpawned;
    
    public void Initialize(Transform playerTransform)
    {
        _playerTransform = playerTransform;
    }


    public void Activate()
    {
        _currentWave = 1;
        _enemiesSpawnedThisWave = 0;
        _currentWaveMaxEnemies = _oldWaveMaxEnemies;
        _spawnCoroutine = StartCoroutine(SpawnEnemyLoop());
    }

    public void Deactivate()
    {
        StopCoroutine(_spawnCoroutine);
    }

    public IEnumerator SpawnEnemyLoop()
    {
        while (true)
        {
            Debug.Log($"ENEMY COUNT {enemies.Count*3}");
            if (_enemiesSpawnedThisWave < _currentWaveMaxEnemies && enemies.Count>=0)
            {
                Debug.Log($"Spawning enemies: {_currentWaveMaxEnemies*3}");
                yield return new WaitForSeconds(enemySpawnInterval);
                SpawnEnemy();
                
            }
            else
            {
                Debug.Log($"WAVE CLEARED. Entering to next wave {_currentWave}.");
                WaveCleared?.Invoke(_currentWave);

                _enemiesSpawnedThisWave = 0;
                _currentWave++;
                _increasePerWave = _oldWaveMaxEnemies * 3/10;
                _oldWaveMaxEnemies = _currentWaveMaxEnemies;
                Debug.Log($"Old Wave Max Enemies: {_oldWaveMaxEnemies}");
                _currentWaveMaxEnemies = _oldWaveMaxEnemies + (_increasePerWave * (_currentWave - 1));
                Debug.Log($"New Wave Max Enemies: {_currentWaveMaxEnemies}");
                
                yield return new WaitForSeconds(10);
            }
        }
    }
    
    public void SpawnEnemy()
    {
        var dir2D = Random.insideUnitCircle.normalized;
        var distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
        
        Vector3 spawnPosition = _playerTransform.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        var newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{EnemyCount++}";
        newEnemy.transform.SetParent(transform);
        
        enemies.Add(newEnemy.gameObject);
        
        _enemiesSpawnedThisWave++;
        Debug.Log($"Enemies spawned this wave {_enemiesSpawnedThisWave*3}");

        newEnemy.Initialize(_playerTransform);
        EnemySpawned?.Invoke(newEnemy);
    }

}