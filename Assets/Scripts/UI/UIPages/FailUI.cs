using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FailUI : UIPage
{
    public TextMeshProUGUI killCountTextComponent;
    public Button homeButton;
    public TextMeshProUGUI gameOverTextComponent;
    public TextMeshProUGUI clearedWaveCountTextComponent;
    
    private void Awake()
    {
        homeButton.onClick.AddListener(HomeButtonClicked);
    }

    private void HomeButtonClicked()
    {
        SoundManager.PlaySound(SoundType.ClickBigButton);
        GameManager.Instance.EndGameplayCompletely();
    }

    protected override void OnShow()
    {
        var enemyManager = GameManager.Instance.levelManager.CurrentLevel.enemyManager;
      
        var clearedWaves = enemyManager.WavesCleared;
        clearedWaveCountTextComponent.SetText($"Waves Cleared:{clearedWaves}/10");

        var killCount = enemyManager.KilledEnemyCount;
        killCountTextComponent.SetText($"TotalKills: {killCount}");
        
        gameOverTextComponent.SetText("Game Over");
    }

    protected override void OnHide()
    {
    }
}