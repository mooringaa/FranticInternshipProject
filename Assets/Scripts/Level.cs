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
        enemyManager.StartGameplay();
        playerManager.StartGameplay();
    }

    public void FinishGameplay()
    {
        enemyManager.FinishGameplay();
        playerManager.FinishGameplay();
    }
}