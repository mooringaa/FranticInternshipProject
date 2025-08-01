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
    void Start()
    {
        StartCoroutine(spawnEnemy(Enemy1Interval, Enemy1Prefab));
    }

    Vector3 GeneratedPosition()
    {
        int x, y, z;
        x = Random.Range(0, 1000);
        y = Random.Range(10, 7);
        z = Random.Range(0, 1000);
        return new Vector3(x, y, z);
    }
    
    private IEnumerator spawnEnemy(float interval, GameObject enemy)
    {
        yield return new WaitForSeconds(interval);
        GeneratedPosition();
        GameObject newEnemy = Instantiate(enemy, new Vector3(Random.Range(-100, 100), 0, Random.Range(-500, 500)), Quaternion.identity);
        StartCoroutine((spawnEnemy(interval, enemy)));
    }
    
    
}
