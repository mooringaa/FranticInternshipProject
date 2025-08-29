using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("****References****")]
    public LevelManager levelManager;
    public InputManager inputManager;
    
    
    public GameState CurrentGameState { private set; get; }
    public event Action<GameState /*Old GameState*/, GameState /*New GameState*/> GameStateChanged;

    private void Awake()
    {
        Instance = this;

    }
    
    private void SubscribeEvents()
    {
        levelManager.LevelFailed += OnLevelFailed;
    }
    
    private void Start()
    {
        SubscribeEvents();

        Initialize();

        ChangeGameState(GameState.Menu);
    }

    private void Initialize()
    {
        levelManager.Initialize();
        inputManager.Initialize();
        ResumeGameplay();
    }

    public void StartGameplay()
    {

#if !UNITY_EDITOR
         Application.targetFrameRate = 60;
#else 
        Application.targetFrameRate = 144;
#endif
        
        levelManager.StartGameplay();
        inputManager.StartGameplay();
        
        ChangeGameState(GameState.Gameplay);
    }

    private void FinishGameplay(bool isSuccess)
    {
        levelManager.FinishGameplay();
        inputManager.FinishGameplay();

        if (isSuccess)
            ChangeGameState(GameState.Success);
        else
            ChangeGameState(GameState.Fail);
    }

    public void EndGameplayCompletely()
    {
        PauseManager.Reseting();
        
        levelManager.EndGameplayCompletely();
        inputManager.EndGameplayCompletely();
        
        ChangeGameState(GameState.Menu);
    }

    private void OnLevelFailed()
    {
        FinishGameplay(false);
    }

    private void ChangeGameState(GameState newGameState)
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

    public void PauseGameplay()
    {
        levelManager.PauseGameplay(); 
        inputManager.PauseGameplay();
    }

    public void ResumeGameplay()
    {
        levelManager.ResumeGameplay();
        inputManager.ResumeGameplay();
    }
}

public enum GameState
{
    None,
    Menu,
    Gameplay,
    PauseMenu,
    Success,
    Fail
}