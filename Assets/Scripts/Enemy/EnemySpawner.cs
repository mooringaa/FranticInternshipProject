using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemy1Prefab;
    [SerializeField] private float enemy1Interval = 3f;
    [SerializeField] private Transform player;

    [SerializeField] private float spawnRadiusMin = 30f;
    [SerializeField] private float spawnRadiusMax = 100f;


    public List<GameObject> spawnedEnemies = new();

    private static int order = 1;
    private int baseWaveEnemyCount = 2; //First Wave Enemy Count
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
        if (enemiesSpawnedThisWave >= currentWaveMaxEnemies && spawnedEnemies.Count == 0)
        {
            //PROBLEM HERE: WAVE DOESNT END SINCE THERES NO REMOVAL (?) ON ENEMY CLASS WHEN DIE() METHOD WORKS
            Debug.Log($"Wave {currentWave} cleared. Entering next phase...");
            yield return new WaitForSeconds(7f);

            currentWave++;
            enemiesSpawnedThisWave = 0;
            enemy1Interval -= 0.5f;

            Debug.Log($"Wave {currentWave} starting. Incoming enemies: {currentWaveMaxEnemies}");
        }
        //  else if (enemiesSpawnedThisWave >= currentWaveMaxEnemies)
        //  { 
        //      Debug.Log($"Spawned enemies:{spawnedEnemies.Count} ");
        //      yield return new WaitForSeconds(interval); 
        //      yield return null;
        //      Application.Quit();
        //  }
        else if(enemiesSpawnedThisWave < currentWaveMaxEnemies && spawnedEnemies.Count < currentWaveMaxEnemies) 
        { 
            yield return new WaitForSeconds(interval); 

            SpawnEnemy(); 
            enemiesSpawnedThisWave++;
            //Debug.Log($"Spawning: {spawnedEnemies.Count}");

            currentWaveMaxEnemies = baseWaveEnemyCount + (increasePerWave * (currentWave - 1));
        }
        else 
        {
            //Application.Quit();
            yield return new WaitForSeconds(interval); 
            yield return null;
        }
        
    }
    
    
    private void SpawnEnemy()
    {
        Vector2 dir2D = Random.insideUnitCircle.normalized;
        float distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
         
        Vector3 spawnPosition = player.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        //Debug.Log($"Before spawn total enemies: {spawnedEnemies.Count}");
        GameObject newEnemy = Instantiate(enemy1Prefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{order++}";
        
        //THERES A PROBLEM HERE METHOD UNDER THIS LINE CANT SEEM TO WORK. I CANT ADD OR REMOVE INSTANTIATED GAMEOBJECT TO THE LIST 
        spawnedEnemies.Add(newEnemy);
        //Debug.Log($"After spawn total enemies: {spawnedEnemies.Count}");
        
        Debug.Log($"Added Enemy : {newEnemy.name}");


        Enemy enemyScript = newEnemy.GetComponent<Enemy>();
        if (enemyScript != null)
        {
            enemyScript.enemySpawner = this;
        }

        
        EnemyFollow enemyFollow = newEnemy.GetComponent<EnemyFollow>();
        if (enemyFollow != null)
        {
            enemyFollow.SetTarget(player);
        }
    }
}
