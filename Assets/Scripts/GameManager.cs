using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public LevelManager levelManager;
    public InputManager inputManager;

    public event Action<bool> GameplayFinished;
    public event Action<float> PlayerHPChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Initialize();
        
        StartGameplay();
    }

    private void Initialize()
    {
        levelManager.Initialize();
        inputManager.Initialize();
    }

    public void StartGameplay()
    {
        levelManager.StartGameplay();
    }

    public void FinishGameplay()
    {
        levelManager.FinishGameplay();

        GameplayFinished?.Invoke(true);
    }
}