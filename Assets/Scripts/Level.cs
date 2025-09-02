using System;
using UnityEngine;

public class Level : MonoBehaviour
{
    [Header("****References****")] public EnemyManager enemyManager;
    public PlayerManager playerManager;
    public GemFactory gemFactory;
    public InputManager inputManager;
    public MedFactory medFactory;
    public event Action LevelFailed;

    public void Initialize()
    {
        medFactory.Initialize();
        gemFactory.Initialize();
        enemyManager.Initialize(playerManager);
        playerManager.Initialize();
        // gemManager.Initialize(playerManager);
        inputManager.Initialize();
    }

    private void SubscribeEvents()
    {
        enemyManager.MedSpawned += OnMedSpawned;
        enemyManager.GemSpawned += OnGemSpawned;
        playerManager.CollidedWithEnemy += enemyManager.OnEnemyCollidedWithPlayer;
        playerManager.PlayerDied += OnPlayerDied;
    }

    private void OnGemSpawned(Gem spawnedGem)
    {
        spawnedGem.transform.SetParent(gemFactory.transform);
    }

    private void OnMedSpawned(Med spawnedMed)
    {
        spawnedMed.transform.SetParent(medFactory.transform);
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
        playerManager.gameObject.SetActive(false); //TODO BUNUN YERINE RAGDOLL ANIM after that background image alpha DOFade
        enemyManager.gameObject.SetActive(false);
        inputManager.gameObject.SetActive(false);
        SoundManager.PlaySound(SoundType.GameOver);
        LevelFailed?.Invoke();
    }

    private void UnsubscribeEvents()
    {
        enemyManager.MedSpawned -= OnMedSpawned;
        enemyManager.GemSpawned -= OnGemSpawned;
        playerManager.CollidedWithEnemy -= enemyManager.OnEnemyCollidedWithPlayer;
        playerManager.PlayerDied -= OnPlayerDied;
    }

    public void PauseGameplay()
    {
        playerManager.PauseGameplay();
        enemyManager.PauseGameplay();
        inputManager.PauseGameplay();
    }

    public void ResumeGameplay()
    {
        playerManager.ResumeGameplay();
        enemyManager.ResumeGameplay();
        inputManager.ResumeGameplay();
    }
}