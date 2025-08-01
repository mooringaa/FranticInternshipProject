using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemySpawner : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject Enemy1Prefab;
    [SerializeField] private float Enemy1Interval = 3f;

    private float radius = 100f;
    private static int order = 1;
    private List<GameObject> _spawnedEnemies = new();
    
    void Start()
    {
        StartCoroutine(spawnEnemy(Enemy1Interval, Enemy1Prefab));
    }
    
    private IEnumerator spawnEnemy(float interval, GameObject enemy)
    {
        yield return new WaitForSeconds(interval);
        GameObject newEnemy = Instantiate(enemy, new Vector3(Random.Range(-100, 100), 0, Random.Range(-100, 100)), Quaternion.identity);
        newEnemy.name = $"Enemy_{order}";
        order++;
        
    }
    
    
}
