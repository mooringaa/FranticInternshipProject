using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner_1 : MonoBehaviour
{
    [SerializeField] private GameObject enemy1Prefab;
    [SerializeField] private float enemy1Interval = 3f;
    [SerializeField] private Transform player;

    [SerializeField] private float spawnRadiusMin = 30f;
    [SerializeField] private float spawnRadiusMax = 100f;


    public List<GameObject> spawnedEnemies = new();

    private static int order = 1;
    private int baseWaveEnemyCount = 5; //First Wave Enemy Count
    private int increasePerWave = 3;    //Enemy Increase Count On Each Wave Completion
    private int currentWave = 0;       
    private int currentWaveMaxEnemies = 0; //Max Enemy Count that will be spawned this wave 
    private int enemiesSpawnedThisWave = 0; //Enemy Count spawned this wave
        
    // Start is called before the first frame update
    void Start()
    {
        currentWave = 1;
        enemiesSpawnedThisWave = 0;
        currentWaveMaxEnemies = baseWaveEnemyCount;
        StartCoroutine(SpawnEnemyLoop(enemy1Interval));
    }

    private IEnumerator SpawnEnemyLoop(float interval)
    {
        yield return new WaitForSeconds(interval);
        
        
        if (enemiesSpawnedThisWave >= currentWaveMaxEnemies)
        {
            yield return null;
        }
        else if (enemiesSpawnedThisWave < currentWaveMaxEnemies && spawnedEnemies.Count == 0)
        {
            
            Debug.Log($"Wave {currentWave} cleared. Entering next phase...");
            yield return new WaitForSeconds(7f);
            
            currentWave++;
            currentWaveMaxEnemies = baseWaveEnemyCount + (increasePerWave * (currentWave - 1));
            enemiesSpawnedThisWave = 0;
            Debug.Log($"Wave {currentWave} starting. Incoming enemies: {currentWaveMaxEnemies}");
        }
        else
        {
            yield return new WaitForSeconds(4f);
            SpawnEnemy();
            enemiesSpawnedThisWave++;
        }
    }

    
    
    
    private void SpawnEnemy()
    {
        Vector2 dir2D = Random.insideUnitCircle.normalized;
        float distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
         
        Vector3 spawnPosition = player.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        GameObject newEnemy = Instantiate(enemy1Prefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{order++}";
        
        spawnedEnemies.Add(newEnemy);
        
        EnemyFollow enemyFollow = newEnemy.GetComponent<EnemyFollow>(); 
        
        if (enemyFollow != null) 
        { 
            enemyFollow.SetTarget(player);
        }
    }
}
