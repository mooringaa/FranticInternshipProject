using System;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public Level LevelPrefab;
    public Level CurrentLevel { private set; get; }

    public void Initialize()
    {
    }

    public void StartGameplay()
    {
        CurrentLevel = CreateLevel();
        
        CurrentLevel.Initialize();
        CurrentLevel.StartGameplay();
    }

    public void FinishGameplay()
    {
        CurrentLevel.FinishGameplay();
    }

    private Level CreateLevel()
    {
        return Instantiate(LevelPrefab, transform);
    }

    public void DestroyCurrentLevel()
    {
        if (!CurrentLevel)
            return;

        Destroy(CurrentLevel.gameObject);
    }
}