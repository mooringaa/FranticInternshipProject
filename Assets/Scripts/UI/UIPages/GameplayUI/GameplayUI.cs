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

    //public TextMeshProUGUI currentHealthTextComponent;

    public PlayerHealthUI playerHealthUI;

    private void SubscribeEvents()
    {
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

        killCountTextComponent.SetText("Kills: ");
        playerCurrentLevelTextComponent.SetText("Current Level: ");
        currentPlayerXpTextComponent.SetText("Current Xp: ");
        currentLevelUpThresholdTextComponent.SetText("Req. Xp To Level Up: ");

        var initialHp = GameManager.Instance.levelManager.CurrentLevel.playerManager.heartCount;

        playerHealthUI.Initialize(initialHp);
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
        Debug.Log("UI kill count set");
        killCountTextComponent.SetText("Kills:"+killCount);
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
        currentLevelUpThresholdTextComponent.SetText("Required Xp to Level Up: "+currentLevelUpThreshold);
    }

private void UnsubscribeEvents()
    {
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