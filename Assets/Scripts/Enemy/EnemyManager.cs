using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [Header("****Lists****")] public List<EnemySpawner> enemySpawners;
    public List<GameObject> enemies;

    private List<Enemy> _enemies;
    private PlayerManager _playerManager;
    public int killedEnemyCount;
    
    public event Action<int> EnemyDied;
    public event Action<Gem> GemSpawned;

    public void Initialize(PlayerManager playerManager)
    {
        _playerManager = playerManager;

        InitializeEnemySpawners();
    }

    public void StartGameplay()
    {
        _enemies?.Clear();
        _enemies = new List<Enemy>();

        killedEnemyCount = 0;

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
        spawnedEnemy.GemSpawned += OnEnemySpawnedGem;
        _enemies.Add(spawnedEnemy);
        if (!enemies.Contains(spawnedEnemy.gameObject))
        {
            enemies.Add(spawnedEnemy.gameObject);
        }
        // Debug.Log($"Spawned Enemy Name_Count : {spawnedEnemy.name}_{_enemies.Count}");
    }
    
    private void OnEnemyDied(Enemy diedEnemy)
    {
        diedEnemy.Died -= OnEnemyDied;
        diedEnemy.GemSpawned -= OnEnemySpawnedGem;

        _enemies.Remove(diedEnemy);
        enemies.Remove(diedEnemy.gameObject);
        
        //SoundManager.PlaySound(SoundType.EnemyTakeDamage);
        SoundManager.PlaySound(SoundType.EnemyDeath);
        Destroy(diedEnemy.gameObject);

        EnemyDied?.Invoke(++killedEnemyCount);
    }

    private void OnEnemySpawnedGem(Gem spawnedGem)
    {
        GemSpawned?.Invoke(spawnedGem);
    }

    public int GetKillCount()
    {
        
        return killedEnemyCount;
    }

    public void OnEnemyCollidedWithPlayer(Enemy enemyCollidedWithPlayer)
    {
        enemyCollidedWithPlayer.Die();
    }
}