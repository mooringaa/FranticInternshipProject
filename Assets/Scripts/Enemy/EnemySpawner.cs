using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy1Prefab;
    [SerializeField] private float enemy1Interval = 3f;
    [SerializeField] private Transform player;
        
    [SerializeField] private float spawnRadiusMin = 40f;
    [SerializeField] private float spawnRadiusMax = 100f;
    
    private static int order = 1;

    [SerializeField] private int maxEnemies = 10;
    private List<GameObject> _spawnedEnemies = new();
    
    
    [SerializeField] private int baseEnemyCount = 5;
    [SerializeField] private int increasePerWave = 3;

    private int currentWave = 0;
    private int currentMaxEnemies;
    private int enemiesSpawnedThisWave = 0;
    void Start()
    {
        currentWave = 1;
        currentMaxEnemies = baseEnemyCount;
        enemiesSpawnedThisWave = 0;
        StartCoroutine(SpawnEnemyLoop(enemy1Interval));
    }
    private IEnumerator SpawnEnemyLoop(float interval)
    {
        while (true)
        {
            _spawnedEnemies.RemoveAll(enemy => enemy == null);

            if (_spawnedEnemies.Count == 0 && enemiesSpawnedThisWave >= currentMaxEnemies)
            {
                Debug.Log($"Wave {currentWave} cleared. Entering next phase...");
                yield return new WaitForSeconds(6f);

                currentWave++;
                currentMaxEnemies = baseEnemyCount + (increasePerWave * (currentWave - 1));
                enemiesSpawnedThisWave = 0;

                Debug.Log($"Wave {currentWave} starting. Incoming enemies: {currentMaxEnemies}");
            }

            if (_spawnedEnemies.Count < maxEnemies && enemiesSpawnedThisWave < currentMaxEnemies)
            {
                SpawnEnemy();
                enemiesSpawnedThisWave++;
                yield return new WaitForSeconds(interval);
            }
            else
            {
                yield return null; 
            }
        }
    }


    
    private void SpawnEnemy()
    {
        Vector2 dir2D = Random.insideUnitCircle.normalized;
        float distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
        
        Vector3 spawnPosition = player.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        GameObject newEnemy = Instantiate(enemy1Prefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{order++}";

        _spawnedEnemies.Add(newEnemy);

        EnemyFollow enemyFollow = newEnemy.GetComponent<EnemyFollow>();
        if (enemyFollow != null)
        {
            enemyFollow.SetTarget(player);
        }
    }
}