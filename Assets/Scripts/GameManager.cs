using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public LevelManager levelManager;
    public InputManager inputManager;

    public GameState CurrentGameState { private set; get; }

    public event Action<bool> GameplayFinished;
    public event Action<GameState /*Old GameState*/, GameState /*New GameState*/> GameStateChanged;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Initialize();

        ChangeGameState(GameState.Menu);
    }

    private void Initialize()
    {
        levelManager.Initialize();
        inputManager.Initialize();
    }

    public void StartGameplay()
    {
        levelManager.StartGameplay();
        inputManager.StartGameplay();

        ChangeGameState(GameState.Gameplay);
    }

    public void FinishGameplay()
    {
        levelManager.FinishGameplay();
        inputManager.FinishGameplay();

        GameplayFinished?.Invoke(true);
    }

    public void ChangeGameState(GameState newGameState)
    {
        var oldGameState = CurrentGameState;

        if (CurrentGameState == newGameState)
        {
            Debug.LogError("You are trying to set the same game state!");
            return;
        }

        CurrentGameState = newGameState;

        GameStateChanged?.Invoke(oldGameState, CurrentGameState);
    }
}

public enum GameState
{
    None,
    Menu,
    Gameplay,
    Success,
    Fail
}