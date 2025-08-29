using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("****References****")]
    public Level LevelPrefab;
    
    public Level CurrentLevel { private set; get; }
    public event Action LevelFailed;
    public void Initialize()
    {
    }

    public void StartGameplay()
    {
        CurrentLevel = CreateLevel();

        CurrentLevel.LevelFailed += OnLevelFailed;

        CurrentLevel.Initialize();
        CurrentLevel.StartGameplay();
    }

    private void OnLevelFailed()
    {
        LevelFailed?.Invoke();
    }

    public void FinishGameplay()
    {
        CurrentLevel.LevelFailed -= OnLevelFailed;

        CurrentLevel.FinishGameplay();
    }

    public void EndGameplayCompletely()
    {
        CurrentLevel.EndTheGameplayCompletely();

        DestroyCurrentLevel();
    }

    private Level CreateLevel()
    {
        return Instantiate(LevelPrefab, transform);
    }

    private void DestroyCurrentLevel()
    {
        if (!CurrentLevel)
            return;

        Destroy(CurrentLevel.gameObject);
    }

    public void PauseGameplay()
    {
        if (!CurrentLevel)
            return;

        CurrentLevel.PauseGameplay();
    }

    public void ResumeGameplay()
    {
        if (!CurrentLevel) return;
        CurrentLevel.ResumeGameplay();    
    }
}