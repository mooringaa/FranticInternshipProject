using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public List<EnemySpawner> enemySpawners;
    
    
    private List<Enemy> _enemies;

    private PlayerManager _playerManager;
    private ProjectileManager _projectileManager;
    private int _killedEnemyCount;
    
    public event Action<int> EnemyDied;
    
    
    public void Initialize(PlayerManager playerManager)
    {
        _playerManager = playerManager;
        
        InitializeEnemySpawners();
    }

    public void StartGameplay()
    {
        _enemies?.Clear();
        _enemies = new List<Enemy>();

        _killedEnemyCount = 0;

        ActivateEnemySpawners();
    }

    public void FinishGameplay()
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            _enemies[i].FinishGameplay();
        }
        
        DeactivateEnemySpawners();
    }

    public void EndTheGameplayCompletely()
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            Destroy(_enemies[i]);
        }
    }

    private void InitializeEnemySpawners()
    {
        foreach (var enemySpawner in enemySpawners)
        {
            
            enemySpawner.Initialize(_playerManager.transform);
        }
    }

    private void ActivateEnemySpawners()
    {
        foreach (var enemySpawner in enemySpawners)
        {
            enemySpawner.Activate();
            enemySpawner.EnemySpawned += OnEnemySpawned;
        }
    }

    private void DeactivateEnemySpawners()
    {

        foreach (var enemySpawner in enemySpawners)
        {
            enemySpawner.Deactivate();
            enemySpawner.EnemySpawned -= OnEnemySpawned;
        }
    }

    private void OnEnemySpawned(Enemy spawnedEnemy)
    {
        spawnedEnemy.Died += OnEnemyDied;
        _enemies.Add(spawnedEnemy);

        // Debug.Log($"Spawned Enemy Name_Count : {spawnedEnemy.name}_{_enemies.Count}");
    }

    private void OnEnemyDied(Enemy diedEnemy)
    {
        diedEnemy.Died -= OnEnemyDied;
        //diedEnemy.DropGem();
        
        _enemies.Remove(diedEnemy);
        
        // Debug.Log($"Died Enemy Name_Count : {diedEnemy.name}_{_enemies.Count}");

        _killedEnemyCount++;

        Debug.Log("_kill count = " + _killedEnemyCount);

        EnemyDied?.Invoke(_killedEnemyCount);

        Destroy(diedEnemy.gameObject);
        
        //diedEnemy.gameObject.SetActive(false);
        
    }

    public int GetKillCount()
    {
        return _killedEnemyCount;
    }

    public void OnEnemyCollidedWithPlayer(Enemy enemyCollidedWithPlayer)
    {
        enemyCollidedWithPlayer.Die();
    }

    public void OnEnemyCollidedWithProjectile(Enemy enemyCollidedWithProjectile)
    {
        enemyCollidedWithProjectile.Die();
    }

 
}