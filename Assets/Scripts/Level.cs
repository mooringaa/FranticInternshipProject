using System;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("****References****")]
    public EnemyManager enemyManager;
    public PlayerManager playerManager;
    // public GemManager gemManager;
    public event Action LevelFailed;
    public void Initialize()
    {
        enemyManager.Initialize(playerManager);
        playerManager.Initialize();
        // gemManager.Initialize(playerManager);
    }

    private void SubscribeEvents()
    {
        playerManager.CollidedWithEnemy += enemyManager.OnEnemyCollidedWithPlayer;
        playerManager.PlayerDied += OnPlayerDied;
    }

    public void StartGameplay()
    {
        SubscribeEvents();

        enemyManager.StartGameplay();
        playerManager.StartGameplay();
        // gemManager.StartGameplay();
        
    }

    public void FinishGameplay()
    {
        UnsubscribeEvents();

        enemyManager.FinishGameplay();
        playerManager.FinishGameplay();
        // gemManager.FinishGameplay();
    }

    public void EndTheGameplayCompletely()
    {
        enemyManager.EndTheGameplayCompletely();
    }

    private void OnPlayerDied()
    {
        LevelFailed?.Invoke();
    }

    private void UnsubscribeEvents()
    {
        playerManager.CollidedWithEnemy -= enemyManager.OnEnemyCollidedWithPlayer;
        playerManager.PlayerDied -= OnPlayerDied;
    }
}