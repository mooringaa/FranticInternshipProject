using System;
using UnityEngine;

public class Level : MonoBehaviour
{
    public EnemyManager enemyManager;
    public PlayerManager playerManager;

    public Projectile projectile;
    public ProjectileManager projectileManager;
    public event Action LevelFailed;

    public void Initialize()
    {
        enemyManager.Initialize(playerManager);
        projectileManager.Initialize();
        playerManager.Initialize();
    }

    private void SubscribeEvents()
    {
        playerManager.CollidedWithEnemy += enemyManager.OnEnemyCollidedWithPlayer;
        projectileManager.ProjectileCollidedWithEnemy += enemyManager.OnEnemyCollidedWithProjectile;
        playerManager.PlayerDied += OnPlayerDied;
    }

    public void StartGameplay()
    {
        SubscribeEvents();

        enemyManager.StartGameplay();
        projectileManager.StartGameplay();
        playerManager.StartGameplay();
    }

    public void FinishGameplay()
    {
        UnsubscribeEvents();

        enemyManager.FinishGameplay();
        projectileManager.FinishGameplay();
        playerManager.FinishGameplay();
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
        projectileManager.ProjectileCollidedWithEnemy -= enemyManager.OnEnemyCollidedWithProjectile;

        playerManager.PlayerDied -= OnPlayerDied;
    }
}