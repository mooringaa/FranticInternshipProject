using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameplayUI : UIPage, IPausable
{
    
    [Header("Damage Effect")]
    [SerializeField] private Image damageOverlay;
    
    public PlayerLevel playerLevel;
    public Image fillImage; 
    
    public TextMeshProUGUI killCountTextComponent;
    public TextMeshProUGUI playerCurrentLevelTextComponent;
    public TextMeshProUGUI currentPlayerXpTextComponent;
    public TextMeshProUGUI currentLevelUpThresholdTextComponent;
    public TextMeshProUGUI playerLevelUpNoticeTextComponent;
    public TextMeshProUGUI upcomingWaveNoticeTextComponent;
    public TextMeshProUGUI gainedXpNoticeTextComponent;
    public TextMeshProUGUI timerTextComponent;
    public TextMeshProUGUI projectileSpeedGainedNoticeTextComponent;
    public TextMeshProUGUI projectileDamageGainNoticeTextComponent;
    
    public PlayerHealthUI playerHealthUI;
    
    
    private Coroutine _levelUpNoticeCoroutine;
    private float _elapsedTime;


    public Button pauseButton;
    
    public event Action OnPauseButtonClicked;
    
    public bool IsPaused { get; set; }
    private void Awake()
    {
        IsPaused = false;
        playerLevel = GetComponent<PlayerLevel>();
        RegisterToPauseManager();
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
        
        GameManager.Instance.levelManager.CurrentLevel.enemyManager.WaveCleared += OnWaveCleared;

        GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.ProjectileDamageChanged +=
            OnProjectileDamageChanged;
        GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.ProjectileSpeedChanged +=
            OnProjectileSpeedChanged;


    }

    protected override void OnShow()
    {
        SubscribeEvents();

        killCountTextComponent.SetText("Kills: 0");
        playerCurrentLevelTextComponent.SetText("Level: 1");
        currentPlayerXpTextComponent.SetText("Xp: 0");
        currentLevelUpThresholdTextComponent.SetText("/ 100");
        
        upcomingWaveNoticeTextComponent.SetText("");
        projectileSpeedGainedNoticeTextComponent.SetText("");
        projectileDamageGainNoticeTextComponent.SetText("");
        
        var initialHp = GameManager.Instance.levelManager.CurrentLevel.playerManager.heartCount;
        playerHealthUI.Initialize(initialHp);

        fillImage.fillAmount = 0;
        _elapsedTime = 0f;
    }
    
    private void PauseButtonClicked()
    {
        OnPause();
        SoundManager.PlaySound(SoundType.ClickButton);
        OnPauseButtonClicked?.Invoke();
    }
    
    private void Update()
    {
        if (!IsPaused)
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
            IsPaused = false;
        }
        else
        {
            IsPaused = true;
        }
    }
    

    private void OnPlayerRenewedHealth(int remainingPlayerHealth)
    {
        playerHealthUI.UpdateHealthUI(3);
    }
    
    private void OnPlayerTookDamage(int remainingPlayerHealth)
    {
        playerHealthUI.UpdateHealthUI(remainingPlayerHealth);
        ShowDamageEffect();
    }
    
    private void ShowDamageEffect()
    {
        if (damageOverlay == null) return;

        damageOverlay.gameObject.SetActive(true);
        damageOverlay.color = new Color(1f, 0f, 0f, 0f); // start transparent

        Sequence seq = DOTween.Sequence();
        seq.Append(damageOverlay.DOFade(0.4f, 0.1f)); // quick flash to 40% alpha
        seq.Append(damageOverlay.DOFade(0f, 0.5f));   // fade back out
        seq.OnComplete(() => damageOverlay.gameObject.SetActive(false));
    }
    protected override void OnHide()
    {
        UnsubscribeEvents();
        UnregisterToPauseManager();
    }

    private void OnEnemyDied(int killCount)
    {
        killCountTextComponent.SetText("Kills: "+killCount);
    }

    private void OnPlayerCurrentLevelChanged(int currentLevel)
    {
        playerCurrentLevelTextComponent.SetText("Level: " + currentLevel);
        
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
    
    private void OnCurrentPlayerXpChanged(float progress, float gainedXp, bool isLevelUp)
    {
        if (isLevelUp)
            fillImage.fillAmount = 0;
        
        fillImage.DOFillAmount(progress, 0.65f);
        gainedXpNoticeTextComponent.SetText($"{gainedXp}");
        
        ShowGainedXpNotice(gainedXp);
    }

    private void ShowGainedXpNotice(float gainedXp)
    {
        if (gainedXpNoticeTextComponent == null) return;

        gainedXpNoticeTextComponent.gameObject.SetActive(true);
        gainedXpNoticeTextComponent.alpha = 1f;
        gainedXpNoticeTextComponent.transform.localPosition = new Vector2(400f, 10f);
        gainedXpNoticeTextComponent.text = $"+{gainedXp} XP";
        gainedXpNoticeTextComponent.color = Color.green;
        
        Sequence seq = DOTween.Sequence();
        seq.Append(gainedXpNoticeTextComponent.transform.DOLocalMoveY(40f, 1f).SetRelative(true).SetEase(Ease.OutQuad));
        seq.Join(gainedXpNoticeTextComponent.DOFade(0f, 1.3f));
        seq.OnComplete(() => gainedXpNoticeTextComponent.gameObject.SetActive(false));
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

    private void OnProjectileDamageChanged(float projectileDamage)
    {
        if (projectileDamageGainNoticeTextComponent == null) return;

        projectileDamageGainNoticeTextComponent.gameObject.SetActive(true);
        projectileDamageGainNoticeTextComponent.alpha = 1f; // reset transparency
        projectileDamageGainNoticeTextComponent.transform.localPosition =  new Vector2(400f, 20f);
        projectileDamageGainNoticeTextComponent.text = $"+{projectileDamage} Damage";
        projectileDamageGainNoticeTextComponent.color = Color.red; // red for damage

        //Glow effect
        projectileDamageGainNoticeTextComponent.fontMaterial.SetColor("_OutlineColor", Color.black);
        projectileDamageGainNoticeTextComponent.fontMaterial.SetFloat("_OutlineWidth", 0.3f);

        Sequence seq = DOTween.Sequence();
        seq.Append(projectileDamageGainNoticeTextComponent.transform.DOLocalMoveY(40f, 2f).SetRelative(true).SetEase(Ease.OutQuad));
        seq.Join(projectileDamageGainNoticeTextComponent.DOFade(0f, 2f));
        seq.OnComplete(() =>
        {
            projectileDamageGainNoticeTextComponent.gameObject.SetActive(false);
            
            projectileDamageGainNoticeTextComponent.fontMaterial.SetFloat("_OutlineWidth", 0f);
        });
    }

    private void OnProjectileSpeedChanged(float projectileSpeed)
    {
        if (projectileSpeedGainedNoticeTextComponent == null) return;

        projectileSpeedGainedNoticeTextComponent.gameObject.SetActive(true);
        projectileSpeedGainedNoticeTextComponent.alpha = 1f; // reset transparency
        projectileSpeedGainedNoticeTextComponent.transform.localPosition =  new Vector2(400f, -20f);
        projectileSpeedGainedNoticeTextComponent.text = $"+{projectileSpeed} Speed";
        projectileSpeedGainedNoticeTextComponent.color = Color.cyan; // cyan for speed

        //Glow effect
        projectileSpeedGainedNoticeTextComponent.fontMaterial.SetColor("_OutlineColor", Color.black);
        projectileSpeedGainedNoticeTextComponent.fontMaterial.SetFloat("_OutlineWidth", 0.3f);

        Sequence seq = DOTween.Sequence();
        seq.Append(projectileSpeedGainedNoticeTextComponent.transform.DOLocalMoveY(40f, 2f).SetRelative(true).SetEase(Ease.OutQuad));
        seq.Join(projectileSpeedGainedNoticeTextComponent.DOFade(0f, 2f));
        seq.OnComplete(() =>
        {
            projectileSpeedGainedNoticeTextComponent.gameObject.SetActive(false);
            projectileSpeedGainedNoticeTextComponent.fontMaterial.SetFloat("_OutlineWidth", 0f);
        });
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
            
            GameManager.Instance.levelManager.CurrentLevel.enemyManager.WaveCleared -= OnWaveCleared;

            GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.ProjectileDamageChanged -=
                OnProjectileDamageChanged;
            GameManager.Instance.levelManager.CurrentLevel.playerManager.playerLevel.ProjectileSpeedChanged -=
                OnProjectileSpeedChanged;
    }
    
    public void OnPause()
    {
        IsPaused = true;
    }

    public void OnResume()
    { 
        IsPaused = false;
        
    }

    public void RegisterToPauseManager()
    {
        PauseManager.AddPausable(this);
    }

    public void UnregisterToPauseManager()
    {
        PauseManager.RemovePausable(this);
    }
}