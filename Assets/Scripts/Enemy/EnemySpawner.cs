// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
//
// public class EnemySpawner : MonoBehaviour
// {
//     [SerializeField] private GameObject enemy1Prefab;
//     [SerializeField] private float enemy1Interval = 3f;
//     [SerializeField] private Transform player;
//         
//     [SerializeField] private float spawnRadiusMin = 40f;
//     [SerializeField] private float spawnRadiusMax = 100f;
//     
//     private static int order = 1;
//
//     [SerializeField] private int maxEnemies = 10;
//     private List<GameObject> _spawnedEnemies = new();
//     
//     [SerializeField] private int baseEnemyCount = 5;
//     [SerializeField] private int increasePerWave = 3;
//
//     private int currentWave = 0;
//     private int currentWaveMaxEnemies = 0;
//     private int enemiesSpawnedThisWave = 0;
//     void Start()
//     {
//         currentWave = 1;
//         currentWaveMaxEnemies = baseEnemyCount;
//         enemiesSpawnedThisWave = 0;
//         StartCoroutine(SpawnEnemyLoop(enemy1Interval));
//     }
//     private IEnumerator SpawnEnemyLoop(float interval)
//     {
//         while (true)
//         {
//             _spawnedEnemies.RemoveAll(enemy => enemy == null);
//
//             if (_spawnedEnemies.Count < maxEnemies && enemiesSpawnedThisWave < currentWaveMaxEnemies)
//             {
//                 SpawnEnemy();
//                 enemiesSpawnedThisWave++;
//                 yield return new WaitForSeconds(interval);
//             }
//             
//             else if (_spawnedEnemies.Count == 0 && enemiesSpawnedThisWave >= currentWaveMaxEnemies)
//             {
//                 Debug.Log($"Wave {currentWave} cleared. Entering next phase...");
//                 yield return new WaitForSeconds(6f);
//
//                 currentWave++;
//                 currentWaveMaxEnemies = baseEnemyCount + (increasePerWave * (currentWave - 1));
//                 enemiesSpawnedThisWave = 0;
//
//                 Debug.Log($"Wave {currentWave} starting. Incoming enemies: {currentWaveMaxEnemies}");
//             }
//
//            
//             else
//             {
//                 yield return null; 
//             }
//         }
//     }
//
//
//     
//     private void SpawnEnemy()
//     {
//         Vector2 dir2D = Random.insideUnitCircle.normalized;
//         float distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
//         
//         Vector3 spawnPosition = player.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
//         GameObject newEnemy = Instantiate(enemy1Prefab, spawnPosition, Quaternion.identity);
//         newEnemy.name = $"Enemy_{order++}";
//
//         _spawnedEnemies.Add(newEnemy);
//
//         EnemyFollow enemyFollow = newEnemy.GetComponent<EnemyFollow>();
//         if (enemyFollow != null)
//         {
//             enemyFollow.SetTarget(player);
//         }
//     }
// }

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
        // else if (enemiesSpawnedThisWave >= currentWaveMaxEnemies)
        // { 
        //     Debug.Log($"Spawned enemies:{spawnedEnemies.Count} ");
        //     yield return new WaitForSeconds(interval); 
        //     yield return null;
        // }
        else if(enemiesSpawnedThisWave < currentWaveMaxEnemies && spawnedEnemies.Count < currentWaveMaxEnemies) 
        { 
            yield return new WaitForSeconds(interval); 

            SpawnEnemy(); 
            enemiesSpawnedThisWave++;
            Debug.Log($"Spawning: {spawnedEnemies.Count}");

            currentWaveMaxEnemies = baseWaveEnemyCount + (increasePerWave * (currentWave - 1));
        }
        else 
        {
            yield return new WaitForSeconds(interval); 
            yield return null;
        }
        
    }
    
    
    private void SpawnEnemy()
    {
        Vector2 dir2D = Random.insideUnitCircle.normalized;
        float distance = Random.Range(spawnRadiusMin, spawnRadiusMax);
         
        Vector3 spawnPosition = player.position + new Vector3(dir2D.x, 0f, dir2D.y) * distance;
        Debug.Log($"Before spawn total enemies: {spawnedEnemies.Count}");
        GameObject newEnemy = Instantiate(enemy1Prefab, spawnPosition, Quaternion.identity);
        newEnemy.name = $"Enemy_{order++}";
        
        //THERES A PROBLEM HERE METHOD UNDER THIS LINE CANT SEEM TO WORK. I CANT ADD OR REMOVE INSTANTIATED GAMEOBJECT TO THE LIST 
        spawnedEnemies.Add(newEnemy);
        Debug.Log($"After spawn total enemies: {spawnedEnemies.Count}");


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
