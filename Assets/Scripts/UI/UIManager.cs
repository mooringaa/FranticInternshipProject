using System;
using UnityEngine;
using UnityEngine.Serialization;

public class UIManager : MonoBehaviour
{
    [Header("****References****")]
    public GameManager gameManager;

    [Header("****UserInterface References****")]
    public GameplayUI gameplayUI;
    public PauseMenuUI pauseMenuUI;
    public MenuUI menuUI;
    public SuccessUI successUI;
    public FailUI failUI;
    public LevelUpUI levelUpUI;

    private void Awake()
    {
        levelUpUI.Hide();
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        menuUI.OnPlayButtonClicked += OnPlayButtonClicked;
        gameplayUI.OnPauseButtonClicked += OnPauseButtonClicked;
        pauseMenuUI.OnContinueButtonClicked += OnContinueButtonClicked;
        pauseMenuUI.OnRestartButtonClicked += OnRestartButtonClicked;
        gameManager.GameStateChanged += OnGameStateChanged;
    }

    private void OnPlayButtonClicked()
    {
        gameManager.StartGameplay();
    }

    private void OnPauseButtonClicked()
    {
        PauseManager.Pause();
        pauseMenuUI.Show();
    }
    
    //PAUSE MENU UI
    private void OnContinueButtonClicked()
    { 
        PauseManager.Resume();
        pauseMenuUI.Hide();
    }

    private void OnRestartButtonClicked()
    {
        pauseMenuUI.Hide();
        gameManager.EndGameplayCompletely();
        PauseManager.Resume();
    }
    
    private void OnGameStateChanged(GameState oldGameState, GameState newGameState)
    {
        HideAllUI();

        switch (newGameState)
        {
            case GameState.None:
                break;
            case GameState.Menu:
                menuUI.Show();
                // MusicManager.PlayTrack(MusicType.SoAD1);
                break;
            
            case GameState.Gameplay:
                gameplayUI.Show();
                if (!MusicManager.IsPlaying(MusicType.KnifeParty1))
                    MusicManager.PlayTrack(MusicType.KnifeParty1);
                break;
            
            case GameState.PauseMenu:
                pauseMenuUI.Show();
                break;
            
            case GameState.Success:
                successUI.Show();
                MusicManager.PlayTrack(MusicType.LinkinPark1);
                break;
            
            case GameState.Fail:
                failUI.Show();
                MusicManager.PlayTrack(MusicType.LinkinPark1);
                break;
            
            default:
                throw new ArgumentOutOfRangeException(nameof(newGameState), newGameState, null);
        }
    }

    private void HideAllUI()
    {
        menuUI.Hide();
        gameplayUI.Hide();
        pauseMenuUI.Hide();
        successUI.Hide();
        failUI.Hide();
    }
}