using System;
using UnityEngine;

public class Level : MonoBehaviour
{
    public EnemyManager enemyManager;
    public PlayerManager playerManager;

    public void Initialize()
    {
        enemyManager.Initialize(playerManager);
        playerManager.Initialize();
    }

    public void StartGameplay()
    {
        SubscribeEvents();

        enemyManager.StartGameplay();
        playerManager.StartGameplay();
    }

    public void FinishGameplay()
    {
        UnsubscribeEvents();

        enemyManager.FinishGameplay();
        playerManager.FinishGameplay();
    }

    private void SubscribeEvents()
    {
        playerManager.CollidedWithEnemy += enemyManager.OnEnemyCollidedWithPlayer;
    }

    private void UnsubscribeEvents()
    {
        playerManager.CollidedWithEnemy -= enemyManager.OnEnemyCollidedWithPlayer;
    }
}