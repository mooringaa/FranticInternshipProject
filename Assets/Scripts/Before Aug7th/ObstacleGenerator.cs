using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleGenerator : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private GameObject obstacle;

    private static int order = 1;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (order < 300)
        {
            GameObject newObstacle = Instantiate(obstacle, new Vector3(Random.Range(-1000, 1000), 3.62f, Random.Range(-1000, 1000)), Quaternion.identity);
            
            newObstacle.name = $"Obtacle_{order}";
            order++;
        }
        
    }
}
