using System.Collections.Generic;
using UnityEngine;

public class TargetingSystem : MonoBehaviour
{
    [Header("****Targeting System****")]
    public EnemyManager enemyManager;
    public Camera playerFollowCamera;
    public float maxRangeForDetectingEnemy = 50f;
    
    [Header("****Update Sequence****")]
    private float _scanInterval = 0.08f;
    private float _scanTimer;
    
    public Enemy CurrentTarget { get; private set; }
    
    private void Awake()
    {
        if (!playerFollowCamera)
        {
            playerFollowCamera = Camera.main;
        }
    }

    public void UpdateTick()
    {
        _scanTimer -= Time.deltaTime;
        if (_scanTimer <= 0)
        {
            _scanTimer = _scanInterval;
            CurrentTarget = FindClosestVisibleEnemy();
        }
    }

    private Enemy FindClosestVisibleEnemy()
    {
        if (enemyManager == null || enemyManager.enemies == null || enemyManager.enemies.Count == 0)
        {
            return null;
        }
        Enemy best =  null;
        float bestSqr = float.MaxValue;

        for (int i = enemyManager.enemies.Count - 1; i >= 0; i--)
        {
            var gameObj = enemyManager.enemies[i];
            if (gameObj == null)
            {
                enemyManager.enemies.RemoveAt(i);
                continue;
            }

            var enemy = gameObj.GetComponent<Enemy>();
            if (enemy == null || enemy.IsDead)
            {
                enemyManager.enemies.RemoveAt(i);
                continue;
            }
            
            Vector3 distanceToEnemy = enemy.transform.position - transform.position;
            float sqr = distanceToEnemy.sqrMagnitude;
            if (sqr > maxRangeForDetectingEnemy * maxRangeForDetectingEnemy)
            {
                continue;
            }
            Vector3 viewPoint = playerFollowCamera.WorldToViewportPoint(enemy.transform.position);
            if (viewPoint.z <= 0f || viewPoint.x < 0f || viewPoint.x > 1f || viewPoint.y < 0f || viewPoint.y > 1f)
            {
                continue;
            }

            
            if (sqr < bestSqr)
            {
                bestSqr = sqr;
                best = enemy;
            }
        }
        return best;
    }
}
