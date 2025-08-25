using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameplayUI : UIPage
{
    public PlayerLevel playerLevel;
    
    public Slider xpBar; 
    
    public TextMeshProUGUI killCountTextComponent;

    public TextMeshProUGUI playerCurrentLevelTextComponent;
    public TextMeshProUGUI currentPlayerXpTextComponent;
    public TextMeshProUGUI currentLevelUpThresholdTextComponent;
    
    public TextMeshProUGUI playerLevelUpNoticeTextComponent;
    private Coroutine _levelUpNoticeCoroutine;

    public TextMeshProUGUI upcomingWaveNoticeTextComponent;
    
    public TextMeshProUGUI gainedXpNoticeTextComponent;
    
    
    public TextMeshProUGUI timerTextComponent;
    
    
    public PlayerHealthUI playerHealthUI;
    
    private float _elapsedTime;
    private bool _isTimerRunning;

    public Button pauseButton;
    public event Action OnPauseButtonClicked;
    
    private void Awake()
    {
        playerLevel = GetComponent<PlayerLevel>();
    }
    private void SubscribeEvents()
    {
        pauseButton.onClick.AddListener(PauseButtonClicked);
        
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
        
        GameManager.Instance.levelManager.CurrentLevel.enemyManager.WaveCleared += OnWaveCleared;


    }

    protected override void OnShow()
    {
        SubscribeEvents();

        killCountTextComponent.SetText("Kills: 0");
        playerCurrentLevelTextComponent.SetText("Current Level: 1");
        currentPlayerXpTextComponent.SetText("Xp: 0");
        currentLevelUpThresholdTextComponent.SetText("/ 100");
        upcomingWaveNoticeTextComponent.SetText("");

        var initialHp = GameManager.Instance.levelManager.CurrentLevel.playerManager.heartCount;
        playerHealthUI.Initialize(initialHp);
        
        xpBar.minValue = 0f;
        xpBar.maxValue = 100f;
        xpBar.value = 0f;
        
        _elapsedTime = 0f;
        _isTimerRunning = true;
    }
    private void PauseButtonClicked()
    {
        SoundManager.PlaySound(SoundType.ClickButton);
        OnPauseButtonClicked?.Invoke();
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

    private void OnPlayerCurrentLevelChanged(int currentLevel)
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

        textObj.transform.localScale = Vector3.zero;

        textObj.transform.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutBack);

        yield return new WaitForSeconds(duration);

        textObj.transform.DOScale(Vector3.zero, 0.4f).SetEase(Ease.InBack)
            .OnComplete(() => textObj.SetActive(false));
    }
    
    private void OnCurrentPlayerXpChanged(float currentPlayerXp)
    {
        currentPlayerXpTextComponent.SetText("Current XP: "+currentPlayerXp);
        float progress = currentPlayerXp % GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.currentLevelUpThreshold;

        xpBar.DOValue(progress, 0.65f);
        gainedXpNoticeTextComponent.SetText($"{GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.gainedXp}");
        
        //TODO Change text color to the color of the gem thats collected.
        
        ShowGainedXpNotice(GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.gainedXp);

    }

    private void ShowGainedXpNotice(float gainedXp)
    {
        if (gainedXpNoticeTextComponent == null) return;

        gainedXpNoticeTextComponent.gameObject.SetActive(true);
        gainedXpNoticeTextComponent.alpha = 1f; // reset transparency
        gainedXpNoticeTextComponent.transform.localPosition = new Vector2(400f, 10f);//Vector3.zero; // reset position
        gainedXpNoticeTextComponent.text = $"+{gainedXp} XP";
        gainedXpNoticeTextComponent.color = Color.green;
        // Floating animation
        Sequence seq = DOTween.Sequence();
        seq.Append(gainedXpNoticeTextComponent.transform.DOLocalMoveY(40f, 1f).SetRelative(true).SetEase(Ease.OutQuad));
        seq.Join(gainedXpNoticeTextComponent.DOFade(0f, 1f));
        seq.OnComplete(() => gainedXpNoticeTextComponent.gameObject.SetActive(false));
    }
    
    private void OnCurrentLevelUpThresholdChanged(float currentLevelUpThreshold)
    {
        currentLevelUpThresholdTextComponent.SetText("/ "+currentLevelUpThreshold);
        
        var oldThreshold = xpBar.maxValue;
        
        xpBar.minValue = oldThreshold;      
        xpBar.maxValue = currentLevelUpThreshold;
        xpBar.value = xpBar.minValue;
    }
    
    private void OnWaveCleared(int waveNumber)
    {
        ShowUpcomingWaveNotice($"Wave {waveNumber} Cleared!\nNext Wave Incoming...");
    }
    
    private void ShowUpcomingWaveNotice(string message, float duration = 3f)
    {
        if (upcomingWaveNoticeTextComponent == null) return;

        var textObj = upcomingWaveNoticeTextComponent.gameObject;

        textObj.SetActive(true);
        upcomingWaveNoticeTextComponent.SetText(message);

        textObj.transform.localScale = Vector3.zero;
        upcomingWaveNoticeTextComponent.alpha = 1f;

        Sequence seq = DOTween.Sequence();
        seq.Append(textObj.transform.DOScale(Vector3.one, 0.6f).SetEase(Ease.OutBack));
        seq.AppendInterval(duration);
        seq.Append(upcomingWaveNoticeTextComponent.DOFade(0f, 0.8f));
        seq.OnComplete(() => textObj.SetActive(false));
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
            
            GameManager.Instance.levelManager.CurrentLevel.enemyManager.WaveCleared -= OnWaveCleared;

    }
}