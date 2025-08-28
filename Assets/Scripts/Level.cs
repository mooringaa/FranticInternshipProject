using System;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("****References****")] public EnemyManager enemyManager;
    public PlayerManager playerManager;
    public GemFactory GemFactory;
    public InputManager inputManager;

    public event Action LevelFailed;

    public void Initialize()
    {
        GemFactory.Initialize();
        enemyManager.Initialize(playerManager);
        playerManager.Initialize();
        // gemManager.Initialize(playerManager);
        inputManager.Initialize();
    }

    private void SubscribeEvents()
    {
        enemyManager.GemSpawned += OnGemSpawned;
        playerManager.CollidedWithEnemy += enemyManager.OnEnemyCollidedWithPlayer;
        playerManager.PlayerDied += OnPlayerDied;
    }

    private void OnGemSpawned(Gem spawnedGem)
    {
        spawnedGem.transform.SetParent(GemFactory.transform);
    }

    public void StartGameplay()
    {
        SubscribeEvents();

        enemyManager.StartGameplay();
        playerManager.StartGameplay();
        // gemManager.StartGameplay();
        inputManager.StartGameplay();
    }

    public void FinishGameplay()
    {
        UnsubscribeEvents();

        enemyManager.FinishGameplay();
        playerManager.FinishGameplay();
        // gemManager.FinishGameplay();
        inputManager.FinishGameplay();
    }

    public void EndTheGameplayCompletely()
    {
        enemyManager.EndTheGameplayCompletely();   
        inputManager.EndGameplayCompletely();
    }

    private void OnPlayerDied()
    {
        SoundManager.PlaySound(SoundType.GameOver);
        LevelFailed?.Invoke();
    }

    private void UnsubscribeEvents()
    {
        enemyManager.GemSpawned -= OnGemSpawned;
        playerManager.CollidedWithEnemy -= enemyManager.OnEnemyCollidedWithPlayer;
        playerManager.PlayerDied -= OnPlayerDied;
    }

    public void PauseGameplay()
    {
        playerManager.PauseGameplay();
        enemyManager.PauseGameplay();
    }
}