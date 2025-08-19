using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class GameplayUI : UIPage
{
    public TextMeshProUGUI killCountTextComponent;

    public TextMeshProUGUI playerCurrentLevelTextComponent;
    public TextMeshProUGUI currentPlayerXpTextComponent;
    public TextMeshProUGUI currentLevelUpThresholdTextComponent;
    public TextMeshProUGUI timerTextComponent;
    
    public PlayerHealthUI playerHealthUI;
    
    private float _elapsedTime;
    private bool _isTimerRunning;
    
    [Header("****Musics****")]
    public AudioSource gameplayMusic1;
    // public AudioSource gameplayMusic2;
    // public AudioSource gameplayMusic3;


    private void SubscribeEvents()
    {
        
        GameManager.Instance.GameStateChanged += OnGameStateChanged;
        
        GameManager.Instance.levelManager.CurrentLevel.enemyManager.EnemyDied += OnEnemyDied;
        GameManager.Instance.levelManager.CurrentLevel.playerManager.PlayerTookDamage += OnPlayerTookDamage;
        GameManager.Instance.levelManager.CurrentLevel.playerManager.PlayerRenewedHealth += OnPlayerRenewedHealth;

        GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.PlayerCurrentLevelChanged +=
            OnPlayerCurrentLevelChanged;
        GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.CurrentPlayerXpChanged +=
            OnCurrentPlayerXpChanged;
        GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.CurrentLevelUpThresholdChanged +=
            OnCurrentLevelUpThresholdChanged;

    }

    protected override void OnShow()
    {
        SubscribeEvents();

        killCountTextComponent.SetText("Kills: 0");
        playerCurrentLevelTextComponent.SetText("Current Level: 1");
        currentPlayerXpTextComponent.SetText("Current Xp: 0");
        currentLevelUpThresholdTextComponent.SetText("NeededXP To Level-Up: 100");

        var initialHp = GameManager.Instance.levelManager.CurrentLevel.playerManager.heartCount;
        playerHealthUI.Initialize(initialHp);
        
        _elapsedTime = 0f;
        _isTimerRunning = true;
    }

    private void Update()
    {
        if (_isTimerRunning)
        {
            _elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(_elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(_elapsedTime % 60f);
        timerTextComponent.SetText($"{minutes:00}:{seconds:00}");
        
    }

    private void OnGameStateChanged(GameState oldState, GameState newState)
    {
        if (newState == GameState.Gameplay)
        {
            _elapsedTime = 0f;
            _isTimerRunning = true;
        }
        else
        {
            _isTimerRunning = false;
        }
    }
    

    private void OnPlayerRenewedHealth(int remainingPlayerHealth)
    {
        playerHealthUI.Initialize(3);

    }
    
    private void OnPlayerTookDamage(int remainingPlayerHealth)
    {
        playerHealthUI.UpdateHealthUI(remainingPlayerHealth);
    }
    
    protected override void OnHide()
    {
        UnsubscribeEvents();
    }

    private void OnEnemyDied(int killCount)
    {
        killCountTextComponent.SetText("Kills: "+killCount);
    }

    public void OnPlayerCurrentLevelChanged(int currentLevel)
    {
        playerCurrentLevelTextComponent.SetText("Current Level: " + currentLevel);
        playerHealthUI.Initialize(3);
    }

    private void OnCurrentPlayerXpChanged(float currentPlayerXp)
    {
        currentPlayerXpTextComponent.SetText("Current XP: "+currentPlayerXp);
    }

    private void OnCurrentLevelUpThresholdChanged(float currentLevelUpThreshold)
    {
        currentLevelUpThresholdTextComponent.SetText("NeededXP For Level-Up: "+currentLevelUpThreshold);
    }

    private void UnsubscribeEvents()
        { 
            GameManager.Instance.GameStateChanged -= OnGameStateChanged;
        
            GameManager.Instance.levelManager.CurrentLevel.enemyManager.EnemyDied -= OnEnemyDied;
            GameManager.Instance.levelManager.CurrentLevel.playerManager.PlayerTookDamage -= OnPlayerTookDamage;
            GameManager.Instance.levelManager.CurrentLevel.playerManager.PlayerRenewedHealth -= OnPlayerRenewedHealth;
            GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.PlayerCurrentLevelChanged -= OnPlayerCurrentLevelChanged;
            GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.CurrentPlayerXpChanged -=
            OnCurrentPlayerXpChanged;
            GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.CurrentLevelUpThresholdChanged -=
            OnCurrentLevelUpThresholdChanged;
    }
}