using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class GameplayUI : UIPage
{
    public TextMeshProUGUI killCountTextComponent;

    public TextMeshProUGUI playerCurrentLevelTextComponent;
    public TextMeshProUGUI currentPlayerXpTextComponent;
    public TextMeshProUGUI currentLevelUpThresholdTextComponent;
    
    public TextMeshProUGUI playerLevelUpNoticeTextComponent;
    private Coroutine _levelUpNoticeCoroutine;

    
    public TextMeshProUGUI timerTextComponent;
    
    
    public PlayerHealthUI playerHealthUI;
    
    private float _elapsedTime;
    private bool _isTimerRunning;
    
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
        
        ShowLevelUpNotice("LEVEL UP!");
    }
    
    private void ShowLevelUpNotice(string message, float duration = 2.5f)
    {
        if (_levelUpNoticeCoroutine != null)
        {
            StopCoroutine(_levelUpNoticeCoroutine);
        }
        _levelUpNoticeCoroutine = StartCoroutine(LevelUpNoticeRoutine(message, duration));
    }

    private IEnumerator LevelUpNoticeRoutine(string message, float duration)
    {
        var textObj = playerLevelUpNoticeTextComponent.gameObject;

        textObj.SetActive(true);
        playerLevelUpNoticeTextComponent.SetText(message);

        // Reset scale
        textObj.transform.localScale = Vector3.zero;

        // Scale up nicely
        textObj.transform.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutBack);

        // Wait while visible
        yield return new WaitForSeconds(duration);

        // Scale down
        textObj.transform.DOScale(Vector3.zero, 0.4f).SetEase(Ease.InBack)
            .OnComplete(() => textObj.SetActive(false));
    }
    
    private void OnCurrentPlayerXpChanged(float currentPlayerXp)
    {
        currentPlayerXpTextComponent.SetText("Current XP: "+currentPlayerXp);
    }

    private void OnCurrentLevelUpThresholdChanged(float currentLevelUpThreshold)
    {
        currentLevelUpThresholdTextComponent.SetText("NeededXP To Level-Up: "+currentLevelUpThreshold);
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