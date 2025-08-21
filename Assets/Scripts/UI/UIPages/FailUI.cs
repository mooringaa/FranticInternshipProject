using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FailUI : UIPage
{
    public TextMeshProUGUI killCountTextComponent;
    public Button homeButton;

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
        var killCount = GameManager.Instance.levelManager.CurrentLevel.enemyManager.GetKillCount();
        killCountTextComponent.SetText(killCount.ToString());
    }

    protected override void OnHide()
    {
    }
}