using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class GameplayUI : UIPage
{
    public TextMeshProUGUI killCountTextComponent;

    public PlayerHealthUI playerHealthUI;

    private void SubscribeEvents()
    {
        GameManager.Instance.levelManager.CurrentLevel.enemyManager.EnemyDied += OnEnemyDied;
        GameManager.Instance.levelManager.CurrentLevel.playerManager.PlayerHealthChanged += OnPlayerHealthChanged;
    }

    protected override void OnShow()
    {
        SubscribeEvents();

        killCountTextComponent.SetText("");

        var initialHp = GameManager.Instance.levelManager.CurrentLevel.playerManager.heartCount;

        playerHealthUI.Initialize(initialHp);

        UpdatePlayerHealthUI(initialHp);
    }

    private void OnPlayerHealthChanged(int remainingPlayerHealth)
    {
        UpdatePlayerHealthUI(remainingPlayerHealth);
    }

    private void UpdatePlayerHealthUI(int remainingPlayerHealth)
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
        killCountTextComponent.SetText(killCount.ToString());
    }

    private void UnsubscribeEvents()
    {
        GameManager.Instance.levelManager.CurrentLevel.enemyManager.EnemyDied -= OnEnemyDied;
    }
}