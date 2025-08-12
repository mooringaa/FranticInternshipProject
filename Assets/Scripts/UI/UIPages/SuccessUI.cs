using TMPro;
using UnityEngine.UI;

public class SuccessUI : UIPage
{
    public TextMeshProUGUI killCountTextComponent;
    public Button homeButton;

    private void Awake()
    {
        homeButton.onClick.AddListener(HomeButtonClicked);
    }

    private void HomeButtonClicked()
    {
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