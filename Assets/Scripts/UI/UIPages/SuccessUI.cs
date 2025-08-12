using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SuccessUI : UIPage
{
    public TextMeshProUGUI killCountTextComponent;

    protected override void OnShow()
    {
        var killCount = GameManager.Instance.levelManager.CurrentLevel.enemyManager.GetKillCount();
        killCountTextComponent.SetText(killCount.ToString());
    }

    protected override void OnHide()
    {
    }
}