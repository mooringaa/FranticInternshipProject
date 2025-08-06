using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject Enemy1Prefab;
    [SerializeField] private float Enemy1Interval = 3f;

    private float radius = 50f;
    private static int order = 1;
    private List<GameObject> _spawnedEnemies = new();
    
    void Start()
    {
        StartCoroutine(spawnEnemy(Enemy1Interval, Enemy1Prefab));
    }
    
    private IEnumerator spawnEnemy(float interval, GameObject enemy)
    {
        while (true)
        {
            if (enemy == null)
            {
                Debug.LogError("Destroyed enemy can't be instantiated");
                continue;
            }
            yield return new WaitForSeconds(interval);
            Vector3 spawnPosition = new Vector3(Random.Range(-50, 50), 0, Random.Range(-50, 50));
            GameObject newEnemy = Instantiate(enemy, spawnPosition, Quaternion.identity);
            newEnemy.name = $"Enemy_{order}";
            order++;
            _spawnedEnemies.Add(newEnemy);
        }
        
    }
}