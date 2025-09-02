using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class EnemyManager : MonoBehaviour, IPausable
{
    [Header("****Lists****")] public List<EnemySpawner> enemySpawners;
    public List<GameObject> enemies;

    [Header("Enemy Types (Scriptable Objects)")]
    [SerializeField] private List<EnemyData> enemyTypes;
    
    
    private List<Enemy> _enemies;

    public float enemyMngrHitDamage;
    private PlayerManager _playerManager;
    public int killedEnemyCount;
    
    private int _activeSpawnersFinished = 0;

    public event Action<int> EnemyDied;
    public event Action<Gem> GemSpawned;    
    public event Action<Med> MedSpawned;
    public event Action<int> WaveCleared;
    
    private int _wavesCleared = 0;
    public int WavesCleared => _wavesCleared;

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
        ResumeGameplay();

        ActivateEnemySpawners();

        enemyMngrHitDamage = 20f;
    }

    public void FinishGameplay()
    {
        for (int i = _enemies.Count - 1; i >= 0; i--)
        {
            _enemies[i].FinishGameplay();
        }

        DeactivateEnemySpawners();
        PauseGameplay();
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
            
            enemySpawner.WaveCleared += OnWaveCleared;

        }
    }

    private void DeactivateEnemySpawners()
    {
        foreach (var enemySpawner in enemySpawners)
        {
            enemySpawner.Deactivate();
            enemySpawner.EnemySpawned -= OnEnemySpawned;
            enemySpawner.WaveCleared -= OnWaveCleared;

        }
    }

    private void OnEnemySpawned(Enemy spawnedEnemy)
    {
        spawnedEnemy.Died += OnEnemyDied;
        spawnedEnemy.GemSpawned += OnEnemySpawnedGem;
        spawnedEnemy.MedSpawned += OnEnemySpawnedMed;
        _enemies.Add(spawnedEnemy);
        if (!enemies.Contains(spawnedEnemy.gameObject))
        {
            enemies.Add(spawnedEnemy.gameObject);
        }
    }
    
    private void OnWaveCleared(int waveNumber)
    {
        _activeSpawnersFinished++;

        if (_activeSpawnersFinished >= enemySpawners.Count)
        {
            _activeSpawnersFinished = 0;
            _wavesCleared++; 
            WaveCleared?.Invoke(waveNumber);
        }
    }
    
    private void OnEnemyDied(Enemy diedEnemy)
    {
        EnemyDied?.Invoke(++killedEnemyCount);

        diedEnemy.Died -= OnEnemyDied;
        diedEnemy.GemSpawned -= OnEnemySpawnedGem;

        _enemies.Remove(diedEnemy);
        enemies.Remove(diedEnemy.gameObject);
        
        SoundManager.PlaySound(SoundType.EnemyDeath);

    }

    private void OnEnemySpawnedGem(Gem spawnedGem)
    {
        GemSpawned?.Invoke(spawnedGem);
    }

    private void OnEnemySpawnedMed(Med spawnedMed)
    {
        MedSpawned?.Invoke(spawnedMed);
    }

    public int GetKillCount()
    {
        return killedEnemyCount;
    }

    public void OnEnemyCollidedWithPlayer(Enemy enemyCollidedWithPlayer)
    {
        enemyCollidedWithPlayer.Die();
        _playerManager.playerHealth.TakeDamage(enemyCollidedWithPlayer.enemyHitDamage);
    }

    public void PauseGameplay()
    {
        OnPause();
    }

    public void ResumeGameplay()
    {
        OnResume();
    }
    public bool IsPaused { get; set; }

    public void OnPause()
    {
        IsPaused = true;
    }

    public void OnResume()
    {
        IsPaused = false;
    }

    public void RegisterToPauseManager()
    {
        PauseManager.AddPausable(this);
    }

    public void UnregisterToPauseManager()
    {
        PauseManager.RemovePausable(this);
    }
}