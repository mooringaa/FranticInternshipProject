using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour, IPausable
{
    public static int EnemyCount = 1;
    

    [SerializeField] private EnemyData enemyData;
    

    private Transform _playerTransform;

    private int _increasePerWave; //Enemy Increase Count On Each Wave Completion
    private int _currentWave;
    private int _currentWaveMaxEnemies; //Max Enemy Count that will be spawned this wave FOR EVERY TYPE OF ENEMY
    private int _enemiesSpawnedThisWave; //Enemy Count spawned this wave FOR EVERY TYPE OF ENEMY
    private int _oldWaveMaxEnemies = 3; //Enemy Count that is Spawned on previous wave FOR EVERY TYPE OF ENEMY
    private Coroutine _spawnCoroutine;
    private float _enemySpawnInterval;
    
    public List<Enemy> aliveEnemies = new List<Enemy>();

    public List<GameObject> enemies;
    public event Action<Enemy> EnemySpawned;
    public event Action<int> WaveCleared;
    public bool IsPaused { get; set; }

    public int WavesCleared => _currentWave - 1; 

    public void Initialize(Transform playerTransform)
    {
        _playerTransform = playerTransform;
        _enemySpawnInterval = enemyData.spawnInterval;
        RegisterToPauseManager();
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
        
        UnregisterToPauseManager();
    }

    public IEnumerator SpawnEnemyLoop()
    {
           
        while (true)
        {
            while (IsPaused)
            {
                yield return null;
            }
            if (_enemiesSpawnedThisWave < _currentWaveMaxEnemies)
            {
                yield return new WaitForSeconds(_enemySpawnInterval);
                if (!IsPaused)
                {
                    SpawnEnemy();
                }
            }
            else
            {
                while (aliveEnemies.Count > 0)
                {
                    yield return null;
                }
                WaveCleared?.Invoke(_currentWave);

                _enemySpawnInterval *= 0.9f;
                _enemiesSpawnedThisWave = 0;
                _currentWave++;
                _increasePerWave = 2;
                _oldWaveMaxEnemies = _currentWaveMaxEnemies;
                
                _currentWaveMaxEnemies = _oldWaveMaxEnemies + (_increasePerWave * (_currentWave - 1));
                
                yield return new WaitForSeconds(5f);
            }
        }
    }
    
    public void SpawnEnemy()
    {
        var dir2D = Random.insideUnitCircle.normalized;
        var distance = Random.Range(enemyData.spawnRadiusMin, enemyData.spawnRadiusMax);
        
        Vector3 spawnPosition = _playerTransform.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        var newEnemyGameObject = Instantiate(enemyData.prefab, spawnPosition, Quaternion.identity);
        var newEnemy = newEnemyGameObject.GetComponent<Enemy>();
        
        newEnemy.name = $"Enemy_{EnemyCount++}";
        newEnemy.transform.SetParent(transform);
        
        newEnemy.Initialize(_playerTransform, enemyData);
        
        aliveEnemies.Add(newEnemy);
        newEnemy.Died += OnEnemyDied;
        _enemiesSpawnedThisWave++;
        

        EnemySpawned?.Invoke(newEnemy);
    }
    
    private void OnEnemyDied(Enemy deadEnemy)
    {
        deadEnemy.Died -= OnEnemyDied;
        aliveEnemies.Remove(deadEnemy);
    }

    public void OnPause()
    {
        IsPaused = true;
    }
    

    public void OnResume()
    {
        IsPaused = false;
    }

    public void RegisterToPauseManager()
    {
        PauseManager.AddPausable(this);
    }

    public void UnregisterToPauseManager()
    {
        PauseManager.RemovePausable(this);
    }
}