using System;
using UnityEngine;
using UnityEngine.Serialization;

public class UIManager : MonoBehaviour
{
    [Header("****References****")]
    public GameManager gameManager;

    [Header("****UserInterface References****")]
    public GameplayUI gameplayUI;
    public MenuUI menuUI;
    public SuccessUI successUI;
    public FailUI failUI;

    private void Awake()
    {
        SubscribeEvents();
    }

    private void SubscribeEvents()
    {
        menuUI.OnPlayButtonClicked += OnPlayButtonClicked;
        gameManager.GameStateChanged += OnGameStateChanged;
    }

    private void OnPlayButtonClicked()
    {
        gameManager.StartGameplay();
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
                break;
            case GameState.Gameplay:
                gameplayUI.Show();
                break;
            case GameState.Success:
                successUI.Show();
                break;
            case GameState.Fail:
                failUI.Show();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(newGameState), newGameState, null);
        }
    }

    private void HideAllUI()
    {
        menuUI.Hide();
        gameplayUI.Hide();
        successUI.Hide();
        failUI.Hide();
    }
}