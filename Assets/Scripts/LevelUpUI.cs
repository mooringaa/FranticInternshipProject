using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelUpUI : UIPage
{
    public Button optionButtonPrefab; 
    public Transform buttonContainer;

    private Action<UpgradeType> _onUpgradeSelected;
    
    
    public void Show(List<UpgradeType> upgrades, Action<UpgradeType> onUpgradeSelected)
    {

        Show();
        
        gameObject.SetActive(true);
        _onUpgradeSelected = onUpgradeSelected;

        foreach (Transform child in buttonContainer)
            Destroy(child.gameObject);


        float moveDistance = 200f; 
        float delayBetween = 0.1f; 
        float animationDuration = 0.2f;

        Sequence seq = DOTween.Sequence();

        for (int i = 0; i < upgrades.Count; i++)
        {
            var upgrade = upgrades[i];
            var btn = Instantiate(optionButtonPrefab, buttonContainer);
            btn.gameObject.SetActive(true);

            var btnText = btn.GetComponentInChildren<TMP_Text>();
            switch (upgrade)
            {
                case UpgradeType.FireRate:
                    btnText.text = "Fire Rate";
                    break;
                case UpgradeType.ProjectileDamage:
                    btnText.text = "Projectile Damage";
                    break;
                case UpgradeType.ProjectileSpeed:
                    btnText.text = "Projectile Speed";
                    break;
                case UpgradeType.PlayerSpeed:
                    btnText.text = "Player Speed";
                    break;
            }
            
            CanvasGroup btnCanvas = btn.gameObject.AddComponent<CanvasGroup>();
            btnCanvas.alpha = 0;

            RectTransform rt = btn.GetComponent<RectTransform>();

            Vector3 targetPos = new Vector3(0, (i-1) * 500f, 0); 
            Vector3 startPos = targetPos + new Vector3(-moveDistance, 0, 0);
            rt.localPosition = startPos;

            var capturedUpgrade = upgrade;
            btn.onClick.AddListener(() =>
            {
                _onUpgradeSelected?.Invoke(capturedUpgrade);
                Hide();
            });

            seq.AppendInterval(i * delayBetween);
            seq.Append(rt.DOLocalMove(targetPos, animationDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true)); 

            btnCanvas.DOFade(1f, animationDuration).SetUpdate(true);
        }

    }



    protected override void OnShow()
    {
    }

    protected override void OnHide()
    {
    } 
    
    private void Show()
    {
        gameObject.SetActive(true);
        canvasGroup.alpha = 1;
        canvasGroup.blocksRaycasts = true;
        canvasGroup.interactable = true;
        
        PauseManager.Pause();

    }
    
    private void Hide()
    {
        gameObject.SetActive(false);
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        
        PauseManager.Resume();
       
    }
}