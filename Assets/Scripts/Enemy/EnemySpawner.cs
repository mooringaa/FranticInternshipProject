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

    private int baseWaveEnemyCount = 2; //First Wave Enemy Count
    private int increasePerWave = 3; //Enemy Increase Count On Each Wave Completion
    private int currentWave = 0;
    private int currentWaveMaxEnemies = 0; //Max Enemy Count that will be spawned this wave 
    private int enemiesSpawnedThisWave = 0; //Enemy Count spawned this wave

    public event Action<Enemy> EnemySpawned;

    public void Initialize(Transform playerTransform)
    {
        _playerTransform = playerTransform;
    }

    public void Activate()
    {
        currentWave = 1;
        enemiesSpawnedThisWave = 0;
        currentWaveMaxEnemies = baseWaveEnemyCount;

        StartCoroutine(SpawnEnemyLoop());
    }

    public void Deactivate()
    {
        StopCoroutine(SpawnEnemyLoop());
    }

    private IEnumerator SpawnEnemyLoop()
    {
        if (enemiesSpawnedThisWave >= currentWaveMaxEnemies)
        {
            //PROBLEM HERE: WAVE DOESNT END SINCE THERES NO REMOVAL (?) ON ENEMY CLASS WHEN DIE() METHOD WORKS
            Debug.Log($"Wave {currentWave} cleared. Entering next phase...");
            yield return new WaitForSeconds(1f);

            currentWave++;
            enemiesSpawnedThisWave = 0;
            enemySpawnInterval -= 0.5f;

            Debug.Log($"Wave {currentWave} starting. Incoming enemies: {currentWaveMaxEnemies}");
        }
        else if (enemiesSpawnedThisWave < currentWaveMaxEnemies)
        {
            yield return new WaitForSeconds(enemySpawnInterval);

            SpawnEnemy();
            enemiesSpawnedThisWave++;

            currentWaveMaxEnemies = baseWaveEnemyCount + (increasePerWave * (currentWave - 1));
        }

        else
        {
            //Application.Quit();
            yield return new WaitForSeconds(enemySpawnInterval);
            yield return null;
        }
    }


    private void SpawnEnemy()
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